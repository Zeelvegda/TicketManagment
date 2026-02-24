using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TicketManagment.Data;
using TicketManagment.Models;
using BCrypt.Net;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpGet("testhash")]
    public IActionResult TestHash()
    {
        string hash = BCrypt.Net.BCrypt.HashPassword("123456");
        return Ok(hash);
    }

    [HttpGet("reset")]
    public IActionResult ResetPassword(string email)
    {
        var user = _context.Users.FirstOrDefault(u => u.Email == email);

        if (user == null)
            return NotFound("User not found");

        user.Password = BCrypt.Net.BCrypt.HashPassword("123456");

        _context.SaveChanges();

        return Ok("Password reset successfully");
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDto dto)
    {
        var user = _context.Users
            .Include(u => u.Role)
            .FirstOrDefault(u => u.Email == dto.Email);

        if (user == null)
            return Unauthorized("Invalid credentials");

        // 🔐 Verify bcrypt password
        bool validPassword = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);

        if (!validPassword)
            return Unauthorized("Invalid credentials");

        // 🔑 Create Claims
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.Name)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.Now.AddHours(2),
            signingCredentials: creds
        );

        return Ok(new
        {
            token = new JwtSecurityTokenHandler().WriteToken(token),
            role = user.Role.Name
        });
    }
}