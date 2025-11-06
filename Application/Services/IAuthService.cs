using System;

namespace Application.Services;

public interface IAuthService
{
    /// <summary>
    /// Generate a JWT token for the employee.
    /// </summary>
    /// <param name="code">Employee code Ex:DC012</param>
    /// <returns></returns>
    Task<string> GenerateToken(string code);
}
