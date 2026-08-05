using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Application.DTOs;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;

namespace Restaurant.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TableController : ControllerBase
    {
        private readonly ITableRepository _tableRepository;
        private readonly IMapper _mapper;

        public TableController(ITableRepository tableRepository, IMapper mapper)
        {
            _tableRepository = tableRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<TableDTO>>> GetAll()
        {
            int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            string currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value ?? "";

            var tables = await _tableRepository.GetAllAsync(currentUserId, currentUserRole);
            return Ok(_mapper.Map<IEnumerable<TableDTO>>(tables));
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] CreateTableDTO createTableDTO)
        {
            try
            {
                int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                var table = _mapper.Map<Table>(createTableDTO);

                var newTable = await _tableRepository.AddAsync(table, currentUserId);

                return Ok(new { message = "Mesa creada exitosamente", tableId = newTable.Id });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}/free")]
        public async Task<IActionResult> FreeTable(int id)
        {
            var result = await _tableRepository.FreeTableAsync(id);
            if (!result) return NotFound("Mesa no encontrada");

            return Ok();
        }
    }



}



