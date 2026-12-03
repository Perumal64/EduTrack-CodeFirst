
using EduTrack.CodeFirst.API.Configuration;
using EduTrack.CodeFirst.API.Interfaces.Services;
using EduTrack.CodeFirst.API.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace EduTrack.CodeFirst.API.Services
{
    public class JwtService : IJwtService
    {
        private readonly JwtSettings _settings;

        public JwtService(IOptions<JwtSettings> settings)
        {
            _settings = settings.Value;
        }

        public string GenerateToken(User user)
        {
            // 1. Create user claims

            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.UserId.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    user.Name),

                new Claim(
                    ClaimTypes.Email,
                    user.Email),

                new Claim(
                    ClaimTypes.Role,
                    user.Designation),

                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString())
            };

            // 2. Create signing key

            var key = new SymmetricSecurityKey(
                Convert.FromBase64String(_settings.Key));

            // 3. Signing credentials

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            // 4. Generate JWT

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    _settings.ExpiryMinutes),
                signingCredentials: credentials);

            // 5. Return token as string

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}
