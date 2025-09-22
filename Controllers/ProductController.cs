using FirstAPI.Data;
using FirstAPI.Dtos.ProductDtos;
using FirstAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(AppDbContext appDb) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = appDb.Products
                .Include(p => p.Category)
                .ToList();
            var produductsReturnDto = products.Select(product => new ProductReturnDto
            {
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CreatedAt = product.CreatedAt,
                UpdateAt = product.UpdatedAt,
                Category = new CategoryInProductReturnDto
                {
                    Id = product.Category.Id,
                    Name = product.Category.Name,
                    Description = product.Category.Description
                }
            }).ToList();
            return Ok(produductsReturnDto);
        }
        [HttpPost]
        public IActionResult CreateProduct(ProductCreateDto productCreateDto)
        {
            var category = appDb.Categories.Find(productCreateDto.CategoryId);
            if (category == null) return BadRequest("Invalid CategoryId");
            var product = new Product
            {
                Name = productCreateDto.Name,
                Price = productCreateDto.Price,
                CategoryId = productCreateDto.CategoryId,
                CreatedAt = DateTime.UtcNow

            };
            appDb.Products.Add(product);
            appDb.SaveChanges();
            return Ok(product);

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
            var product = appDb.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            var productReturnDto = new ProductReturnDto
            {
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CreatedAt = product.CreatedAt,
                UpdateAt = product.UpdatedAt,
                Category = new CategoryInProductReturnDto
                {
                    Id = product.Category.Id,
                    Name = product.Category.Name,
                    Description = product.Category.Description

                }

            };

            return Ok(productReturnDto);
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


