using System.ComponentModel.DataAnnotations;

namespace LogisticsInventorySystem.Dtos
{
    /// <summary>
    /// Read model for Shipments returned by API endpoints.
    /// </summary>
    public class ShipmentReadDto
    {
        /// <summary>Shipment identifier.</summary>
        public int Id { get; set; }

        /// <summary>Order identifier associated with the shipment.</summary>
        public int OrderId { get; set; }

        /// <summary>Warehouse identifier from which the shipment is sent.</summary>
        public int ShippedFromWarehouseId { get; set; }

        /// <summary>Destination address or recipient.</summary>
        public string ShippedTo { get; set; } = null!;

        /// <summary>Shipment status.</summary>
        public string Status { get; set; } = null!;

        /// <summary>Optional product name for convenience.</summary>
        public string? OrderProductName { get; set; }

        /// <summary>Optional warehouse name for convenience.</summary>
        public string? WarehouseName { get; set; }
    }

    /// <summary>
    /// DTO for creating a Shipment.
    /// </summary>
    public class ShipmentCreateDto
    {
        /// <summary>Order identifier (required).</summary>
        [Required]
        [Range(1, int.MaxValue)]
        public int OrderId { get; set; }

        /// <summary>Shipped-from warehouse identifier (required).</summary>
        [Required]
        [Range(1, int.MaxValue)]
        public int ShippedFromWarehouseId { get; set; }

        /// <summary>Destination address or recipient (required).</summary>
        [Required]
        [StringLength(500)]
        public string ShippedTo { get; set; } = null!;

        /// <summary>Shipment status (required).</summary>
        [Required]
        [StringLength(100)]
        public string Status { get; set; } = null!;
    }

    /// <summary>
    /// DTO for updating a Shipment.
    /// </summary>
    public class ShipmentUpdateDto
    {
        /// <summary>Shipment identifier (required).</summary>
        [Required]
        public int Id { get; set; }

        /// <summary>Order identifier (required).</summary>
        [Required]
        [Range(1, int.MaxValue)]
        public int OrderId { get; set; }

        /// <summary>Shipped-from warehouse identifier (required).</summary>
        [Required]
        [Range(1, int.MaxValue)]
        public int ShippedFromWarehouseId { get; set; }

        /// <summary>Destination address or recipient (required).</summary>
        [Required]
        [StringLength(500)]
        public string ShippedTo { get; set; } = null!;

        /// <summary>Shipment status (required).</summary>
        [Required]
        [StringLength(100)]
        public string Status { get; set; } = null!;
    }
}
