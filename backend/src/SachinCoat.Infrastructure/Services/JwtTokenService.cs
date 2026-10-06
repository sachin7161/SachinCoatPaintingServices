using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using SachinCoat.Application.Interfaces;

namespace SachinCoat.Infrastructure.Services;

public class JwtTokenService : IJwtTokenService
{
    public async Task<string> GenerateTokenAsync(
        string userId,
        string email,
        string fullName,
        IList<string> roles)
    {
        var jwtSecret =
            Environment.GetEnvironmentVariable("JWT_SECRET");

        var jwtIssuer =
            Environment.GetEnvironmentVariable("JWT_ISSUER");

        var jwtAudience =
            Environment.GetEnvironmentVariable("JWT_AUDIENCE");

        var jwtExpiry =
            Environment.GetEnvironmentVariable("JWT_EXPIRY_MINUTES");

        if (string.IsNullOrWhiteSpace(jwtSecret))
            throw new InvalidOperationException(
                "JWT_SECRET is not configured.");

        if (!int.TryParse(jwtExpiry, out var expiryMinutes))
            expiryMinutes = 60;

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId),
            new(JwtRegisteredClaimNames.Email, email),
            new(ClaimTypes.Name, fullName),
            new(ClaimTypes.Email, email)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(
                ClaimTypes.Role,
                role));
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSecret));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                expiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}