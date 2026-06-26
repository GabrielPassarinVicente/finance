using FinanceFlow.Application.DTOs;

namespace FinanceFlow.Application.Interfaces;

public interface ICartaoService
{
    Task<IEnumerable<CartaoResponse>> ListarAsync(int usuarioId);
    Task<CartaoResponse> CriarAsync(int usuarioId, CartaoRequest request);
    Task<CartaoResponse> AtualizarAsync(int usuarioId, int id, CartaoRequest request);
    Task ExcluirAsync(int usuarioId, int id);
    Task<FaturaResponse> ObterFaturaAtualAsync(int usuarioId, int cartaoId);
    Task<IEnumerable<FaturaResponse>> ListarFaturasAsync(int usuarioId, int cartaoId);
    Task AdicionarLancamentoAsync(int usuarioId, LancamentoRequest request);
    Task PagarFaturaAsync(int usuarioId, PagarFaturaRequest request);
}
