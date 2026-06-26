using FinanceFlow.Application.DTOs;

namespace FinanceFlow.Application.Interfaces;

public interface INotaFiscalService
{
    Task<IEnumerable<NotaFiscalResponse>> ListarAsync(int usuarioId, DateTime? dataInicio, DateTime? dataFim, string? fornecedor);
    Task<NotaFiscalResponse> CriarAsync(int usuarioId, NotaFiscalRequest request);
    Task ExcluirAsync(int usuarioId, int id);
}
