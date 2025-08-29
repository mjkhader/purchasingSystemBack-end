using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PurchasingSystemAPI.Models;

namespace PurchasingSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context) => _context = context;


        [HttpGet]
        [Authorize] // access to all (admin, user)
        public async Task<IActionResult> GetProducts()
        {
            var products = await _context.Products.OrderBy(g => g.ProdEnglishName).ToArrayAsync();
            return Ok(products);
        }


        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct(int id, Product product)
        {
            var existing = await _context.Products.FindAsync(id);
            if (existing == null) return NotFound();
            existing.ProdArabicName = product.ProdArabicName;
            existing.ProdEnglishName = product.ProdEnglishName;
            existing.Status = product.Status;
            existing.VendorId = product.VendorId;
            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var existing = await _context.Products.FindAsync(id);
            if (existing == null) return NotFound();
            _context.Products.Remove(existing);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
