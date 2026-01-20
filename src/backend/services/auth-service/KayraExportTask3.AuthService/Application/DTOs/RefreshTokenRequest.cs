using System.ComponentModel.DataAnnotations;

namespace KayraExportTask3.AuthService.Application.DTOs;

public class RefreshTokenRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
