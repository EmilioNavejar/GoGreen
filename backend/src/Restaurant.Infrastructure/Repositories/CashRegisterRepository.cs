using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Restaurant.Application.DTOs;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Repositories
{
    public class CashRegisterRepository : ICashRegisterRepository
    {
        private readonly RestaurantDbContext _context;
        private readonly IMapper _mapper;

        public CashRegisterRepository(RestaurantDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CashRegisterDTO?> GetActiveRegisterAsync()
        {
            var activeRegister = await _context.CashRegisters
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Status == "Open");

            if (activeRegister == null) return null;

            return _mapper.Map<CashRegisterDTO>(activeRegister);
        }

        public async Task<CashRegister> OpenRegisterAsync(int userId, decimal startingCash)
        {
            var existingOpen = await _context.CashRegisters.AnyAsync(c => c.Status == "Open");
            if (existingOpen) throw new Exception("Ya existe un turno de caja abierto. Debes cerrarlo primero.");

            var newRegister = new CashRegister
            {
                UserId = userId,
                StartingCash = startingCash,
                OpenTime = DateTime.Now,
                Status = "Open"
            };

            _context.CashRegisters.Add(newRegister);
            await _context.SaveChangesAsync();

            return newRegister;
        }

        public async Task<CashRegisterDTO> CloseRegisterAsync(int userId, decimal actualCash)
        {
            var activeRegister = await _context.CashRegisters
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Status == "Open");

            if (activeRegister == null) throw new Exception("No hay ningún turno de caja abierto.");

            var closeTime = DateTime.Now;

            var shiftOrders = await _context.Orders
                .Where(o => o.Status == Domain.Enums.OrderStatus.Paid
                         && o.PaidDate >= activeRegister.OpenTime
                         && o.PaidDate <= closeTime)
                .ToListAsync();

            decimal cashSales = shiftOrders
                .Where(o => o.PaymentMethod != null && o.PaymentMethod.Contains("Efectivo"))
                .Sum(o => o.TotalAmount);

            decimal cardSales = shiftOrders
                .Where(o => o.PaymentMethod != null && o.PaymentMethod.Contains("Tarjeta"))
                .Sum(o => o.TotalAmount);

            decimal transferSales = shiftOrders
                .Where(o => o.PaymentMethod != null && o.PaymentMethod.Contains("Transferencia"))
                .Sum(o => o.TotalAmount);

            decimal courtesySales = shiftOrders
                .Where(o => o.PaymentMethod != null && o.PaymentMethod.Contains("Cortesía"))
                .Sum(o => o.TotalAmount);

            activeRegister.CloseTime = closeTime;
            activeRegister.CashSales = cashSales;
            activeRegister.CardSales = cardSales;
            activeRegister.TransferSales = transferSales;
            activeRegister.CourtesySales = courtesySales;
            activeRegister.ExpectedCash = activeRegister.StartingCash + cashSales; 
            activeRegister.ActualCash = actualCash;
            activeRegister.Difference = actualCash - activeRegister.ExpectedCash;
            activeRegister.Status = "Closed";

            await _context.SaveChangesAsync();

            return _mapper.Map<CashRegisterDTO>(activeRegister);
        }

    }
}