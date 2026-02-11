using System.ComponentModel.DataAnnotations;

namespace LogisticsInventorySystem.Dtos
{
    /// <summary>
    /// Read model for Warehouse returned by API endpoints.
    /// </summary>
    public class WarehouseReadDto
    {
        /// <summary>Warehouse identifier.</summary>
        public int Id { get; set; }

        /// <summary>Warehouse name.</summary>
        public string Name { get; set; } = null!;

        /// <summary>Warehouse location/address.</summary>
        public string Location { get; set; } = null!;
    }

    /// <summary>
    /// DTO for creating a Warehouse.
    /// </summary>
    public class WarehouseCreateDto
    {
        /// <summary>Warehouse name (required).</summary>
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = null!;

        /// <summary>Location (required).</summary>
        [Required]
        [StringLength(500)]
        public string Location { get; set; } = null!;
    }

    /// <summary>
    /// DTO for updating an existing Warehouse.
    /// </summary>
    public class WarehouseUpdateDto
    {
        /// <summary>Warehouse identifier (required).</summary>
        [Required]
        public int Id { get; set; }

        /// <summary>Warehouse name (required).</summary>
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = null!;

        /// <summary>Location (required).</summary>
        [Required]
        [StringLength(500)]
        public string Location { get; set; } = null!;
    }
}
