using ResumeScreening.Domain.Entities;

namespace ResumeScreening.Application.Services.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}
