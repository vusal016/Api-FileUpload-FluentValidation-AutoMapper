using FirstAPI.Data;
using FirstAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController(AppDbContext appDb) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetCategories()
        {
            var categories = appDb.Categories.ToList();
            return Ok(categories);
        }
        [HttpPost]
        public IActionResult Category(Category category)
        {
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
            var category = appDb.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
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
