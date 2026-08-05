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
    [Authorize(Roles = "Admin")]
    public class IngredientController : ControllerBase
    {
        private readonly IIngredientRepository _ingredientRepository;
        private readonly IMapper _mapper;

        public IngredientController(IIngredientRepository ingredientRepository, IMapper mapper)
        {
            _ingredientRepository = ingredientRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<IngredientDTO>>> GetAll()
        {
            var ingredients = await _ingredientRepository.GetAllAsync();
            return Ok(_mapper.Map<List<IngredientDTO>>(ingredients));
        }

        [HttpPost]
        public async Task<ActionResult<IngredientDTO>> Create([FromBody] CreateIngredientDTO createDTO)
        {
            var ingredient = _mapper.Map<Ingredient>(createDTO);
            var newIngredient = await _ingredientRepository.CreateAsync(ingredient);
            return Ok(_mapper.Map<IngredientDTO>(newIngredient));
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<IngredientDTO>> Update(int id, [FromBody] CreateIngredientDTO updateDTO)
        {
            var ingredient = _mapper.Map<Ingredient>(updateDTO);
            var updatedIngredient = await _ingredientRepository.UpdateAsync(id, ingredient);

            if (updatedIngredient == null) return NotFound("Ingrediente no encontrado");

            return Ok(_mapper.Map<IngredientDTO>(updatedIngredient));
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _ingredientRepository.DeleteAsync(id);
            if (!result) return NotFound();
            return Ok();
        }

        [HttpPut("{id:int}/stock")]
        public async Task<ActionResult> UpdateStock(int id, [FromBody] UpdateStockDTO dto)
        {
            var result = await _ingredientRepository.UpdateStockAsync(id, dto.QuantityToAdd);
            if (!result) return NotFound();
            return Ok(new { message = "Stock actualizado correctamente" });
        }
    }
}