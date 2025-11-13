using Infrastructure.Entities;
using Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Application.Interfaces.Service;
using Application.DTO;

namespace Application.Services;

public class AuthService(IConfiguration configuration, IEmployeeRepository employeeRepository, IPositionRepository positionRepository) : IAuthService
{
    public async Task<LoginRespone> GenerateToken(string code)
    {
        // Implementation to generate JWT token for the employee
        var employee = await employeeRepository.GetByPropertyAsync(e => e.Code == code) ?? throw new Exception("Employee not found");
        var position = await positionRepository.GetByPropertyAsync(p => p.Id == employee.PositionId);
        var token = GenerateJwtToken(employee, position?.Name);
        return new LoginRespone { Code = code, Token = token, Username = employee.Name };
    }

    private string GenerateJwtToken(Employee employee, string? positionName = null)
    {
        var jwtSettings = configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? throw new Exception("JWT Secret Key is not configured");
        var issuer = jwtSettings["Issuer"] ?? throw new Exception("JWT Issuer is not configured");
        var audience = jwtSettings["Audience"] ?? throw new Exception("JWT Audience is not configured");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, employee.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, employee.Code),
            new Claim("full_name", employee.Name ?? ""),
            new Claim("role", positionName ?? ""),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(jwtSettings["ExpiryInMinutes"] != null ? Convert.ToDouble(jwtSettings["ExpiryInMinutes"]) : 60),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
