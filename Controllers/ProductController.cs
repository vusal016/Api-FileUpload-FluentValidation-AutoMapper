using FirstAPI.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(AppDbContext appDb) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = appDb.Products.ToList();
            return Ok(products);
        }
        [HttpPost]
        public IActionResult Product(Models.Product product)
        {
            appDb.Products.Add(product);
            appDb.SaveChanges();
            return CreatedAtAction(nameof(GetProducts), new { id = product.Id }, product);
        }
        [HttpPost]
        [Route("bulk")]
        public IActionResult BulkInsertProducts(List<Models.Product> products)
        {
            appDb.Products.AddRange(products);
            appDb.SaveChanges();
            return Ok(new { Message = $"{products.Count} products inserted successfully." });
        }
        [HttpGet("{id}")]
        public IActionResult GetbyId(int id)
        {
            var product = appDb.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, Models.Product updatedProduct)
        {
            var product = appDb.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            product.CategoryId = updatedProduct.CategoryId;
            product.UpdatedAt = DateTime.UtcNow;
            appDb.SaveChanges();
            return NoContent();
         
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = appDb.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            appDb.Products.Remove(product);
            appDb.SaveChanges();
            return NoContent();
        }   

    }
}
          

