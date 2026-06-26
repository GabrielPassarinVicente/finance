using FinanceFlow.Application.DTOs;

namespace FinanceFlow.Application.Interfaces;

public interface IContaService
{
    Task<IEnumerable<ContaResponse>> ListarAsync(int usuarioId);
    Task<ContaResponse> CriarAsync(int usuarioId, ContaRequest request);
    Task<ContaResponse> AtualizarAsync(int usuarioId, int id, ContaRequest request);
    Task ExcluirAsync(int usuarioId, int id);
}
