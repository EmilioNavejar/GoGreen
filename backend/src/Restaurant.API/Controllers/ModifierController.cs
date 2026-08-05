using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Application.DTOs;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;

namespace Restaurant.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModifierController : ControllerBase
    {
        private readonly IModifierRepository _modifierRepository;
        private readonly IMapper _mapper;

        public ModifierController(IModifierRepository modifierRepository, IMapper mapper)
        {
            _modifierRepository = modifierRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<ModifierGroupDTO>>> Get()
        {
            var groups = await _modifierRepository.GetAllGroupsAsync();
            return Ok(_mapper.Map<List<ModifierGroupDTO>>(groups));
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] ModifierGroupDTO groupDto)
        {
            var group = _mapper.Map<ModifierGroup>(groupDto);
            await _modifierRepository.CreateGroupAsync(group);
            return Ok(new { message = "Modificador creado" });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] ModifierGroupDTO groupDto)
        {
            var group = _mapper.Map<ModifierGroup>(groupDto);
            group.Id = id;
            await _modifierRepository.UpdateGroupAsync(group);
            return Ok(new { message = "Modificador actualizado" });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _modifierRepository.DeleteGroupAsync(id);
            return Ok(new { message = "Modificador eliminado" });
        }
    }
}