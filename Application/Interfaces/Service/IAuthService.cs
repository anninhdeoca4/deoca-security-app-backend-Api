using Application.DTO;
using System;

namespace Application.Interfaces.Service;

public interface IAuthService
{
    /// <summary>
    /// Generate a JWT token for the employee.
    /// </summary>
    /// <param name="code">Employee code Ex:DC012</param>
    /// <returns></returns>
    Task<LoginRespone> GenerateToken(string code);
}
