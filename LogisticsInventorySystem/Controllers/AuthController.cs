using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LogisticsInventorySystem.Data;
using LogisticsInventorySystem.Dtos;
using LogisticsInventorySystem.Models;
using LogisticsInventorySystem.Services;

namespace LogisticsInventorySystem.Controllers
{
    /// <summary>
    /// Authentication controller for user registration and login.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHashService _passwordHashService;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IConfiguration _configuration;

        public AuthController(
            ApplicationDbContext context,
            IPasswordHashService passwordHashService,
            IJwtTokenService jwtTokenService,
            IConfiguration configuration)
        {
            _context = context;
            _passwordHashService = passwordHashService;
            _jwtTokenService = jwtTokenService;
            _configuration = configuration;
        }

        /// <summary>
        /// Registers a new user and returns a JWT token.
        /// </summary>
        /// <param name="request">Registration details.</param>
        /// <returns>Token response with JWT access token.</returns>
        [HttpPost("register")]
        public async Task<ActionResult<TokenResponse>> Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check if email already exists
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (existingUser != null)
                return BadRequest(new { message = "Email is already registered." });

            // Hash the password and create new user
            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                PasswordHash = _passwordHashService.HashPassword(request.Password),
                Role = request.Role
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Generate JWT token
            var token = _jwtTokenService.GenerateToken(user.Id, user.Email, user.Role);
            var expirationMinutes = int.Parse(_configuration.GetSection("JwtSettings")["ExpirationMinutes"] ?? "60");

            return Ok(new TokenResponse
            {
                Token = token,
                ExpiresIn = expirationMinutes,
                UserId = user.Id,
                Email = user.Email,
                Role = user.Role
            });
        }

        /// <summary>
        /// Logs in a user and returns a JWT token.
        /// </summary>
        /// <param name="request">Login credentials.</param>
        /// <returns>Token response with JWT access token.</returns>
        [HttpPost("login")]
        public async Task<ActionResult<TokenResponse>> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Find user by email
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
                return Unauthorized(new { message = "Invalid email or password." });

            // Verify password
            if (!_passwordHashService.VerifyPassword(request.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid email or password." });

            // Generate JWT token
            var token = _jwtTokenService.GenerateToken(user.Id, user.Email, user.Role);
            var expirationMinutes = int.Parse(_configuration.GetSection("JwtSettings")["ExpirationMinutes"] ?? "60");

            return Ok(new TokenResponse
            {
                Token = token,
                ExpiresIn = expirationMinutes,
                UserId = user.Id,
                Email = user.Email,
                Role = user.Role
            });
        }
    }
}
