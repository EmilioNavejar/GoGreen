using Restaurant.Application.DTOs;
using Restaurant.Domain.Entities;

namespace Restaurant.Application.Interfaces
{
    public interface ICashRegisterRepository
    {
        Task<CashRegisterDTO?> GetActiveRegisterAsync();
        Task<CashRegister> OpenRegisterAsync(int userId, decimal startingCash);
        Task<CashRegisterDTO> CloseRegisterAsync(int userId, decimal actualCash);
    }
}