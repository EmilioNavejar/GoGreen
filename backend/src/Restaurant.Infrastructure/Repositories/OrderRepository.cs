using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;
using Restaurant.Infrastructure.Data;
using Restaurant.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Azure.Core;
using Restaurant.Application.DTOs;

namespace Restaurant.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly RestaurantDbContext _context;

        public OrderRepository(RestaurantDbContext context)
        {
            _context = context;
        }

        public async Task<Order> CreateAsync(Order order)
        {
            var isRegisterOpen = await _context.CashRegisters.AnyAsync(c => c.Status == "Open");
            if (!isRegisterOpen)
            {
                throw new Exception("No puedes enviar órdenes a cocina porque no hay un turno de caja abierto. Pide al gerente que abra la caja.");
            }

            decimal subtotalCalculado = 0;

            foreach (var item in order.OrderDetails)
            {
                var product = await _context.Products
                                            .Include(p => p.Recipe)
                                            .FirstOrDefaultAsync(p => p.Id == item.ProductId);
                
                if (product != null)
                {
                    subtotalCalculado += product.Price * item.Quantity;

                    if (product.Recipe != null && product.Recipe.Any())
                    {
                       foreach (var recipeItem in product.Recipe)
                            {
                                var ingredient = await _context.Ingredients.FindAsync(recipeItem.IngredientId);
                                if (ingredient != null)
                                {
                                    var totalNeeded = recipeItem.QuantityNeeded * item.Quantity;

                                    if (ingredient.CurrentStock < totalNeeded)
                                    {
                                        throw new Exception($"No hay suficiente '{ingredient.Name}' para preparar '{product.Name}'.");
                                    }

                                    ingredient.CurrentStock -= totalNeeded;
                                }
                            }
                    }
                }
                else
                {
                    throw new Exception($"El producto con ID {item.ProductId} no existe.");
                }
            }

            order.Subtotal = subtotalCalculado;
            order.TaxAmount = order.Subtotal * 0.16m;
            order.TotalAmount = order.Subtotal + order.TaxAmount;

            order.CreatedDate = DateTime.Now;
            order.Status = OrderStatus.Pending;
            order.OrderNumber = Guid.NewGuid().ToString().Substring(0, 5).ToUpper();

            _context.Orders.Add(order);

            var table = await _context.Tables.FindAsync(order.TableId);
            if (table != null)
            {
                int personasEnEstaOrden = order.OrderDetails.Any()
                    ? order.OrderDetails.Max(od => od.GuestNumber)
                    : 1;

                if (table.CurrentGuests < personasEnEstaOrden)
                {
                    table.CurrentGuests = personasEnEstaOrden;
                }
            }

            await _context.SaveChangesAsync();

            var fullOrder = await _context.Orders
                .Include(o => o.Table)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.Id == order.Id);

            return fullOrder!;
        }

        public async Task<List<Order>> GetAllPendingAsync()
        {
            return await _context.Orders
                .Include(o => o.Table)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .Where(o => o.Status == OrderStatus.Pending || o.Status == OrderStatus.InProcess)
                .OrderBy(o => o.CreatedDate)
                .ToListAsync();
        }

        public async Task<List<Order>> GetDiningRoomOrdersAsync()
        {
            return await _context.Orders
                                 .Include(o => o.Table)
                                 .Include(o=>o.Waiter)
                                 .Include(o => o.OrderDetails)
                                    .ThenInclude(od => od.Product)
                                 .Where(o => o.Status != OrderStatus.Cancelled && o.Status != OrderStatus.Paid)
                                 .OrderBy(o => o.TableId)
                                 .ThenBy(o => o.CreatedDate)
                                 .ToListAsync();
        }

        public async Task<List<Order>> GetHistoryAsync()
        {
            var thirtyDaysAgo = DateTime.Now.AddDays(-30);

            return await _context.Orders
                .Include(o => o.Table)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .Where(o => o.Status == OrderStatus.Paid && o.CreatedDate >= thirtyDaysAgo)
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();
        }
        
        public async Task UpdateOrderAsync(int id, string status)
        {
            var orderFromDb = await _context.Orders
                                            .Include(o => o.OrderDetails)
                                            .FirstOrDefaultAsync(o => o.Id == id);

            if (orderFromDb == null) return;

            if (Enum.TryParse<OrderStatus>(status, true, out var result))
            {
                if (result == OrderStatus.Cancelled && orderFromDb.Status != OrderStatus.Cancelled)
                {
                    foreach (var item in orderFromDb.OrderDetails)
                    {
                        var product = await _context.Products
                                                    .Include(p => p.Recipe)
                                                    .FirstOrDefaultAsync(p => p.Id == item.ProductId);

                        if (product != null && product.Recipe != null)
                        {
                            foreach (var recipeItem in product.Recipe)
                            {
                                var ingredient = await _context.Ingredients.FindAsync(recipeItem.IngredientId);
                                if (ingredient != null)
                                {
                                    ingredient.CurrentStock += (recipeItem.QuantityNeeded * item.Quantity);
                                }
                            }
                        }
                    }
                }

                orderFromDb.Status = result;
                await _context.SaveChangesAsync();
            }
        }
        
        public async Task<List<Order>> ActiveOrderInTable(int tableId, CheckoutRequest request)
        {
            var isRegisterOpen = await _context.CashRegisters.AnyAsync(c => c.Status == "Open");
            if (!isRegisterOpen) throw new Exception("No puedes cobrar esta cuenta porque no hay un turno de caja abierto.");

            var orders = await _context.Orders
                                 .Where(o => o.TableId == tableId && o.Status != OrderStatus.Paid && o.Status != OrderStatus.Cancelled)
                                 .ToListAsync();
            if (!orders.Any()) return null;

            orders.First().TipAmount = request.TipAmount;

            foreach (var order in orders)
            {
                order.Status = OrderStatus.Paid;
                order.PaymentMethod = request.PaymentMethod;
                order.PaidDate = DateTime.Now;
            }

            var table = await _context.Tables.FirstOrDefaultAsync(t => t.Id == tableId);
            if (table != null)
            {
                table.CurrentGuests = 0;
                table.IsActive = false;
            }

            await _context.SaveChangesAsync();
            return orders;
        }

        public async Task<List<Order>> RequestCheck(int tableId)
        {
            var orders = await _context.Orders
                                        .Where(o => o.TableId == tableId && o.Status != OrderStatus.Paid && o.Status != OrderStatus.Cancelled)
                                        .ToListAsync();
            if (!orders.Any())
            {
                return null;
            }

            foreach (var order in orders)
            {
                order.Status = OrderStatus.WaitingForPayment;
            }

            await _context.SaveChangesAsync();

            return orders;
        }

        public async Task<bool> CheckoutGuestAsync(int tableId, int guestNumber, CheckoutRequest request)
        {
            var isRegisterOpen = await _context.CashRegisters.AnyAsync(c => c.Status == "Open");
            if (!isRegisterOpen) throw new Exception("No puedes cobrar este ticket porque no hay un turno de caja abierto.");

            var activeOrders = await _context.Orders
                                             .Include(o => o.OrderDetails)
                                             .Where(o => o.TableId == tableId && o.Status != OrderStatus.Paid && o.Status != OrderStatus.Cancelled)
                                             .ToListAsync();
            if (!activeOrders.Any()) return false;
            bool itemsWerePaid = false;

            foreach (var order in activeOrders)
            {
                var guestItems = order.OrderDetails.Where(i => i.GuestNumber == guestNumber && !i.IsPaid).ToList();
                
                if (guestItems.Any())
                {
                    order.TipAmount += request.TipAmount;

                    foreach (var item in guestItems)
                    {
                        item.IsPaid = true;
                        itemsWerePaid = true;
                    }

                    if (string.IsNullOrEmpty(order.PaymentMethod))
                        order.PaymentMethod = request.PaymentMethod;
                    else if (!order.PaymentMethod.Contains(request.PaymentMethod))
                        order.PaymentMethod += ", " + request.PaymentMethod;
                }

                if (order.OrderDetails.All(i => i.IsPaid))
                {
                    order.Status = OrderStatus.Paid;
                    order.PaidDate = DateTime.Now;
                }
            }

            if (activeOrders.All(o => o.Status == OrderStatus.Paid))
            {
                var table = await _context.Tables.FindAsync(tableId);
                if (table != null)
                {
                    table.CurrentGuests = 0;
                    table.IsActive = false;
                }
            }

            await _context.SaveChangesAsync();
            return itemsWerePaid;
        }

        public async Task<List<WaiterReportDTO>> GetWaitersReportAsync()
        {
            var currentRegister = await _context.CashRegisters
                                                .OrderByDescending(c => c.OpenTime)
                                                .FirstOrDefaultAsync();

            if (currentRegister == null) return new List<WaiterReportDTO>();

            var endTime = currentRegister.CloseTime ?? DateTime.Now;

            var orders = await _context.Orders
                                       .Include(o => o.Waiter)
                                       .Where(o => o.Status == OrderStatus.Paid 
                                                && o.PaidDate >= currentRegister.OpenTime 
                                                && o.PaidDate <= endTime)
                                       .ToListAsync();

           var report = orders
                .GroupBy(o => o.WaiterId)
                .Select(g => new WaiterReportDTO
                {
                    WaiterName = g.FirstOrDefault()?.Waiter?.Name ?? "Caja General",
                    
                    TotalTips = g.Sum(o => o.TipAmount),

                    CashTips = g.Where(o => o.PaymentMethod != null && o.PaymentMethod.Contains("Efectivo")).Sum(o => o.TipAmount),
                    CardTips = g.Where(o => o.PaymentMethod != null && o.PaymentMethod.Contains("Tarjeta")).Sum(o => o.TipAmount),
                    TransferTips = g.Where(o => o.PaymentMethod != null && o.PaymentMethod.Contains("Transferencia")).Sum(o => o.TipAmount),

                    CashSales = g.Where(o => o.PaymentMethod != null && o.PaymentMethod.Contains("Efectivo")).Sum(o => o.TotalAmount),
                    CardSales = g.Where(o => o.PaymentMethod != null && o.PaymentMethod.Contains("Tarjeta")).Sum(o => o.TotalAmount),
                    TransferSales = g.Where(o => o.PaymentMethod != null && o.PaymentMethod.Contains("Transferencia")).Sum(o => o.TotalAmount)
                })
                .OrderBy(r => r.WaiterName)
                .ToList();

            return report;
        }

        public async Task UpdateOrderItemStatusAsync(int orderDetailId, string status)
        {
            var item = await _context.OrderDetails
                                     .Include(od => od.Order)
                                        .ThenInclude(o => o.OrderDetails)
                                     .FirstOrDefaultAsync(od => od.Id == orderDetailId);

            if (item == null) return;

            item.Status = status;

            var parentOrder = item.Order;

            if (parentOrder.OrderDetails.All(od => od.Status == "Ready" || od.Status == "Served"))
            {
                parentOrder.Status = OrderStatus.Ready;
            }
            else if (status == "InProcess" && parentOrder.Status == OrderStatus.Pending)
            {
                parentOrder.Status = OrderStatus.InProcess;
            }

            await _context.SaveChangesAsync();
        }
    }
}