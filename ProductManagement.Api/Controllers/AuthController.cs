using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ProductManagement.Application.Configurations;
using ProductManagement.Core.Entities.Users;
using ProductManagement.Core.Interface;
using ProductManagement.Application.DTOs.User;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ProductManagement.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly JwtSettings _jwtSettings;
        private readonly IUserRepository _users;

        public AuthController(JwtSettings jwtSettings, IUserRepository users)
        {
            _jwtSettings = jwtSettings;
            _users = users;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserDto user)
        {
            if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Password))
                return BadRequest(new { message = "Username and password are required" });

            var existing = await _users.GetByUsernameAsync(user.Username);
            if (existing == null)
                return Unauthorized(new { message = "Invalid credentials" });

            // TODO: replace with hash verification
            if (!string.Equals(existing.PasswordHash, user.Password))
                return Unauthorized(new { message = "Invalid credentials" });

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_jwtSettings.Secret);

            var now = DateTime.UtcNow;
            var minutes = _jwtSettings.ExpirationMinutes > 0 ? _jwtSettings.ExpirationMinutes : 1;
            var expires = now.AddMinutes(minutes);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, "Admin")
                }),
                NotBefore = now,
                Expires = expires,
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var jwtToken = tokenHandler.WriteToken(token);

            return Ok(new { token = jwtToken });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserDto user)
        {
            if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Password))
                return BadRequest(new { message = "Username and password are required" });

            var exists = await _users.ExistsAsync(user.Username);
            if (exists)
                return Conflict(new { message = "Username already exists" });

            var entity = new User
            {
                Username = user.Username,
                PasswordHash = user.Password,
                Roles = new[] { "User" },
                CreatedAtUtc = DateTime.UtcNow
            };

            await _users.CreateAsync(entity);
            return Ok(new { message = "User registered", username = user.Username });
        }
    }
}
