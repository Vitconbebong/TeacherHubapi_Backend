#region Usings
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models; // <-- Namespace của Model User
#endregion

namespace TeacherHub.Api.Services
{
    /// <summary>
    /// Implements the IAuthService interface for handling authentication logic.
    /// </summary>
    public class AuthService : IAuthService
    {
        #region Fields

        private readonly IMongoCollection<User> _usersCollection;
        private readonly IConfiguration _configuration;

        #endregion

        #region Constructor

        public AuthService(IMongoDatabase database, IConfiguration configuration)
        {
            // Get the "Users" collection from MongoDB
            _usersCollection = database.GetCollection<User>("Users");
            _configuration = configuration;
        }

        #endregion

        #region Public Methods

        public async Task<(bool IsSuccess, string Data)> RegisterAsync(RegisterDto registerDto)
        {
            // 1. Check if user already exists
            var existingUser = await _usersCollection.Find(u => u.Username == registerDto.Username).FirstOrDefaultAsync();
            if (existingUser != null)
            {
                return (false, "Username already exists.");
            }

            // 2. Hash the password
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            // 3. Create new user
            var newUser = new User
            {
                Username = registerDto.Username,
                PasswordHash = passwordHash,
                FullName = registerDto.FullName,
                Email = registerDto.Email,
                Role = registerDto.Role, // Simple string role
                CreatedAt = DateTime.UtcNow
            };

            // 4. Insert user into database
            await _usersCollection.InsertOneAsync(newUser);

            return (true, newUser.Id!); // Return the new User ID
        }

        public async Task<(bool IsSuccess, string Data)> LoginAsync(LoginDto loginDto)
        {
            // 1. Find the user by username
            var user = await _usersCollection.Find(u => u.Username == loginDto.Username).FirstOrDefaultAsync();

            if (user == null)
            {
                return (false, "Invalid username or password.");
            }

            // 2. Verify the password
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash);

            if (!isPasswordValid)
            {
                return (false, "Invalid username or password.");
            }

            // 3. Generate JWT Token
            string token = GenerateJwtToken(user);
            return (true, token);
        }

        #endregion

        #region Private Helpers

        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            // Get Key and settings from appsettings.json
            var jwtKey = _configuration["Jwt:Key"];
            var jwtIssuer = _configuration["Jwt:Issuer"];
            var jwtAudience = _configuration["Jwt:Audience"];

            if (string.IsNullOrEmpty(jwtKey))
                throw new InvalidOperationException("JWT Key is not configured.");

            var key = Encoding.ASCII.GetBytes(jwtKey);

            // Define the claims (information) to store in the token
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Name, user.Username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("FullName", user.FullName),
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(8), // Token expiration (e.g., 8 hours)
                Issuer = jwtIssuer,
                Audience = jwtAudience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        #endregion
    }
}