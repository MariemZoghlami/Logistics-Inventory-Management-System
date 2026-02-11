using System;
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
    /// Controller for managing Orders.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Returns all orders.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderReadDto>>> GetOrders()
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Product)
                .Include(o => o.Warehouse)
                .Select(o => new OrderReadDto
                {
                    Id = o.Id,
                    ProductId = o.ProductId,
                    WarehouseId = o.WarehouseId,
                    Quantity = o.Quantity,
                    Status = o.Status,
                    OrderDate = o.OrderDate,
                    ProductName = o.Product.Name,
                    WarehouseName = o.Warehouse.Name
                })
                .ToListAsync();

            return Ok(orders);
        }

        /// <summary>
        /// Returns an order by id.
        /// </summary>
        /// <param name="id">Order id.</param>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderReadDto>> GetOrder(int id)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Product)
                .Include(o => o.Warehouse)
                .Where(o => o.Id == id)
                .Select(o => new OrderReadDto
                {
                    Id = o.Id,
                    ProductId = o.ProductId,
                    WarehouseId = o.WarehouseId,
                    Quantity = o.Quantity,
                    Status = o.Status,
                    OrderDate = o.OrderDate,
                    ProductName = o.Product.Name,
                    WarehouseName = o.Warehouse.Name
                })
                .FirstOrDefaultAsync();

            if (order == null)
                return NotFound();

            return Ok(order);
        }

        /// <summary>
        /// Creates a new order (Admin only).
        /// </summary>
        /// <param name="dto">Order create DTO.</param>
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<OrderReadDto>> CreateOrder([FromBody] OrderCreateDto dto)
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

            var order = new Order
            {
                ProductId = dto.ProductId,
                WarehouseId = dto.WarehouseId,
                Quantity = dto.Quantity,
                Status = dto.Status,
                OrderDate = dto.OrderDate
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Fetch related entities to return complete DTO
            var product = await _context.Products.FindAsync(dto.ProductId);
            var warehouse = await _context.Warehouses.FindAsync(dto.WarehouseId);

            var readDto = new OrderReadDto
            {
                Id = order.Id,
                ProductId = order.ProductId,
                WarehouseId = order.WarehouseId,
                Quantity = order.Quantity,
                Status = order.Status,
                OrderDate = order.OrderDate,
                ProductName = product?.Name,
                WarehouseName = warehouse?.Name
            };

            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, readDto);
        }

        /// <summary>
        /// Updates an existing order (Admin only).
        /// </summary>
        /// <param name="id">Order id (from route).</param>
        /// <param name="dto">Order update DTO.</param>
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateOrder(int id, [FromBody] OrderUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != dto.Id)
                return BadRequest(new { message = "Route id and body id do not match." });

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            // Verify Product exists
            var productExists = await _context.Products.AnyAsync(p => p.Id == dto.ProductId);
            if (!productExists)
                return BadRequest(new { message = "Product with the specified ID does not exist." });

            // Verify Warehouse exists
            var warehouseExists = await _context.Warehouses.AnyAsync(w => w.Id == dto.WarehouseId);
            if (!warehouseExists)
                return BadRequest(new { message = "Warehouse with the specified ID does not exist." });

            order.ProductId = dto.ProductId;
            order.WarehouseId = dto.WarehouseId;
            order.Quantity = dto.Quantity;
            order.Status = dto.Status;
            order.OrderDate = dto.OrderDate;

            _context.Orders.Update(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Deletes an order by id (Admin only).
        /// </summary>
        /// <param name="id">Order id.</param>
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
