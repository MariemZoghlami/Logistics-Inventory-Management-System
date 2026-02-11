using System.ComponentModel.DataAnnotations;

namespace LogisticsInventorySystem.Dtos
{
    /// <summary>
    /// DTO returned for reading user info.
    /// </summary>
    public class UserReadDto
    {
        /// <summary>User identifier.</summary>
        public int Id { get; set; }

        /// <summary>User's full name.</summary>
        public string Name { get; set; } = null!;

        /// <summary>User email address.</summary>
        public string Email { get; set; } = null!;

        /// <summary>User role (Operator | Manager).</summary>
        public string Role { get; set; } = null!;
    }

    /// <summary>
    /// DTO for creating a new user.
    /// </summary>
    public class UserCreateDto
    {
        /// <summary>Full name (required).</summary>
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = null!;

        /// <summary>Email (required).</summary>
        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string Email { get; set; } = null!;

        /// <summary>Password hash (required).</summary>
        [Required]
        [StringLength(200)]
        public string PasswordHash { get; set; } = null!;

        /// <summary>Role (optional, defaults to Operator).</summary>
        [StringLength(50)]
        public string Role { get; set; } = "Operator";
    }

    /// <summary>
    /// DTO for updating an existing user.
    /// </summary>
    public class UserUpdateDto
    {
        /// <summary>User identifier (required).</summary>
        [Required]
        public int Id { get; set; }

        /// <summary>Full name (required).</summary>
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = null!;

        /// <summary>Email (required).</summary>
        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string Email { get; set; } = null!;

        /// <summary>Password hash (required).</summary>
        [Required]
        [StringLength(200)]
        public string PasswordHash { get; set; } = null!;

        /// <summary>Role (optional).</summary>
        [StringLength(50)]
        public string Role { get; set; } = "Operator";
    }
}
