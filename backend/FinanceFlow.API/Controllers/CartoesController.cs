using FinanceFlow.Application.DTOs;
using FinanceFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FinanceFlow.API.Controllers;

[Route("api/cartoes")]
public class CartoesController : BaseController
{
    private readonly ICartaoService _service;

    public CartoesController(ICartaoService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var result = await _service.ListarAsync(UsuarioId);
        return Ok(ApiResponse<IEnumerable<CartaoResponse>>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CartaoRequest request)
    {
        try
        {
            var result = await _service.CriarAsync(UsuarioId, request);
            return Created("", ApiResponse<CartaoResponse>.Ok(result, "Cartão criado."));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<CartaoResponse>.Fail(ex.Message)); }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] CartaoRequest request)
    {
        try
        {
            var result = await _service.AtualizarAsync(UsuarioId, id, request);
            return Ok(ApiResponse<CartaoResponse>.Ok(result));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<CartaoResponse>.Fail(ex.Message)); }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(int id)
    {
        try
        {
            await _service.ExcluirAsync(UsuarioId, id);
            return Ok(ApiResponse<object>.Ok(null!, "Cartão excluído."));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }

    [HttpGet("{id}/fatura-atual")]
    public async Task<IActionResult> ObterFaturaAtual(int id)
    {
        try
        {
            var result = await _service.ObterFaturaAtualAsync(UsuarioId, id);
            return Ok(ApiResponse<FaturaResponse>.Ok(result));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<FaturaResponse>.Fail(ex.Message)); }
    }

    [HttpGet("{id}/faturas")]
    public async Task<IActionResult> ListarFaturas(int id)
    {
        try
        {
            var result = await _service.ListarFaturasAsync(UsuarioId, id);
            return Ok(ApiResponse<IEnumerable<FaturaResponse>>.Ok(result));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<IEnumerable<FaturaResponse>>.Fail(ex.Message)); }
    }

    [HttpPost("lancamento")]
    public async Task<IActionResult> AdicionarLancamento([FromBody] LancamentoRequest request)
    {
        try
        {
            await _service.AdicionarLancamentoAsync(UsuarioId, request);
            return Ok(ApiResponse<object>.Ok(null!, "Lançamento adicionado."));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }

    [HttpPost("pagar-fatura")]
    public async Task<IActionResult> PagarFatura([FromBody] PagarFaturaRequest request)
    {
        try
        {
            await _service.PagarFaturaAsync(UsuarioId, request);
            return Ok(ApiResponse<object>.Ok(null!, "Fatura paga com sucesso."));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }
}
