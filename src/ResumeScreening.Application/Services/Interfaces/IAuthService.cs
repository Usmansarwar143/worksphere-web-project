using ResumeScreening.Application.DTOs;

namespace ResumeScreening.Application.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<UserInfoDto> GetUserInfoAsync(Guid userId);
}
