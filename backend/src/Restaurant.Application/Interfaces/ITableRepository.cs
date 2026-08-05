using Restaurant.Domain.Entities;

namespace Restaurant.Application.Interfaces
{
    public interface ITableRepository
    {
        Task<List<Table>>GetAllAsync(int userId, string userRole);
        Task<Table>AddAsync(Table table,int userId);
        Task<bool> FreeTableAsync(int id);
    }
}