using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using BCrypt.Net;
using Assignment_Submission_Management_System.Data;
using Assignment_Submission_Management_System.DTOs.Auth;
using Assignment_Submission_Management_System.Interfaces.Services;
using Assignment_Submission_Management_System.Models;
using Assignment_Submission_Management_System.Models.Enums;

namespace Assignment_Submission_Management_System.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
        {
            // Include StudentClasses and their Class navigation
            var user = await _context.Users
                .Include(u => u.StudentClasses)
                    .ThenInclude(sc => sc.Class)
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid email or password.");

            var token = GenerateJwtToken(user);

            return new LoginResponseDto
            {
                Token = token,
                Email = user.Email,
                Name = user.Name,
                Role = user.Role.ToString(),
                // Populate the lists from the student's enrollments
                ClassIds = user.StudentClasses.Select(sc => sc.ClassId).ToList(),
                ClassNames = user.StudentClasses.Select(sc => sc.Class.Name).ToList(),
                ExpiresAt = DateTime.UtcNow.AddMinutes(60)
            };
        }

        public async Task<LoginResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            // Check if email already exists
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
                throw new InvalidOperationException("Email is already registered.");

            // No ClassId handling here – students can be assigned later.
            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = request.Role,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            // Reload with navigation to get the StudentClasses (empty at this point)
            var createdUser = await _context.Users
                .Include(u => u.StudentClasses)
                    .ThenInclude(sc => sc.Class)
                .FirstAsync(u => u.Id == user.Id);

            var token = GenerateJwtToken(createdUser);

            return new LoginResponseDto
            {
                Token = token,
                Email = createdUser.Email,
                Name = createdUser.Name,
                Role = createdUser.Role.ToString(),
                ClassIds = createdUser.StudentClasses.Select(sc => sc.ClassId).ToList(), // empty list
                ClassNames = createdUser.StudentClasses.Select(sc => sc.Class.Name).ToList(), // empty list
                ExpiresAt = DateTime.UtcNow.AddMinutes(60)
            };
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            try
            {
                var jwtSettings = _configuration.GetSection("JWT");
                var secret = jwtSettings["Secret"] ?? throw new InvalidOperationException("JWT Secret not configured.");
                var key = Encoding.ASCII.GetBytes(secret);

                var tokenHandler = new JwtSecurityTokenHandler();
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                var principal = tokenHandler.ValidateToken(token, validationParameters, out _);
                return principal.Identity?.IsAuthenticated ?? false;
            }
            catch
            {
                return false;
            }
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JWT");
            var secret = jwtSettings["Secret"] ?? throw new InvalidOperationException("JWT Secret not configured.");
            var key = Encoding.ASCII.GetBytes(secret);
            var expiryMinutes = double.Parse(jwtSettings["ExpiryInMinutes"] ?? "60");

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(expiryMinutes),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}