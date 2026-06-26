using FinanceFlow.Application.DTOs;
using FinanceFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FinanceFlow.API.Controllers;

[Route("api/notas-fiscais")]
public class NotasFiscaisController : BaseController
{
    private readonly INotaFiscalService _service;

    public NotasFiscaisController(INotaFiscalService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        [FromQuery] string? fornecedor)
    {
        var result = await _service.ListarAsync(UsuarioId, dataInicio, dataFim, fornecedor);
        return Ok(ApiResponse<IEnumerable<NotaFiscalResponse>>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] NotaFiscalRequest request)
    {
        var result = await _service.CriarAsync(UsuarioId, request);
        return Created("", ApiResponse<NotaFiscalResponse>.Ok(result, "Nota fiscal registrada."));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(int id)
    {
        try
        {
            await _service.ExcluirAsync(UsuarioId, id);
            return Ok(ApiResponse<object>.Ok(null!, "Nota fiscal excluída."));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }
}
