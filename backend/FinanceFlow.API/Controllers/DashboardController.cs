using FinanceFlow.Application.DTOs;
using FinanceFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FinanceFlow.API.Controllers;

[Route("api/dashboard")]
public class DashboardController : BaseController
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Obter()
    {
        var result = await _service.ObterAsync(UsuarioId);
        return Ok(ApiResponse<DashboardResponse>.Ok(result));
    }
}
