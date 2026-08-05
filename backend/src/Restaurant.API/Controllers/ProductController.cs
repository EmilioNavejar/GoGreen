using System.ComponentModel;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Restaurant.Application.DTOs;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;

namespace Restaurant.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public ProductController(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProductDTO>>> GetAll([FromQuery] bool includeInactive = false)
        {
            var products = await _productRepository.GetAllAsync(includeInactive);
            var productsDto = _mapper.Map<List<ProductDTO>>(products);

            return Ok(productsDto);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDTO>> Get(int id)
        {
            var productFromDb = await _productRepository.GetByIdAsync(id);

            if (productFromDb == null)
            {
                return NotFound($"No se encontro el producto con el ID {id}");
            }

            var productDTO = _mapper.Map<ProductDTO>(productFromDb);

            return Ok(productDTO);

        }

        [HttpPost]
        public async Task<ActionResult<ProductDTO>> Post([FromBody] CreateProductDTO createProductDTO)
        {
            var productEntity = _mapper.Map<Product>(createProductDTO);
            productEntity.IsActive = true;
            var newProducto = await _productRepository.AddAsync(productEntity,createProductDTO.ModifierGroupIds);
            var responseDto = _mapper.Map<ProductDTO>(newProducto);

            return CreatedAtAction(nameof(Get), new { id = responseDto.Id }, responseDto);

        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, [FromBody] UpdateProductDTO updateDTO)
        {
            var productFromDb = await _productRepository.GetByIdAsync(id, true);

            if (productFromDb == null)
            {
                return NotFound($"No se encontro el producto con el ID {id}");
            }

            _mapper.Map(updateDTO, productFromDb);

            await _productRepository.UpdateAsync(productFromDb,updateDTO.ModifierGroupIds);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            await _productRepository.DeleteAsync(product);

            return NoContent();
        }

        [HttpGet("{id:int}/recipe")]
        public async Task<ActionResult<List<RecipeDetailDTO>>> GetRecipe(int id)
        {
            var recipe = await _productRepository.GetRecipeAsync(id);

            var dtoList = _mapper.Map<List<RecipeDetailDTO>>(recipe);

            return Ok(dtoList);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id:int}/recipe")]
        public async Task<ActionResult> UpdateRecipe(int id, [FromBody] List<RecipeDetailDTO> recipeDto)
        {
            try
            {
                var newRecipe = recipeDto.Select(dto => new RecipeDetail
                {
                    IngredientId = dto.IngredientId,
                    QuantityNeeded = dto.QuantityNeeded
                }).ToList();

                await _productRepository.UpdateRecipeAsync(id, newRecipe);
                return Ok(new { message = "Receta guardada exitosamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}