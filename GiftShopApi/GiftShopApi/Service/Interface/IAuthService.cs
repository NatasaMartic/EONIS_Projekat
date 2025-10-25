using GiftShopApi.DTOs;
using System.Threading.Tasks;

namespace GiftShopApi.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto, string role);
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        string GenerateJwtToken(Entities.User user); // Dodaj Entities.User da se ne meša sa DTOs.User
    }
}