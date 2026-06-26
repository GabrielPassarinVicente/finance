using FinanceFlow.Application.DTOs;

namespace FinanceFlow.Application.Interfaces;

public interface ITransacaoService
{
    Task<PagedResult<TransacaoResponse>> ListarAsync(int usuarioId, TransacaoFiltro filtro);
    Task<TransacaoResponse> CriarAsync(int usuarioId, TransacaoRequest request);
    Task<TransacaoResponse> AtualizarAsync(int usuarioId, int id, TransacaoRequest request);
    Task ExcluirAsync(int usuarioId, int id);
}
