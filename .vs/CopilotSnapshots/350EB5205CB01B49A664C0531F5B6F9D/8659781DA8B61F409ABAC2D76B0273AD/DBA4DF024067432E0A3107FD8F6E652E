using FirstAPI.Data;
using FirstAPI.Dtos.CategoryDtos;
using FirstAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController(AppDbContext appDb) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetCategories()
        {
            var categoryReturnDtos = appDb.Categories
                .Include(c => c.Products)
                .Select(category => new CategoryReturnDto
                {
                    Name = category.Name,
                    Description = category.Description,
                    CreatedAt = category.CreatedAt,
                    UpdatedAt = category.UpdatedAt,
                    Products = category.Products.Select(product => new ProductInCategoryReturnDto
                    {
                        Id = product.Id,
                        Name = product.Name,
                        Description = product.Description,
                        Price = product.Price,
                        CreatedAt = product.CreatedAt,
                        UpdatedAt = product.UpdatedAt
                    }).ToList()
                }).ToList();
            return Ok(categoryReturnDtos);
        }
        [HttpPost]
        public IActionResult Category(CategoryCreateDto categoryCreateDto)
        {
            var category = new Category
            {
                Name = categoryCreateDto.Name,
                Description = categoryCreateDto.Description,
                CreatedAt = DateTime.UtcNow
            };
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
            var category = appDb.Categories
                .Include(c => c.Products)
                .FirstOrDefault(c => c.Id == id);
            if (category == null)
            {
                return NotFound();
            }
            var categoryReturnDto = new CategoryReturnDto
            {
                Name = category.Name,
                Description = category.Description,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt,
                Products = category.Products.Select(product => new ProductInCategoryReturnDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    CreatedAt = product.CreatedAt,
                    UpdatedAt = product.UpdatedAt
                }).ToList()
            };

            return Ok(categoryReturnDto);
        }
        [HttpPut("{id}")]   
        public IActionResult UpdateCategory(int id, Category updatedCategory)
        {
            var category = appDb.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            category.Name = updatedCategory.Name;
            category.Description = updatedCategory.Description;
            category.UpdatedAt = DateTime.UtcNow;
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
