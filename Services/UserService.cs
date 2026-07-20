using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using UserManagementApi.DTOs;
using UserManagementApi.Models;
using UserManagementApi.Repositories;

namespace UserManagementApi.Services;

public interface IUserService
{
    Task<bool> CreateUserAsync(CreateUserRequest request);
    Task<TokenResponse?> AuthenticateAsync(TokenRequest request);
    Task<bool> ResetPasswordAsync(ResetPasswordRequest request);
    Task<List<UserResponse>> GetAllUsersAsync();
}

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;

    public UserService(IUserRepository userRepository, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _configuration = configuration;
    }

    public async Task<bool> CreateUserAsync(CreateUserRequest request)
    {
        var existingUser = await _userRepository.GetByUsernameAsync(request.Username);

        if (existingUser != null)
            return false;

        var user = new User
        {
            Username = request.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        await _userRepository.AddUserAsync(user);

        return true;
    }

    public async Task<TokenResponse?> AuthenticateAsync(TokenRequest request)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username);

        if (user == null)
            return null;

        var passwordCorrect =
            BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

        if (!passwordCorrect)
            return null;

        var key = Encoding.UTF8.GetBytes(
            _configuration["JwtSettings:Secret"]!);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["JwtSettings:Issuer"],
            audience: _configuration["JwtSettings:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                Convert.ToDouble(_configuration["JwtSettings:ExpirationMinutes"])),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256)
        );

        return new TokenResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token)
        };
    }

    public async Task<bool> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username);

        if (user == null)
            return false;

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

        await _userRepository.UpdateUserAsync(user);

        return true;
    }

    public async Task<List<UserResponse>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllUsersAsync();

        return users.Select(u => new UserResponse
        {
            Id = u.Id,
            Username = u.Username
        }).ToList();
    }
}