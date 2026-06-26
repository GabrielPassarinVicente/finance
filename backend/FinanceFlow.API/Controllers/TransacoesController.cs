using FinanceFlow.Application.DTOs;
using FinanceFlow.Application.Interfaces;
using FinanceFlow.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace FinanceFlow.API.Controllers;

[Route("api/transacoes")]
public class TransacoesController : BaseController
{
    private readonly ITransacaoService _service;

    public TransacoesController(ITransacaoService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        [FromQuery] int? contaId,
        [FromQuery] int? categoriaId,
        [FromQuery] TipoTransacao? tipo,
        [FromQuery] FormaPagamento? formaPagamento,
        [FromQuery] StatusTransacao? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var filtro = new TransacaoFiltro(dataInicio, dataFim, contaId, categoriaId, tipo, formaPagamento, status, page, pageSize);
        var result = await _service.ListarAsync(UsuarioId, filtro);
        return Ok(ApiResponse<PagedResult<TransacaoResponse>>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] TransacaoRequest request)
    {
        var result = await _service.CriarAsync(UsuarioId, request);
        return Created("", ApiResponse<TransacaoResponse>.Ok(result, "Transação criada."));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] TransacaoRequest request)
    {
        try
        {
            var result = await _service.AtualizarAsync(UsuarioId, id, request);
            return Ok(ApiResponse<TransacaoResponse>.Ok(result));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<TransacaoResponse>.Fail(ex.Message)); }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(int id)
    {
        try
        {
            await _service.ExcluirAsync(UsuarioId, id);
            return Ok(ApiResponse<object>.Ok(null!, "Transação excluída."));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }
}
