using Microsoft.AspNetCore.Mvc;
using TaskManagement.Api.DTOs.Auth;
using TaskManagement.Api.Helpers;
using TaskManagement.Api.Services;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("Signup")]
    public async Task<ActionResult<UserDto>> Signup(SignupRequestDto dto)
    {
        var result = await _auth.SignupAsync(dto);
        return result.Kind == ResultKind.Ok ? Ok(result.Data) : BadRequest(new { error = result.Error });
    }

    [HttpPost("Login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginRequestDto dto)
    {
        var result = await _auth.LoginAsync(dto);
        return result.Kind == ResultKind.Ok ? Ok(result.Data) : BadRequest(new { error = result.Error });
    }
}
