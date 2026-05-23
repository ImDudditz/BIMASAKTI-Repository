using System;
using System.Threading.Tasks;
using BimasaktiRepository.Backend.Engines;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace BimasaktiRepository.Backend.Services.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IJwtProvider _jwtProvider;

        public AuthController(AppDbContext context, IJwtProvider jwtProvider)
        {
            _context = context;
            _jwtProvider = jwtProvider;
        }

        public class RegisterDto
        {
            public string co_id { get; set; } = string.Empty;
            public string co_nm { get; set; } = string.Empty;
            public string user_id { get; set; } = string.Empty;
            public string user_nm { get; set; } = string.Empty;
            public string password { get; set; } = string.Empty;
            public string email1 { get; set; } = string.Empty;
            public string? email2 { get; set; }
            public string phone1 { get; set; } = string.Empty;
            public string? phone2 { get; set; }
            public string job_id { get; set; } = string.Empty;
            public string job_nm { get; set; } = string.Empty;
            public string dept_id { get; set; } = string.Empty;
            public string dept_nm { get; set; } = string.Empty;
            public UserRole role { get; set; }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.user_id) || string.IsNullOrWhiteSpace(dto.password) || string.IsNullOrWhiteSpace(dto.user_nm))
            {
                return BadRequest(new { message = "User ID, password, and display name are required." });
            }

            var exists = await _context.Users.AnyAsync(u => u.user_id.ToLower() == dto.user_id.ToLower());
            if (exists)
            {
                return BadRequest(new { message = "User ID is already taken." });
            }

            var user = new User
            {
                user_id = dto.user_id,
                user_nm = dto.user_nm,
                user_pass = BCrypt.Net.BCrypt.HashPassword(dto.password),
                co_id = string.IsNullOrWhiteSpace(dto.co_id) ? "CO_DEFAULT" : dto.co_id,
                co_nm = string.IsNullOrWhiteSpace(dto.co_nm) ? "Default Corporation" : dto.co_nm,
                email1 = string.IsNullOrWhiteSpace(dto.email1) ? $"{dto.user_id}@sakti.com" : dto.email1,
                email2 = dto.email2,
                phone1 = string.IsNullOrWhiteSpace(dto.phone1) ? "+62-800-000-000" : dto.phone1,
                phone2 = dto.phone2,
                job_id = string.IsNullOrWhiteSpace(dto.job_id) ? "JB_DEFAULT" : dto.job_id,
                job_nm = string.IsNullOrWhiteSpace(dto.job_nm) ? "General Employee" : dto.job_nm,
                dept_id = string.IsNullOrWhiteSpace(dto.dept_id) ? "DP_DEFAULT" : dto.dept_id,
                dept_nm = string.IsNullOrWhiteSpace(dto.dept_nm) ? "General Operations" : dto.dept_nm,
                role = dto.role,
                status = "Active",
                last_access = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var token = _jwtProvider.GenerateToken(user);
            return Ok(new
            {
                token,
                user = new
                {
                    id = user.user_id,
                    username = user.user_nm,
                    role = user.role.ToString()
                }
            });
        }

        public class LoginDto
        {
            public string Username { get; set; } = string.Empty; // Maps to user_id
            public string Password { get; set; } = string.Empty;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new { message = "User ID and password are required." });
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.user_id.ToLower() == dto.Username.ToLower());
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.user_pass))
            {
                return Unauthorized(new { message = "Invalid User ID or password." });
            }

            // Update last access timestamp
            user.last_access = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var token = _jwtProvider.GenerateToken(user);
            return Ok(new
            {
                token,
                user = new
                {
                    id = user.user_id,
                    username = user.user_nm,
                    role = user.role.ToString()
                }
            });
        }
    }
}
