using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Application.DTOs;
using Restaurant.Application.Interfaces;

namespace Restaurant.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")] 
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetUsers()
        {
            var users = await _userRepository.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpPut("{id}/role")]
        public async Task<ActionResult> UpdateRole(int id, [FromBody] UpdateUserRoleDTO request)
        {
            try
            {
                var success = await _userRepository.UpdateUserRoleAsync(id, request.Role);
                if (!success) return NotFound(new { message = "Usuario no encontrado." });

                return Ok(new { message = "Rol actualizado correctamente." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            if (id == 1) return BadRequest(new { message = "No puedes eliminar al administrador principal." });

            var success = await _userRepository.DeleteUserAsync(id);
            if (!success) return NotFound(new { message = "Usuario no encontrado." });

            return Ok(new { message = "Usuario eliminado correctamente." });
        }
    }
}