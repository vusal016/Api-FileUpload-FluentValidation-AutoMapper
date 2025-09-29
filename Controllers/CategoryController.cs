using FirstAPI.Data;
using FirstAPI.Dtos.CategoryDtos;
using FirstAPI.Models;
using FirstAPI.Helpers;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using FirstAPI.Mapper;

namespace FirstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController(AppDbContext appDb, IValidator<CategoryCreateDto> validator, IMapper mapper) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetCategories()
        {
            var categories = appDb.Categories
                .Include(c => c.Products)
                .ToList();

            var categoryReturnDtos = mapper.Map<List<CategoryReturnDto>>(categories);

            return Ok(categoryReturnDtos);
        }

        [HttpPost]
        public async Task<IActionResult> Category([FromForm] CategoryCreateDto categoryCreateDto)
        {
            // Validate using FluentValidation
            var validationResult = await validator.ValidateAsync(categoryCreateDto);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return BadRequest(ModelState);
            }
            var category = mapper.Map<Category>(categoryCreateDto);

            appDb.Categories.Add(category);
            appDb.SaveChanges();
            return CreatedAtAction(nameof(GetCategories), new { id = category.Id }, category);
        }

        [HttpPost]
        [Route("bulk")]
        public IActionResult BulkInsertCategories(List<Category> categories)
        {
            appDb.Categories.AddRange(categories);
            appDb.SaveChanges();
            return Ok(new { Message = $"{categories.Count} categories inserted successfully." });
        }

        [HttpGet("{id}")]
        public IActionResult GetbyId(int id)
        {
            var data = Request;
            var category = appDb.Categories
                .Include(c => c.Products)
                .FirstOrDefault(c => c.Id == id);
            if (category == null) return NotFound();
            var categoryReturnDto = mapper.Map<CategoryReturnDto>(category);
            return Ok(categoryReturnDto);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateCategory([FromRoute] int id, [FromForm] CategoryUpdateDto categoryUpdateDto)
        {
            var category = appDb.Categories.Find(id);
            if (category == null) return NotFound();
            string oldImageUrl = category.ImageUrl;
            mapper.Map(categoryUpdateDto, category);
            if (categoryUpdateDto.File != null)
            {

                FileManager.DeleteFile("images", oldImageUrl);


            }
          
            appDb.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(int id)
        {
            var category = appDb.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            appDb.Categories.Remove(category);
            appDb.SaveChanges();
            return NoContent();
        }

        [HttpPatch]
        [Route("{id}")]
        public IActionResult RenameCategory(int id, [FromBody] string newName)
        {
            var category = appDb.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            category.Name = newName;
            category.UpdatedAt = DateTime.UtcNow;
            appDb.SaveChanges();
            return NoContent();
        }
    }
}
