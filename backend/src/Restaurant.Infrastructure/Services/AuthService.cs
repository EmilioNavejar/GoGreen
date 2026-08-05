using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Restaurant.Application.DTOs;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Services
{
    public class AuthService : IAuthService
    {

        private readonly RestaurantDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(RestaurantDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }


        public async Task<AuthResponseDTO> RegisterAsync(RegisterRequestDTO request)
        {
            string hashedPin = HashPin(request.Pin);

            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.PinHash == hashedPin);
            if (existingUser != null) throw new Exception("Este PIN ya está en uso. Por favor, asigna un PIN diferente.");

            if (!Enum.TryParse<UserRole>(request.Role, true, out var roleEnum))
            {
                throw new Exception("Rol inválido. Usa: Admin, Waiter, Chef, o Cashier.");
            }

            var newUser = new User
            {
                Name = request.Name,
                LastName = request.LastName,
                PinHash = hashedPin,
                Role = roleEnum
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(newUser);

            return new AuthResponseDTO
            {
                Id = newUser.Id,
                Name = newUser.Name,
                LastName = newUser.LastName,
                Role = newUser.Role.ToString(),
                Token = token
            };
        }

        public async Task<AuthResponseDTO> LoginAsync(LoginRequestDTO request)
        {
            string hashedPin = HashPin(request.Pin);

            var user = await _context.Users.FirstOrDefaultAsync(u => u.PinHash == hashedPin && u.IsActive);

            if (user == null) throw new Exception("PIN incorrecto o acceso denegado.");

            var token = GenerateJwtToken(user);

            return new AuthResponseDTO
            {
                Id = user.Id,
                Name = user.Name,
                LastName = user.LastName,
                Role = user.Role.ToString(),
                Token = token
            };
        }


        private string HashPin(string pin)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(pin));
                return Convert.ToBase64String(bytes);
            }
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(8),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}