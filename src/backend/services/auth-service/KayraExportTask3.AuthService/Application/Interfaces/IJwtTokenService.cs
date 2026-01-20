using KayraExportTask3.AuthService.Domain.Entities;

namespace KayraExportTask3.AuthService.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateAccessToken(ApplicationUser user, IList<string> roles);
    string GenerateRefreshToken();
    DateTime GetRefreshTokenExpiration();
}
