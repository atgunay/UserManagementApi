using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagementApi.DTOs;
using UserManagementApi.Services;

namespace UserManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] CreateUserRequest request)
    {
        var result = await _userService.CreateUserAsync(request);

        if (!result)
        {
            return BadRequest("Kullanıcı zaten mevcut.");
        }

        return Ok("Kullanıcı başarıyla oluşturuldu.");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] TokenRequest request)
    {
        var token = await _userService.AuthenticateAsync(request);

        if (token == null)
        {
            return Unauthorized("Kullanıcı adı veya şifre hatalı.");
        }

        return Ok(token);
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var result = await _userService.ResetPasswordAsync(request);

        if (!result)
        {
            return NotFound("Kullanıcı bulunamadı.");
        }

        return Ok("Şifre başarıyla yenilendi.");
    }

    [Authorize]
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _userService.GetAllUsersAsync();

        return Ok(users);
    }
}