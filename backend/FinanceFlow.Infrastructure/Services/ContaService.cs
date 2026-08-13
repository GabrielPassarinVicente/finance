using FinanceFlow.Application.DTOs;
using FinanceFlow.Application.Interfaces;
using FinanceFlow.Domain.Entities;
using FinanceFlow.Domain.Enums;
using FinanceFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FinanceFlow.Infrastructure.Services;

public class ContaService : IContaService
{
    private readonly AppDbContext _db;

    public ContaService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<ContaResponse>> ListarAsync(int usuarioId)
    {
        var contas = await _db.Contas
            .Where(c => c.UsuarioId == usuarioId && c.Ativa)
            .ToListAsync();

        var contaIds = contas.Select(c => c.Id).ToList();
        var movimentosPorConta = await _db.Transacoes
            .Where(t => contaIds.Contains(t.ContaId) && t.Status == StatusTransacao.Pago)
            .GroupBy(t => t.ContaId)
            .Select(g => new
            {
                ContaId = g.Key,
                Entradas = g.Sum(t => t.Tipo == TipoTransacao.Entrada ? t.Valor : 0),
                Saidas = g.Sum(t => t.Tipo == TipoTransacao.Saida ? t.Valor : 0)
            })
            .ToDictionaryAsync(x => x.ContaId, x => x.Entradas - x.Saidas);

        return contas.Select(c => MapearContaResponse(c, c.SaldoInicial + movimentosPorConta.GetValueOrDefault(c.Id)));
    }

    public async Task<ContaResponse> CriarAsync(int usuarioId, ContaRequest request)
    {
        var conta = new Conta
        {
            UsuarioId = usuarioId,
            Nome = request.Nome,
            Banco = request.Banco,
            Tipo = request.Tipo,
            SaldoInicial = request.SaldoInicial
        };
        _db.Contas.Add(conta);
        await _db.SaveChangesAsync();
        return MapearContaResponse(conta, conta.SaldoInicial);
    }

    public async Task<ContaResponse> AtualizarAsync(int usuarioId, int id, ContaRequest request)
    {
        var conta = await _db.Contas.FirstOrDefaultAsync(c => c.Id == id && c.UsuarioId == usuarioId)
            ?? throw new KeyNotFoundException("Conta não encontrada.");
        conta.Nome = request.Nome;
        conta.Banco = request.Banco;
        conta.Tipo = request.Tipo;
        conta.SaldoInicial = request.SaldoInicial;
        await _db.SaveChangesAsync();
        var saldoAtual = await CalcularSaldoAsync(conta);
        return MapearContaResponse(conta, saldoAtual);
    }

    public async Task ExcluirAsync(int usuarioId, int id)
    {
        var conta = await _db.Contas.FirstOrDefaultAsync(c => c.Id == id && c.UsuarioId == usuarioId)
            ?? throw new KeyNotFoundException("Conta não encontrada.");
        conta.Ativa = false;
        await _db.SaveChangesAsync();
    }

    private async Task<decimal> CalcularSaldoAsync(Conta conta)
    {
        var movimento = await _db.Transacoes
            .Where(t => t.ContaId == conta.Id && t.Status == StatusTransacao.Pago)
            .GroupBy(t => 1)
            .Select(g => new
            {
                Entradas = g.Sum(t => t.Tipo == TipoTransacao.Entrada ? t.Valor : 0),
                Saidas = g.Sum(t => t.Tipo == TipoTransacao.Saida ? t.Valor : 0)
            })
            .FirstOrDefaultAsync();
        return conta.SaldoInicial + (movimento?.Entradas ?? 0) - (movimento?.Saidas ?? 0);
    }

    private static ContaResponse MapearContaResponse(Conta c, decimal saldoAtual) =>
        new(c.Id, c.Nome, c.Banco, c.Tipo, c.SaldoInicial, saldoAtual, c.Ativa, c.CriadoEm);
}

