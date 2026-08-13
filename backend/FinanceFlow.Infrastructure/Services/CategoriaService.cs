using FinanceFlow.Application.DTOs;
using FinanceFlow.Application.Interfaces;
using FinanceFlow.Domain.Entities;
using FinanceFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FinanceFlow.Infrastructure.Services;

public class CategoriaService : ICategoriaService
{
    private readonly AppDbContext _db;

    public CategoriaService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<CategoriaResponse>> ListarAsync(int usuarioId) =>
        await _db.Categorias
            .Where(c => c.UsuarioId == usuarioId)
            .Select(c => new CategoriaResponse(c.Id, c.Nome, c.Tipo, c.Cor, c.Icone, c.Padrao))
            .ToListAsync();

    public async Task<CategoriaResponse> CriarAsync(int usuarioId, CategoriaRequest request)
    {
        var cat = new Categoria
        {
            UsuarioId = usuarioId,
            Nome = request.Nome,
            Tipo = request.Tipo,
            Cor = request.Cor,
            Icone = request.Icone
        };
        _db.Categorias.Add(cat);
        await _db.SaveChangesAsync();
        return new CategoriaResponse(cat.Id, cat.Nome, cat.Tipo, cat.Cor, cat.Icone, cat.Padrao);
    }

    public async Task<CategoriaResponse> AtualizarAsync(int usuarioId, int id, CategoriaRequest request)
    {
        var cat = await _db.Categorias.FirstOrDefaultAsync(c => c.Id == id && c.UsuarioId == usuarioId)
            ?? throw new KeyNotFoundException("Categoria não encontrada.");
        if (cat.Padrao && cat.Nome != request.Nome)
            throw new InvalidOperationException("Categorias padrão não podem ser renomeadas.");
        cat.Nome = request.Nome;
        cat.Tipo = request.Tipo;
        cat.Cor = request.Cor;
        cat.Icone = request.Icone;
        await _db.SaveChangesAsync();
        return new CategoriaResponse(cat.Id, cat.Nome, cat.Tipo, cat.Cor, cat.Icone, cat.Padrao);
    }

    public async Task ExcluirAsync(int usuarioId, int id)
    {
        var cat = await _db.Categorias.FirstOrDefaultAsync(c => c.Id == id && c.UsuarioId == usuarioId)
            ?? throw new KeyNotFoundException("Categoria não encontrada.");
        if (cat.Padrao)
            throw new InvalidOperationException("Categorias padrão não podem ser excluídas.");
        _db.Categorias.Remove(cat);
        await _db.SaveChangesAsync();
    }
}

