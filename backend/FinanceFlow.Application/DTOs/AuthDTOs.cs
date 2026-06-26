namespace FinanceFlow.Application.DTOs;

public record LoginRequest(string Email, string Senha);
public record CadastroRequest(string Nome, string Email, string Senha);
public record AuthResponse(string Token, string Nome, string Email, int UsuarioId);
