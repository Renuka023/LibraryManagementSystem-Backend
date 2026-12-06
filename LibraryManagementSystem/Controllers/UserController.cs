using AutoMapper;
using LibraryManagementSystem.Application.DTOs;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext dbContext;
        private readonly IMapper mapper;
        private readonly IConfiguration configuration;

        public UserController(AppDbContext dbContext, IMapper mapper, IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.mapper = mapper;
            this.configuration = configuration;
        }
        [HttpGet("Admins")]
        
        public IActionResult GetAdmins()
        {
            var admins = dbContext.Admins
                .Select(a => new AdminDto
                {
                    LibraryId = a.LibraryId,
                    AdminName = a.AdminName,
                    Email = a.Email
                })
                .ToList();

            return Ok(admins);
        }
        [HttpGet("Admins/{id}")]
        
        public IActionResult GetAdminById(int id)
        {
            try
            {
                var admin = dbContext.Admins
                    .FirstOrDefault(a => a.LibraryId == id);

                if (admin == null)
                {
                    return NotFound("Admin data not found");
                }

                var result = new AdminDto
                {
                    LibraryId = admin.LibraryId,
                    AdminName = admin.AdminName,
                    Email = admin.Email
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("Login")]
        [AllowAnonymous]
        public IActionResult Postlogin([FromBody] LoginRequestDto dto)
        {
            try
            {
                // 1. Check admin name and password
                var admin = dbContext.Admins.FirstOrDefault(a =>
                    a.AdminName == dto.AdminName &&
                    a.Password == dto.Password);

                if (admin == null)
                {
                    return Unauthorized("Invalid AdminName or Password");
                }

                // 2. Get JWT settings
                var jwtSettings = configuration.GetSection("JwtSettings");

                var secretKey = jwtSettings["Key"];
                var issuer = jwtSettings["Issuer"];
                var audience = jwtSettings["Audience"];

                if (string.IsNullOrWhiteSpace(secretKey) ||
                    string.IsNullOrWhiteSpace(issuer) ||
                    string.IsNullOrWhiteSpace(audience))
                {
                    return StatusCode(500, "JWT settings are missing");
                }

                // 3. Create claims
                var claims = new[]
                {
            new Claim("LibraryId", admin.LibraryId.ToString()),
            new Claim("AdminName", admin.AdminName),
            new Claim(ClaimTypes.Role, "Admin")
        };

                // 4. Create signing key
                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(secretKey));

                var creds = new SigningCredentials(
                    key, SecurityAlgorithms.HmacSha256);

                // 5. Generate JWT token
                var token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(15),
                    signingCredentials: creds);

                var tokenKey = new JwtSecurityTokenHandler().WriteToken(token);

                // 6. Return response
                var result = new LoginResponseDto
                {
                    AdminName = admin.AdminName,
                    Token = tokenKey
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
