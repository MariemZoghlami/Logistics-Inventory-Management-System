using System.ComponentModel.DataAnnotations;

namespace LogisticsInventorySystem.Dtos
{
    /// <summary>
    /// Read model for Product returned by API endpoints.
    /// </summary>
    public class ProductReadDto
    {
        /// <summary>Product identifier.</summary>
        public int Id { get; set; }

        /// <summary>Product name.</summary>
        public string Name { get; set; } = null!;

        /// <summary>Stock Keeping Unit.</summary>
        public string SKU { get; set; } = null!;

        /// <summary>Optional product description.</summary>
        public string? Description { get; set; }

        /// <summary>Product price.</summary>
        public decimal Price { get; set; }

        /// <summary>Available quantity.</summary>
        public int Quantity { get; set; }
    }

    /// <summary>
    /// DTO for creating a new Product.
    /// </summary>
    public class ProductCreateDto
    {
        /// <summary>Product name (required).</summary>
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = null!;

        /// <summary>SKU (required).</summary>
        [Required]
        [StringLength(100)]
        public string SKU { get; set; } = null!;

        /// <summary>Optional description.</summary>
        [StringLength(1000)]
        public string? Description { get; set; }

        /// <summary>Price (required).</summary>
        [Required]
        [Range(0.0, 9999999.99)]
        public decimal Price { get; set; }

        /// <summary>Quantity (required).</summary>
        [Required]
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }
    }

    /// <summary>
    /// DTO for updating an existing Product.
    /// </summary>
    public class ProductUpdateDto
    {
        /// <summary>Product identifier (required).</summary>
        [Required]
        public int Id { get; set; }

        /// <summary>Product name (required).</summary>
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = null!;

        /// <summary>SKU (required).</summary>
        [Required]
        [StringLength(100)]
        public string SKU { get; set; } = null!;

        /// <summary>Optional description.</summary>
        [StringLength(1000)]
        public string? Description { get; set; }

        /// <summary>Price (required).</summary>
        [Required]
        [Range(0.0, 9999999.99)]
        public decimal Price { get; set; }

        /// <summary>Quantity (required).</summary>
        [Required]
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
