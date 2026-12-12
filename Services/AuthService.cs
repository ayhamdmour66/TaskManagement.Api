using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TaskManagement.Api.Data;
using TaskManagement.Api.DTOs.Auth;
using TaskManagement.Api.Helpers;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<ServiceResult<UserDto>> SignupAsync(SignupRequestDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var username = dto.Username.Trim();

        if (await _db.Users.AnyAsync(u => u.Email == email))
            return ServiceResult<UserDto>.BadRequest("Email is already registered.");
        if (await _db.Users.AnyAsync(u => u.Username == username))
            return ServiceResult<UserDto>.BadRequest("Username is already taken.");

        var user = new User
        {
            Username = username,
            Email = email,
            HashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return ServiceResult<UserDto>.Ok(new UserDto { Id = user.Id, Username = user.Username, Email = user.Email });
    }

    public async Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginRequestDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.HashedPassword))
            return ServiceResult<AuthResponseDto>.BadRequest("Invalid email or password.");

        return ServiceResult<AuthResponseDto>.Ok(CreateToken(user));
    }

    private AuthResponseDto CreateToken(User user)
    {
        var jwt = _config.GetSection("Jwt");
        var expires = DateTime.UtcNow.AddMinutes(double.Parse(jwt["ExpiresInMinutes"] ?? "60"));
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));

        var claims = new[]
        {
            new Claim("UserId", user.Id.ToString()),
            new Claim("Username", user.Username),
            new Claim("Email", user.Email)
        };

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new AuthResponseDto { Token = new JwtSecurityTokenHandler().WriteToken(token), ExpiresAt = expires };
    }
}
