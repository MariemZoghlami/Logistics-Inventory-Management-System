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
    /// Controller for managing Shipments.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ShipmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ShipmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Returns all shipments.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShipmentReadDto>>> GetShipments()
        {
            var shipments = await _context.Shipments
                .AsNoTracking()
                .Include(s => s.Order)
                    .ThenInclude(o => o.Product)
                .Include(s => s.ShippedFromWarehouse)
                .Select(s => new ShipmentReadDto
                {
                    Id = s.Id,
                    OrderId = s.OrderId,
                    ShippedFromWarehouseId = s.ShippedFromWarehouseId,
                    ShippedTo = s.ShippedTo,
                    Status = s.Status,
                    OrderProductName = s.Order.Product.Name,
                    WarehouseName = s.ShippedFromWarehouse.Name
                })
                .ToListAsync();

            return Ok(shipments);
        }

        /// <summary>
        /// Returns a shipment by id.
        /// </summary>
        /// <param name="id">Shipment id.</param>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ShipmentReadDto>> GetShipment(int id)
        {
            var shipment = await _context.Shipments
                .AsNoTracking()
                .Include(s => s.Order)
                    .ThenInclude(o => o.Product)
                .Include(s => s.ShippedFromWarehouse)
                .Where(s => s.Id == id)
                .Select(s => new ShipmentReadDto
                {
                    Id = s.Id,
                    OrderId = s.OrderId,
                    ShippedFromWarehouseId = s.ShippedFromWarehouseId,
                    ShippedTo = s.ShippedTo,
                    Status = s.Status,
                    OrderProductName = s.Order.Product.Name,
                    WarehouseName = s.ShippedFromWarehouse.Name
                })
                .FirstOrDefaultAsync();

            if (shipment == null)
                return NotFound();

            return Ok(shipment);
        }

        /// <summary>
        /// Creates a new shipment (Admin only).
        /// </summary>
        /// <param name="dto">Shipment create DTO.</param>
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ShipmentReadDto>> CreateShipment([FromBody] ShipmentCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verify Order exists
            var orderExists = await _context.Orders.AnyAsync(o => o.Id == dto.OrderId);
            if (!orderExists)
                return BadRequest(new { message = "Order with the specified ID does not exist." });

            // Verify Warehouse exists
            var warehouseExists = await _context.Warehouses.AnyAsync(w => w.Id == dto.ShippedFromWarehouseId);
            if (!warehouseExists)
                return BadRequest(new { message = "Warehouse with the specified ID does not exist." });

            var shipment = new Shipment
            {
                OrderId = dto.OrderId,
                ShippedFromWarehouseId = dto.ShippedFromWarehouseId,
                ShippedTo = dto.ShippedTo,
                Status = dto.Status
            };

            _context.Shipments.Add(shipment);
            await _context.SaveChangesAsync();

            // Fetch related entities to return complete DTO
            var order = await _context.Orders
                .Include(o => o.Product)
                .FirstOrDefaultAsync(o => o.Id == dto.OrderId);
            var warehouse = await _context.Warehouses.FindAsync(dto.ShippedFromWarehouseId);

            var readDto = new ShipmentReadDto
            {
                Id = shipment.Id,
                OrderId = shipment.OrderId,
                ShippedFromWarehouseId = shipment.ShippedFromWarehouseId,
                ShippedTo = shipment.ShippedTo,
                Status = shipment.Status,
                OrderProductName = order?.Product?.Name,
                WarehouseName = warehouse?.Name
            };

            return CreatedAtAction(nameof(GetShipment), new { id = shipment.Id }, readDto);
        }

        /// <summary>
        /// Updates an existing shipment (Admin only).
        /// </summary>
        /// <param name="id">Shipment id (from route).</param>
        /// <param name="dto">Shipment update DTO.</param>
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateShipment(int id, [FromBody] ShipmentUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != dto.Id)
                return BadRequest(new { message = "Route id and body id do not match." });

            var shipment = await _context.Shipments.FindAsync(id);
            if (shipment == null)
                return NotFound();

            // Verify Order exists
            var orderExists = await _context.Orders.AnyAsync(o => o.Id == dto.OrderId);
            if (!orderExists)
                return BadRequest(new { message = "Order with the specified ID does not exist." });

            // Verify Warehouse exists
            var warehouseExists = await _context.Warehouses.AnyAsync(w => w.Id == dto.ShippedFromWarehouseId);
            if (!warehouseExists)
                return BadRequest(new { message = "Warehouse with the specified ID does not exist." });

            shipment.OrderId = dto.OrderId;
            shipment.ShippedFromWarehouseId = dto.ShippedFromWarehouseId;
            shipment.ShippedTo = dto.ShippedTo;
            shipment.Status = dto.Status;

            _context.Shipments.Update(shipment);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Deletes a shipment by id (Admin only).
        /// </summary>
        /// <param name="id">Shipment id.</param>
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteShipment(int id)
        {
            var shipment = await _context.Shipments.FindAsync(id);
            if (shipment == null)
                return NotFound();

            _context.Shipments.Remove(shipment);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
