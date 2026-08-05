using Restaurant.Application.DTOs;
using Restaurant.Domain.Entities;

namespace Restaurant.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order> CreateAsync(Order order);
        Task<List<Order>> GetAllPendingAsync();
        Task UpdateOrderAsync(int id,string status);
        Task<List<Order>> GetHistoryAsync();
        Task<List<Order>> GetDiningRoomOrdersAsync();
        Task<List<Order>> RequestCheck(int tableId);
        Task<List<Order>> ActiveOrderInTable(int tableId,CheckoutRequest request);
        Task<bool> CheckoutGuestAsync(int tableId, int guestNumber,CheckoutRequest request);
        Task<List<WaiterReportDTO>> GetWaitersReportAsync();
        Task UpdateOrderItemStatusAsync(int orderDetailId, string status);
    }
}