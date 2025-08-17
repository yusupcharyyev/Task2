using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Task2.Dtos.Auth;
using Task2.Entities.Users;

namespace Task2.Services.Auth
{
    public class AuthService(IUserRepository users, IConfiguration configuration) : IAuthService
    {
        private readonly IUserRepository _users = users;
        private readonly IConfiguration _configuration = configuration;

        public async Task<AuthResultDto> RegisterAsync(RegisterDto input)
        {
            var existing = await _users.GetByUserNameAsync(input.UserName);
            if (existing != null)
                return new AuthResultDto { Success = false, Error = "Kullanýcý adý daha önce alýnmýþ" };

            var user = new User
            {
                UserName = input.UserName,
                EmailAddress = input.EmailAddress,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(input.Password)
            };

            await _users.AddAsync(user);
            await _users.SaveChangesAsync();

            return await GenerateTokenAsync(user);
        }

        public async Task<AuthResultDto> LoginAsync(LoginDto input)
        {
            var user = await _users.GetByUserNameAsync(input.UserName);
            if (user == null || !BCrypt.Net.BCrypt.Verify(input.Password, user.PasswordHash))
                return new AuthResultDto { Success = false, Error = "Geçersiz kullanýcý adý veya þifre" };

            return await GenerateTokenAsync(user);
        }

        private Task<AuthResultDto> GenerateTokenAsync(User user)
        {
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];
            var key = _configuration["Jwt:Key"]!;

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.UserName),
                new(JwtRegisteredClaimNames.Email, user.EmailAddress),
                new("uid", user.Id.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: credentials);

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return Task.FromResult(new AuthResultDto { Success = true, Token = tokenString });
        }
    }
}
