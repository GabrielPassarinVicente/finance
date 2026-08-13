using FinanceFlow.Application.DTOs;
using FinanceFlow.Application.Interfaces;
using FinanceFlow.Domain.Enums;
using FinanceFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FinanceFlow.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private static readonly string[] _nomesMeses = { "Jan", "Fev", "Mar", "Abr", "Mai", "Jun", "Jul", "Ago", "Set", "Out", "Nov", "Dez" };

    private readonly AppDbContext _db;

    public DashboardService(AppDbContext db) => _db = db;

    public async Task<DashboardResponse> ObterAsync(int usuarioId)
    {
        var hoje = DateTime.Today;
        var inicioMes = new DateTime(hoje.Year, hoje.Month, 1);
        var fimMes = inicioMes.AddMonths(1).AddDays(-1);

        return new DashboardResponse(
            await ObterResumoAsync(usuarioId, inicioMes, fimMes),
            await ObterGraficoBarrasAsync(usuarioId, hoje),
            await ObterGraficoPizzaAsync(usuarioId, inicioMes, fimMes),
            await ObterUltimasTransacoesAsync(usuarioId),
            await ObterFaturasAVencerAsync(usuarioId, hoje)
        );
    }

    private async Task<DashboardResumo> ObterResumoAsync(int usuarioId, DateTime inicioMes, DateTime fimMes)
    {
        var saldoInicialTotal = await _db.Contas
            .Where(c => c.UsuarioId == usuarioId && c.Ativa)
            .SumAsync(c => c.SaldoInicial);

        var movimentoContasAtivas = await SomarEntradasSaidasAsync(_db.Transacoes
            .Where(t => t.UsuarioId == usuarioId && t.Status == StatusTransacao.Pago && t.Conta.Ativa));
        var saldoTotal = saldoInicialTotal + movimentoContasAtivas.Entradas - movimentoContasAtivas.Saidas;

        var movimentoMes = await SomarEntradasSaidasAsync(_db.Transacoes
            .Where(t => t.UsuarioId == usuarioId && t.Status == StatusTransacao.Pago && t.Data >= inicioMes && t.Data <= fimMes));

        return new DashboardResumo(saldoTotal, movimentoMes.Entradas, movimentoMes.Saidas, movimentoMes.Entradas - movimentoMes.Saidas);
    }

    private async Task<GraficoBarras> ObterGraficoBarrasAsync(int usuarioId, DateTime hoje)
    {
        var inicioPeriodo = new DateTime(hoje.Year, hoje.Month, 1).AddMonths(-5);
        var movimentosPorMes = await _db.Transacoes
            .Where(t => t.UsuarioId == usuarioId && t.Status == StatusTransacao.Pago && t.Data >= inicioPeriodo)
            .GroupBy(t => new { t.Data.Year, t.Data.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Entradas = g.Sum(t => t.Tipo == TipoTransacao.Entrada ? t.Valor : 0),
                Saidas = g.Sum(t => t.Tipo == TipoTransacao.Saida ? t.Valor : 0)
            })
            .ToDictionaryAsync(x => (x.Year, x.Month));

        var meses = new string[6];
        var entradas = new decimal[6];
        var saidas = new decimal[6];
        for (int i = 5; i >= 0; i--)
        {
            var data = hoje.AddMonths(-i);
            var idx = 5 - i;
            meses[idx] = _nomesMeses[data.Month - 1];
            if (movimentosPorMes.TryGetValue((data.Year, data.Month), out var m))
            {
                entradas[idx] = m.Entradas;
                saidas[idx] = m.Saidas;
            }
        }
        return new GraficoBarras(meses, entradas, saidas);
    }

    private async Task<GraficoPizza> ObterGraficoPizzaAsync(int usuarioId, DateTime inicioMes, DateTime fimMes)
    {
        var despesas = await _db.Transacoes
            .Where(t => t.UsuarioId == usuarioId && t.Status == StatusTransacao.Pago
                && t.Tipo == TipoTransacao.Saida && t.Data >= inicioMes && t.Data <= fimMes)
            .GroupBy(t => new { t.CategoriaId, t.Categoria.Nome, t.Categoria.Cor })
            .Select(g => new { g.Key.Nome, g.Key.Cor, Total = g.Sum(t => t.Valor) })
            .ToListAsync();

        return new GraficoPizza(
            despesas.Select(d => d.Nome).ToArray(),
            despesas.Select(d => d.Total).ToArray(),
            despesas.Select(d => d.Cor).ToArray());
    }

    private async Task<IEnumerable<TransacaoResponse>> ObterUltimasTransacoesAsync(int usuarioId) =>
        await _db.Transacoes
            .Include(t => t.Conta)
            .Include(t => t.Categoria)
            .Where(t => t.UsuarioId == usuarioId)
            .OrderByDescending(t => t.Data)
            .Take(5)
            .Select(t => new TransacaoResponse(t.Id, t.ContaId, t.Conta.Nome, t.CategoriaId, t.Categoria.Nome, t.Categoria.Cor,
                t.CartaoId, t.Descricao, t.Valor, t.Data, t.Tipo, t.FormaPagamento, t.Status, t.Observacoes, t.ComprovanteUrl, t.CriadoEm))
            .ToListAsync();

    private async Task<IEnumerable<FaturaAlerta>> ObterFaturasAVencerAsync(int usuarioId, DateTime hoje)
    {
        var cartoes = await _db.Cartoes.Where(c => c.UsuarioId == usuarioId && c.Ativo).ToListAsync();

        var candidatos = cartoes
            .Select(c =>
            {
                var vencimento = new DateTime(hoje.Year, hoje.Month, c.DiaVencimento);
                if (vencimento < hoje) vencimento = vencimento.AddMonths(1);
                return (Cartao: c, DiasParaVencer: (vencimento - hoje).Days);
            })
            .Where(x => x.DiasParaVencer <= 7)
            .ToList();

        if (candidatos.Count == 0) return [];

        var cartaoIds = candidatos.Select(x => x.Cartao.Id).ToList();
        var faturasAbertas = await _db.FaturasCartao
            .Where(f => cartaoIds.Contains(f.CartaoId) && f.MesReferencia == hoje.Month && f.AnoReferencia == hoje.Year && !f.Paga)
            .ToDictionaryAsync(f => f.CartaoId);

        return candidatos
            .Where(x => faturasAbertas.ContainsKey(x.Cartao.Id))
            .Select(x => new FaturaAlerta(x.Cartao.Id, x.Cartao.Nome, faturasAbertas[x.Cartao.Id].ValorTotal, x.DiasParaVencer, x.Cartao.DiaVencimento));
    }

    private static async Task<(decimal Entradas, decimal Saidas)> SomarEntradasSaidasAsync(IQueryable<Domain.Entities.Transacao> query)
    {
        var resultado = await query
            .GroupBy(t => 1)
            .Select(g => new
            {
                Entradas = g.Sum(t => t.Tipo == TipoTransacao.Entrada ? t.Valor : 0),
                Saidas = g.Sum(t => t.Tipo == TipoTransacao.Saida ? t.Valor : 0)
            })
            .FirstOrDefaultAsync();
        return (resultado?.Entradas ?? 0, resultado?.Saidas ?? 0);
    }
}
