using FinanceFlow.Application.DTOs;
using FinanceFlow.Application.Interfaces;
using FinanceFlow.Domain.Entities;
using FinanceFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FinanceFlow.Infrastructure.Services;

public class TransacaoService : ITransacaoService
{
    private readonly AppDbContext _db;

    public TransacaoService(AppDbContext db) => _db = db;

    public async Task<PagedResult<TransacaoResponse>> ListarAsync(int usuarioId, TransacaoFiltro filtro)
    {
        var query = _db.Transacoes
            .Include(t => t.Conta)
            .Include(t => t.Categoria)
            .Where(t => t.UsuarioId == usuarioId);

        if (filtro.DataInicio.HasValue) query = query.Where(t => t.Data >= filtro.DataInicio.Value);
        if (filtro.DataFim.HasValue) query = query.Where(t => t.Data <= filtro.DataFim.Value);
        if (filtro.ContaId.HasValue) query = query.Where(t => t.ContaId == filtro.ContaId.Value);
        if (filtro.CategoriaId.HasValue) query = query.Where(t => t.CategoriaId == filtro.CategoriaId.Value);
        if (filtro.Tipo.HasValue) query = query.Where(t => t.Tipo == filtro.Tipo.Value);
        if (filtro.FormaPagamento.HasValue) query = query.Where(t => t.FormaPagamento == filtro.FormaPagamento.Value);
        if (filtro.Status.HasValue) query = query.Where(t => t.Status == filtro.Status.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(t => t.Data)
            .Skip((filtro.Page - 1) * filtro.PageSize)
            .Take(filtro.PageSize)
            .Select(t => MapearResponse(t))
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(total / (double)filtro.PageSize);
        return new PagedResult<TransacaoResponse>(items, total, filtro.Page, filtro.PageSize, totalPages);
    }

    public async Task<TransacaoResponse> CriarAsync(int usuarioId, TransacaoRequest request)
    {
        await ValidarPosseAsync(usuarioId, request);

        var transacao = new Transacao
        {
            UsuarioId = usuarioId,
            ContaId = request.ContaId,
            CategoriaId = request.CategoriaId,
            CartaoId = request.CartaoId,
            Descricao = request.Descricao,
            Valor = request.Valor,
            Data = request.Data,
            Tipo = request.Tipo,
            FormaPagamento = request.FormaPagamento,
            Status = request.Status,
            Observacoes = request.Observacoes,
            ComprovanteUrl = request.ComprovanteUrl
        };
        _db.Transacoes.Add(transacao);
        await _db.SaveChangesAsync();

        return await _db.Transacoes
            .Include(t => t.Conta)
            .Include(t => t.Categoria)
            .Where(t => t.Id == transacao.Id)
            .Select(t => MapearResponse(t))
            .FirstAsync();
    }

    public async Task<TransacaoResponse> AtualizarAsync(int usuarioId, int id, TransacaoRequest request)
    {
        var transacao = await _db.Transacoes.FirstOrDefaultAsync(t => t.Id == id && t.UsuarioId == usuarioId)
            ?? throw new KeyNotFoundException("Transação não encontrada.");

        await ValidarPosseAsync(usuarioId, request);

        transacao.ContaId = request.ContaId;
        transacao.CategoriaId = request.CategoriaId;
        transacao.CartaoId = request.CartaoId;
        transacao.Descricao = request.Descricao;
        transacao.Valor = request.Valor;
        transacao.Data = request.Data;
        transacao.Tipo = request.Tipo;
        transacao.FormaPagamento = request.FormaPagamento;
        transacao.Status = request.Status;
        transacao.Observacoes = request.Observacoes;
        transacao.ComprovanteUrl = request.ComprovanteUrl;
        await _db.SaveChangesAsync();

        return await _db.Transacoes
            .Include(t => t.Conta)
            .Include(t => t.Categoria)
            .Where(t => t.Id == transacao.Id)
            .Select(t => MapearResponse(t))
            .FirstAsync();
    }

    public async Task ExcluirAsync(int usuarioId, int id)
    {
        var transacao = await _db.Transacoes.FirstOrDefaultAsync(t => t.Id == id && t.UsuarioId == usuarioId)
            ?? throw new KeyNotFoundException("Transação não encontrada.");
        _db.Transacoes.Remove(transacao);
        await _db.SaveChangesAsync();
    }

    private async Task ValidarPosseAsync(int usuarioId, TransacaoRequest request)
    {
        var contaValida = await _db.Contas.AnyAsync(c => c.Id == request.ContaId && c.UsuarioId == usuarioId);
        if (!contaValida)
            throw new KeyNotFoundException("Conta não encontrada.");

        var categoriaValida = await _db.Categorias.AnyAsync(c => c.Id == request.CategoriaId && c.UsuarioId == usuarioId);
        if (!categoriaValida)
            throw new KeyNotFoundException("Categoria não encontrada.");

        if (request.CartaoId.HasValue)
        {
            var cartaoValido = await _db.Cartoes.AnyAsync(c => c.Id == request.CartaoId.Value && c.UsuarioId == usuarioId);
            if (!cartaoValido)
                throw new KeyNotFoundException("Cartão não encontrado.");
        }
    }

    private static TransacaoResponse MapearResponse(Transacao t) =>
        new(t.Id, t.ContaId, t.Conta.Nome, t.CategoriaId, t.Categoria.Nome, t.Categoria.Cor,
            t.CartaoId, t.Descricao, t.Valor, t.Data, t.Tipo, t.FormaPagamento, t.Status,
            t.Observacoes, t.ComprovanteUrl, t.CriadoEm);
}
