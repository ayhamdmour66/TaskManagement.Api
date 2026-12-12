using TaskManagement.Api.DTOs.Auth;
using TaskManagement.Api.Helpers;

namespace TaskManagement.Api.Services;

public interface IAuthService
{
    Task<ServiceResult<UserDto>> SignupAsync(SignupRequestDto dto);
    Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginRequestDto dto);
}
