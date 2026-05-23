using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace BimasaktiRepository.Backend.Engines
{
    public interface IJwtProvider
    {
        string GenerateToken(User user);
    }

    public class JwtProvider : IJwtProvider
    {
        private readonly IConfiguration _configuration;

        public JwtProvider(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(User user)
        {
            var secretKey = _configuration["Jwt:Secret"] ?? "BIMASAKTI_REPOSITORY_SUPER_SECURE_TOKEN_KEY_1234567890!";
            var issuer = _configuration["Jwt:Issuer"] ?? "BimasaktiRepository";
            var audience = _configuration["Jwt:Audience"] ?? "BimasaktiAppClient";
            var expiryMinutes = double.Parse(_configuration["Jwt:ExpiryMinutes"] ?? "180");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.user_id),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.user_id),
                new Claim(ClaimTypes.Name, user.user_nm),
                new Claim(ClaimTypes.Role, user.role.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
