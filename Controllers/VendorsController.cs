using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PurchasingSystemAPI.Models;

namespace PurchasingSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public VendorsController(ApplicationDbContext context) => _context = context;

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetVendors() =>
            Ok(await _context.Vendors.Include(v => v.Products).ToListAsync());

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddVendor(Vendor vendor)
        {
            _context.Vendors.Add(vendor);
            await _context.SaveChangesAsync();
            return Ok(vendor);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateVendor(int id, Vendor vendor)
        {
            var existing = await _context.Vendors.FindAsync(id);
            if (existing == null) return NotFound();
            existing.VendorAName = vendor.VendorAName;
            existing.VendorEName = vendor.VendorEName;
            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteVendor(int id)
        {
            var existing = await _context.Vendors.FindAsync(id);
            if (existing == null) return NotFound();
            _context.Vendors.Remove(existing);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
