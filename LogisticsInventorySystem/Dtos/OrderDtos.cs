using System;
using System.ComponentModel.DataAnnotations;

namespace LogisticsInventorySystem.Dtos
{
    /// <summary>
    /// Read model for Orders returned by API endpoints.
    /// </summary>
    public class OrderReadDto
    {
        /// <summary>Order identifier.</summary>
        public int Id { get; set; }

        /// <summary>Product identifier for the order.</summary>
        public int ProductId { get; set; }

        /// <summary>Warehouse identifier for where the order is placed.</summary>
        public int WarehouseId { get; set; }

        /// <summary>Ordered quantity.</summary>
        public int Quantity { get; set; }

        /// <summary>Order status.</summary>
        public string Status { get; set; } = null!;

        /// <summary>Date the order was created.</summary>
        public DateTime OrderDate { get; set; }

        /// <summary>Optional product name for convenience.</summary>
        public string? ProductName { get; set; }

        /// <summary>Optional warehouse name for convenience.</summary>
        public string? WarehouseName { get; set; }
    }

    /// <summary>
    /// DTO for creating an Order.
    /// </summary>
    public class OrderCreateDto
    {
        /// <summary>Product identifier (required).</summary>
        [Required]
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        /// <summary>Warehouse identifier (required).</summary>
        [Required]
        [Range(1, int.MaxValue)]
        public int WarehouseId { get; set; }

        /// <summary>Quantity (required).</summary>
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        /// <summary>Status (required).</summary>
        [Required]
        [StringLength(100)]
        public string Status { get; set; } = null!;

        /// <summary>Order date (required).</summary>
        [Required]
        public DateTime OrderDate { get; set; }
    }

    /// <summary>
    /// DTO for updating an Order.
    /// </summary>
    public class OrderUpdateDto
    {
        /// <summary>Order identifier (required).</summary>
        [Required]
        public int Id { get; set; }

        /// <summary>Product identifier (required).</summary>
        [Required]
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        /// <summary>Warehouse identifier (required).</summary>
        [Required]
        [Range(1, int.MaxValue)]
        public int WarehouseId { get; set; }

        /// <summary>Quantity (required).</summary>
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        /// <summary>Status (required).</summary>
        [Required]
        [StringLength(100)]
        public string Status { get; set; } = null!;

        /// <summary>Order date (required).</summary>
        [Required]
        public DateTime OrderDate { get; set; }
    }
}
