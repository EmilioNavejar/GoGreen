using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Application.DTOs;
using Restaurant.Application.Interfaces;

namespace Restaurant.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")] 
    public class CashRegisterController : ControllerBase
    {
        private readonly ICashRegisterRepository _cashRegisterRepository;

        public CashRegisterController(ICashRegisterRepository cashRegisterRepository)
        {
            _cashRegisterRepository = cashRegisterRepository;
        }

        [HttpGet("current")]
        public async Task<ActionResult<CashRegisterDTO>> GetCurrent()
        {
            var register = await _cashRegisterRepository.GetActiveRegisterAsync();
            
            return Ok(register);
        }

        [HttpPost("open")]
        public async Task<ActionResult> Open([FromBody] OpenRegisterDTO request)
        {
            try
            {
                int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _cashRegisterRepository.OpenRegisterAsync(currentUserId, request.StartingCash);
                
                return Ok(new { message = "Caja abierta exitosamente." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("close")]
        public async Task<ActionResult<CashRegisterDTO>> Close([FromBody] CloseRegisterDTO request)
        {
            try
            {
                int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var summary = await _cashRegisterRepository.CloseRegisterAsync(currentUserId, request.ActualCash);
                
                return Ok(summary);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}