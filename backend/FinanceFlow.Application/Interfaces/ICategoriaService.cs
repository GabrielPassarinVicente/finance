using FinanceFlow.Application.DTOs;

namespace FinanceFlow.Application.Interfaces;

public interface ICategoriaService
{
    Task<IEnumerable<CategoriaResponse>> ListarAsync(int usuarioId);
    Task<CategoriaResponse> CriarAsync(int usuarioId, CategoriaRequest request);
    Task<CategoriaResponse> AtualizarAsync(int usuarioId, int id, CategoriaRequest request);
    Task ExcluirAsync(int usuarioId, int id);
}
