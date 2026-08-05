using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Restaurant.Application.DTOs;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Enums;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly RestaurantDbContext _context;
        private readonly IMapper _mapper;

        public UserRepository(RestaurantDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<UserDTO>> GetAllUsersAsync()
        {
            var users = await _context.Users
                                      .Where(u => u.IsActive)
                                      .ToListAsync();
                                      
            return _mapper.Map<List<UserDTO>>(users);
        }

        public async Task<bool> UpdateUserRoleAsync(int id, string newRole)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null || !user.IsActive) return false;

            if (Enum.TryParse<UserRole>(newRole, true, out var roleEnum))
            {
                user.Role = roleEnum;
                await _context.SaveChangesAsync();
                return true;
            }

            throw new Exception("Rol inválido.");
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            user.IsActive = false; 
            await _context.SaveChangesAsync();
            return true;
        }
    }
}