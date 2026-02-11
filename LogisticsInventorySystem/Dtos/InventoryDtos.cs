using System.ComponentModel.DataAnnotations;

namespace LogisticsInventorySystem.Dtos
{
    /// <summary>
    /// Read model for Inventory entries.
    /// </summary>
    public class InventoryReadDto
    {
        /// <summary>Inventory identifier.</summary>
        public int Id { get; set; }

        /// <summary>Product identifier.</summary>
        public int ProductId { get; set; }

        /// <summary>Warehouse identifier.</summary>
        public int WarehouseId { get; set; }

        /// <summary>Quantity available at the warehouse.</summary>
        public int Quantity { get; set; }

        /// <summary>Optional product name for convenience.</summary>
        public string? ProductName { get; set; }

        /// <summary>Optional warehouse name for convenience.</summary>
        public string? WarehouseName { get; set; }
    }

    /// <summary>
    /// DTO for creating an inventory record.
    /// </summary>
    public class InventoryCreateDto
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
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }
    }

    /// <summary>
    /// DTO for updating an inventory record.
    /// </summary>
    public class InventoryUpdateDto
    {
        /// <summary>Inventory identifier (required).</summary>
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
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
