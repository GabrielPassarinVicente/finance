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

        var result = new List<ContaResponse>();
        foreach (var conta in contas)
        {
            var saldoAtual = await CalcularSaldoAsync(conta.Id);
            result.Add(MapearContaResponse(conta, saldoAtual));
        }
        return result;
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
            ?? throw new KeyNotFoundException("Conta nÃ£o encontrada.");
        conta.Nome = request.Nome;
        conta.Banco = request.Banco;
        conta.Tipo = request.Tipo;
        conta.SaldoInicial = request.SaldoInicial;
        await _db.SaveChangesAsync();
        var saldoAtual = await CalcularSaldoAsync(conta.Id);
        return MapearContaResponse(conta, saldoAtual);
    }

    public async Task ExcluirAsync(int usuarioId, int id)
    {
        var conta = await _db.Contas.FirstOrDefaultAsync(c => c.Id == id && c.UsuarioId == usuarioId)
            ?? throw new KeyNotFoundException("Conta nÃ£o encontrada.");
        conta.Ativa = false;
        await _db.SaveChangesAsync();
    }

    private async Task<decimal> CalcularSaldoAsync(int contaId)
    {
        var conta = await _db.Contas.FindAsync(contaId);
        if (conta == null) return 0;
        var movimentos = await _db.Transacoes
            .Where(t => t.ContaId == contaId && t.Status == StatusTransacao.Pago)
            .ToListAsync();
        var totalEntradas = movimentos.Where(t => t.Tipo == TipoTransacao.Entrada).Sum(t => t.Valor);
        var totalSaidas = movimentos.Where(t => t.Tipo == TipoTransacao.Saida).Sum(t => t.Valor);
        return conta.SaldoInicial + totalEntradas - totalSaidas;
    }

    private static ContaResponse MapearContaResponse(Conta c, decimal saldoAtual) =>
        new(c.Id, c.Nome, c.Banco, c.Tipo, c.SaldoInicial, saldoAtual, c.Ativa, c.CriadoEm);
}

