using FinanceFlow.Application.DTOs;

namespace FinanceFlow.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> CadastrarAsync(CadastroRequest request);
}
