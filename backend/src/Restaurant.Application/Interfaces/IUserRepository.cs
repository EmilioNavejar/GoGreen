using Restaurant.Application.DTOs;

namespace Restaurant.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<List<UserDTO>> GetAllUsersAsync();
        Task<bool> UpdateUserRoleAsync(int id, string newRole);
        Task<bool> DeleteUserAsync(int id);
    }
}