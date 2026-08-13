using FinanceFlow.Application.DTOs;
using FinanceFlow.Application.Interfaces;
using FinanceFlow.Domain.Entities;
using FinanceFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FinanceFlow.Infrastructure.Services;

public class NotaFiscalService : INotaFiscalService
{
    private readonly AppDbContext _db;

    public NotaFiscalService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<NotaFiscalResponse>> ListarAsync(int usuarioId, DateTime? dataInicio, DateTime? dataFim, string? fornecedor)
    {
        var query = _db.NotasFiscais.Include(n => n.Transacao).Where(n => n.UsuarioId == usuarioId);
        if (dataInicio.HasValue) query = query.Where(n => n.DataEmissao >= dataInicio.Value);
        if (dataFim.HasValue) query = query.Where(n => n.DataEmissao <= dataFim.Value);
        if (!string.IsNullOrWhiteSpace(fornecedor)) query = query.Where(n => n.Fornecedor.Contains(fornecedor));

        return await query
            .OrderByDescending(n => n.DataEmissao)
            .Select(n => new NotaFiscalResponse(n.Id, n.TransacaoId, n.Transacao != null ? n.Transacao.Descricao : null,
                n.NumeroNF, n.Fornecedor, n.CNPJ, n.DataEmissao, n.ValorTotal, n.Descricao, n.ArquivoUrl, n.CriadoEm))
            .ToListAsync();
    }

    public async Task<NotaFiscalResponse> CriarAsync(int usuarioId, NotaFiscalRequest request)
    {
        if (request.TransacaoId.HasValue)
        {
            var transacaoValida = await _db.Transacoes.AnyAsync(t => t.Id == request.TransacaoId.Value && t.UsuarioId == usuarioId);
            if (!transacaoValida)
                throw new KeyNotFoundException("Transação não encontrada.");
        }

        var nf = new NotaFiscal
        {
            UsuarioId = usuarioId,
            TransacaoId = request.TransacaoId,
            NumeroNF = request.NumeroNF,
            Fornecedor = request.Fornecedor,
            CNPJ = request.CNPJ,
            DataEmissao = request.DataEmissao,
            ValorTotal = request.ValorTotal,
            Descricao = request.Descricao,
            ArquivoUrl = request.ArquivoUrl
        };
        _db.NotasFiscais.Add(nf);
        await _db.SaveChangesAsync();
        return new NotaFiscalResponse(nf.Id, nf.TransacaoId, null, nf.NumeroNF, nf.Fornecedor, nf.CNPJ,
            nf.DataEmissao, nf.ValorTotal, nf.Descricao, nf.ArquivoUrl, nf.CriadoEm);
    }

    public async Task ExcluirAsync(int usuarioId, int id)
    {
        var nf = await _db.NotasFiscais.FirstOrDefaultAsync(n => n.Id == id && n.UsuarioId == usuarioId)
            ?? throw new KeyNotFoundException("Nota fiscal não encontrada.");
        _db.NotasFiscais.Remove(nf);
        await _db.SaveChangesAsync();
    }
}

