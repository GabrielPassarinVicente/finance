using FinanceFlow.Application.DTOs;
using FinanceFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FinanceFlow.API.Controllers;

[Route("api/contas")]
public class ContasController : BaseController
{
    private readonly IContaService _service;

    public ContasController(IContaService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var result = await _service.ListarAsync(UsuarioId);
        return Ok(ApiResponse<IEnumerable<ContaResponse>>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] ContaRequest request)
    {
        var result = await _service.CriarAsync(UsuarioId, request);
        return Created("", ApiResponse<ContaResponse>.Ok(result, "Conta criada com sucesso."));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] ContaRequest request)
    {
        try
        {
            var result = await _service.AtualizarAsync(UsuarioId, id, request);
            return Ok(ApiResponse<ContaResponse>.Ok(result));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<ContaResponse>.Fail(ex.Message));
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(int id)
    {
        try
        {
            await _service.ExcluirAsync(UsuarioId, id);
            return Ok(ApiResponse<object>.Ok(null!, "Conta excluída."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object>.Fail(ex.Message));
        }
    }
}
