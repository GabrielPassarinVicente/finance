using FinanceFlow.Application.DTOs;
using FinanceFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FinanceFlow.API.Controllers;

[Route("api/categorias")]
public class CategoriasController : BaseController
{
    private readonly ICategoriaService _service;

    public CategoriasController(ICategoriaService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var result = await _service.ListarAsync(UsuarioId);
        return Ok(ApiResponse<IEnumerable<CategoriaResponse>>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CategoriaRequest request)
    {
        var result = await _service.CriarAsync(UsuarioId, request);
        return Created("", ApiResponse<CategoriaResponse>.Ok(result, "Categoria criada."));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] CategoriaRequest request)
    {
        try
        {
            var result = await _service.AtualizarAsync(UsuarioId, id, request);
            return Ok(ApiResponse<CategoriaResponse>.Ok(result));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<CategoriaResponse>.Fail(ex.Message)); }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(int id)
    {
        try
        {
            await _service.ExcluirAsync(UsuarioId, id);
            return Ok(ApiResponse<object>.Ok(null!, "Categoria excluída."));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
        catch (InvalidOperationException ex) { return BadRequest(ApiResponse<object>.Fail(ex.Message)); }
    }
}
