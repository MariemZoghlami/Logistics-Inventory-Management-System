using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LogisticsInventorySystem.Data;
using LogisticsInventorySystem.Dtos;
using LogisticsInventorySystem.Models;

namespace LogisticsInventorySystem.Controllers
{
    /// <summary>
    /// Controller providing CRUD operations for Warehouses.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class WarehousesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public WarehousesController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Returns all warehouses.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WarehouseReadDto>>> GetWarehouses()
        {
            var warehouses = await _context.Warehouses
                .AsNoTracking()
                .Select(w => new WarehouseReadDto
                {
                    Id = w.Id,
                    Name = w.Name,
                    Location = w.Location
                })
                .ToListAsync();

            return Ok(warehouses);
        }

        /// <summary>
        /// Returns a warehouse by id.
        /// </summary>
        /// <param name="id">Warehouse id.</param>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<WarehouseReadDto>> GetWarehouse(int id)
        {
            var warehouse = await _context.Warehouses
                .AsNoTracking()
                .Where(w => w.Id == id)
                .Select(w => new WarehouseReadDto
                {
                    Id = w.Id,
                    Name = w.Name,
                    Location = w.Location
                })
                .FirstOrDefaultAsync();

            if (warehouse == null)
                return NotFound();

            return Ok(warehouse);
        }

        /// <summary>
        /// Creates a new warehouse (Admin only).
        /// </summary>
        /// <param name="dto">Warehouse create DTO.</param>
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<WarehouseReadDto>> CreateWarehouse([FromBody] WarehouseCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var warehouse = new Warehouse
            {
                Name = dto.Name,
                Location = dto.Location
            };

            _context.Warehouses.Add(warehouse);
            await _context.SaveChangesAsync();

            var readDto = new WarehouseReadDto
            {
                Id = warehouse.Id,
                Name = warehouse.Name,
                Location = warehouse.Location
            };

            return CreatedAtAction(nameof(GetWarehouse), new { id = warehouse.Id }, readDto);
        }

        /// <summary>
        /// Updates an existing warehouse (Admin only).
        /// </summary>
        /// <param name="id">Warehouse id (from route).</param>
        /// <param name="dto">Warehouse update DTO.</param>
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateWarehouse(int id, [FromBody] WarehouseUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != dto.Id)
                return BadRequest(new { message = "Route id and body id do not match." });

            var warehouse = await _context.Warehouses.FindAsync(id);
            if (warehouse == null)
                return NotFound();

            warehouse.Name = dto.Name;
            warehouse.Location = dto.Location;

            _context.Warehouses.Update(warehouse);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Deletes a warehouse by id (Admin only).
        /// </summary>
        /// <param name="id">Warehouse id.</param>
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteWarehouse(int id)
        {
            var warehouse = await _context.Warehouses.FindAsync(id);
            if (warehouse == null)
                return NotFound();

            _context.Warehouses.Remove(warehouse);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
