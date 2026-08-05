using Restaurant.Application.DTOs;

namespace Restaurant.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> LoginAsync(LoginRequestDTO request);
        Task<AuthResponseDTO> RegisterAsync(RegisterRequestDTO request);
    }
}