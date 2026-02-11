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
    /// Controller providing CRUD operations for Inventory entries.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InventoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public InventoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Returns all inventory records (includes product and warehouse names).
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventoryReadDto>>> GetInventories()
        {
            var inventories = await _context.Inventory
                .AsNoTracking()
                .Include(i => i.Product)
                .Include(i => i.Warehouse)
                .Select(i => new InventoryReadDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    WarehouseId = i.WarehouseId,
                    Quantity = i.Quantity,
                    ProductName = i.Product.Name,
                    WarehouseName = i.Warehouse.Name
                })
                .ToListAsync();

            return Ok(inventories);
        }

        /// <summary>
        /// Returns an inventory record by id.
        /// </summary>
        /// <param name="id">Inventory id.</param>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<InventoryReadDto>> GetInventory(int id)
        {
            var inventory = await _context.Inventory
                .AsNoTracking()
                .Include(i => i.Product)
                .Include(i => i.Warehouse)
                .Where(i => i.Id == id)
                .Select(i => new InventoryReadDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    WarehouseId = i.WarehouseId,
                    Quantity = i.Quantity,
                    ProductName = i.Product.Name,
                    WarehouseName = i.Warehouse.Name
                })
                .FirstOrDefaultAsync();

            if (inventory == null)
                return NotFound();

            return Ok(inventory);
        }

        /// <summary>
        /// Creates a new inventory record (Admin only).
        /// </summary>
        /// <param name="dto">Inventory create DTO.</param>
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<InventoryReadDto>> CreateInventory([FromBody] InventoryCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verify Product exists
            var productExists = await _context.Products.AnyAsync(p => p.Id == dto.ProductId);
            if (!productExists)
                return BadRequest(new { message = "Product with the specified ID does not exist." });

            // Verify Warehouse exists
            var warehouseExists = await _context.Warehouses.AnyAsync(w => w.Id == dto.WarehouseId);
            if (!warehouseExists)
                return BadRequest(new { message = "Warehouse with the specified ID does not exist." });

            var inventory = new Inventory
            {
                ProductId = dto.ProductId,
                WarehouseId = dto.WarehouseId,
                Quantity = dto.Quantity
            };

            _context.Inventory.Add(inventory);
            await _context.SaveChangesAsync();

            // Fetch related entities to return complete DTO
            var product = await _context.Products.FindAsync(dto.ProductId);
            var warehouse = await _context.Warehouses.FindAsync(dto.WarehouseId);

            var readDto = new InventoryReadDto
            {
                Id = inventory.Id,
                ProductId = inventory.ProductId,
                WarehouseId = inventory.WarehouseId,
                Quantity = inventory.Quantity,
                ProductName = product?.Name,
                WarehouseName = warehouse?.Name
            };

            return CreatedAtAction(nameof(GetInventory), new { id = inventory.Id }, readDto);
        }

        /// <summary>
        /// Updates an existing inventory record (Admin only).
        /// </summary>
        /// <param name="id">Inventory id (from route).</param>
        /// <param name="dto">Inventory update DTO.</param>
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateInventory(int id, [FromBody] InventoryUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != dto.Id)
                return BadRequest(new { message = "Route id and body id do not match." });

            var inventory = await _context.Inventory.FindAsync(id);
            if (inventory == null)
                return NotFound();

            // Verify Product exists
            var productExists = await _context.Products.AnyAsync(p => p.Id == dto.ProductId);
            if (!productExists)
                return BadRequest(new { message = "Product with the specified ID does not exist." });

            // Verify Warehouse exists
            var warehouseExists = await _context.Warehouses.AnyAsync(w => w.Id == dto.WarehouseId);
            if (!warehouseExists)
                return BadRequest(new { message = "Warehouse with the specified ID does not exist." });

            inventory.ProductId = dto.ProductId;
            inventory.WarehouseId = dto.WarehouseId;
            inventory.Quantity = dto.Quantity;

            _context.Inventory.Update(inventory);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Deletes an inventory record by id (Admin only).
        /// </summary>
        /// <param name="id">Inventory id.</param>
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteInventory(int id)
        {
            var inventory = await _context.Inventory.FindAsync(id);
            if (inventory == null)
                return NotFound();

            _context.Inventory.Remove(inventory);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
