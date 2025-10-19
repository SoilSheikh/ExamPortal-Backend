using ExamPortalBackend.Data;
using ExamPortalBackend.Helpers;
using ExamPortalBackend.Models;
using ExamPortalBackend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using ExamPortalBackend.Dto;


namespace ExamPortalBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext context;
        private readonly JwtService jwtService;

        public AuthController(AppDbContext context, JwtService jwtService)
        {
            this.context = context;
            this.jwtService = jwtService;
        }
        [HttpPost("register")]
        public IActionResult Register(User user)
        {
            if(context.Users.Any(u => u.Email == user.Email))
            {
                return BadRequest("Email already exists");
            }
            if(user.Role == "Admin" && context.Users.Any(u=>u.Role == "Admin"))
            {
                return BadRequest("An Admin account already exists.");
            }
            user.PasswordHash = PasswordHelper.HashPassword(user.PasswordHash);
            context.Users.Add(user);
            context.SaveChanges();
            return Ok("User registered successfully");
        }
        [HttpPost("login")]
        public IActionResult Login(LoginDto login)
        {
            var user = context.Users.FirstOrDefault(u => u.Email == login.Email);
            if(user == null)
            {
                return NotFound("User not found");
            }
            var hashed = PasswordHelper.HashPassword(login.PasswordHash);
            if(hashed != user.PasswordHash)
            {
                return Unauthorized("Invalid password");
            }
            var token = jwtService.GenerateToken(user.Email, user.Role);
            return Ok(new { Token = token, Role = user.Role, UserId = user.Id });
        }
    }
}
