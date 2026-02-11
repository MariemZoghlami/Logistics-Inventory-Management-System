using System.ComponentModel.DataAnnotations;

namespace LogisticsInventorySystem.Dtos
{
    /// <summary>
    /// Login request DTO.
    /// </summary>
    public class LoginRequest
    {
        /// <summary>
        /// User email.
        /// </summary>
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email format is invalid.")]
        public string Email { get; set; }

        /// <summary>
        /// User password.
        /// </summary>
        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters.")]
        public string Password { get; set; }
    }

    /// <summary>
    /// Register request DTO.
    /// </summary>
    public class RegisterRequest
    {
        /// <summary>
        /// User full name.
        /// </summary>
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
        public string Name { get; set; }

        /// <summary>
        /// User email.
        /// </summary>
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email format is invalid.")]
        public string Email { get; set; }

        /// <summary>
        /// User password.
        /// </summary>
        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters.")]
        public string Password { get; set; }

        /// <summary>
        /// User role (default: "User").
        /// </summary>
        [StringLength(50)]
        public string Role { get; set; } = "User";
    }

    /// <summary>
    /// Login/Register response with JWT token.
    /// </summary>
    public class TokenResponse
    {
        /// <summary>
        /// JWT access token.
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// Token expiration time in minutes.
        /// </summary>
        public int ExpiresIn { get; set; }

        /// <summary>
        /// User ID.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// User email.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// User role.
        /// </summary>
        public string Role { get; set; }
    }
}
