using Task2.Dtos.Auth;

namespace Task2.Services.Auth
{
    public interface IAuthService
    {
        Task<AuthResultDto> RegisterAsync(RegisterDto input);

        Task<AuthResultDto> LoginAsync(LoginDto input);
    }
}
