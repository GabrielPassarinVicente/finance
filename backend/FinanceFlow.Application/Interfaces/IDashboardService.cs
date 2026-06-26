using FinanceFlow.Application.DTOs;

namespace FinanceFlow.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardResponse> ObterAsync(int usuarioId);
}
