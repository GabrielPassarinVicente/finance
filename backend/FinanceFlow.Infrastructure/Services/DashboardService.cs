using FinanceFlow.Application.DTOs;
using FinanceFlow.Application.Interfaces;
using FinanceFlow.Domain.Enums;
using FinanceFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FinanceFlow.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _db;

    public DashboardService(AppDbContext db) => _db = db;

    public async Task<DashboardResponse> ObterAsync(int usuarioId)
    {
        var hoje = DateTime.Today;
        var inicioMes = new DateTime(hoje.Year, hoje.Month, 1);
        var fimMes = inicioMes.AddMonths(1).AddDays(-1);

        // Saldo total de todas as contas
        var contas = await _db.Contas.Where(c => c.UsuarioId == usuarioId && c.Ativa).ToListAsync();
        var transacoesPagas = await _db.Transacoes
            .Where(t => t.UsuarioId == usuarioId && t.Status == StatusTransacao.Pago)
            .ToListAsync();

        decimal saldoTotal = 0;
        foreach (var conta in contas)
        {
            var entradas = transacoesPagas.Where(t => t.ContaId == conta.Id && t.Tipo == TipoTransacao.Entrada).Sum(t => t.Valor);
            var saidas = transacoesPagas.Where(t => t.ContaId == conta.Id && t.Tipo == TipoTransacao.Saida).Sum(t => t.Valor);
            saldoTotal += conta.SaldoInicial + entradas - saidas;
        }

        var transacoesMes = transacoesPagas.Where(t => t.Data >= inicioMes && t.Data <= fimMes).ToList();
        var entradasMes = transacoesMes.Where(t => t.Tipo == TipoTransacao.Entrada).Sum(t => t.Valor);
        var saidasMes = transacoesMes.Where(t => t.Tipo == TipoTransacao.Saida).Sum(t => t.Valor);

        // GrÃ¡fico Ãºltimos 6 meses
        var meses = new string[6];
        var entradasArr = new decimal[6];
        var saidasArr = new decimal[6];
        var nomesMeses = new[] { "Jan", "Fev", "Mar", "Abr", "Mai", "Jun", "Jul", "Ago", "Set", "Out", "Nov", "Dez" };

        for (int i = 5; i >= 0; i--)
        {
            var data = hoje.AddMonths(-i);
            var inicio = new DateTime(data.Year, data.Month, 1);
            var fim = inicio.AddMonths(1).AddDays(-1);
            var idx = 5 - i;
            meses[idx] = nomesMeses[data.Month - 1];
            var transacoesMesAtual = transacoesPagas.Where(t => t.Data >= inicio && t.Data <= fim).ToList();
            entradasArr[idx] = transacoesMesAtual.Where(t => t.Tipo == TipoTransacao.Entrada).Sum(t => t.Valor);
            saidasArr[idx] = transacoesMesAtual.Where(t => t.Tipo == TipoTransacao.Saida).Sum(t => t.Valor);
        }

        // GrÃ¡fico de pizza por categoria
        var categorias = await _db.Categorias.Where(c => c.UsuarioId == usuarioId).ToListAsync();
        var despesasPorCategoria = transacoesMes
            .Where(t => t.Tipo == TipoTransacao.Saida)
            .GroupBy(t => t.CategoriaId)
            .Select(g => new { CategoriaId = g.Key, Total = g.Sum(t => t.Valor) })
            .ToList();

        var catNomes = despesasPorCategoria
            .Select(d => categorias.FirstOrDefault(c => c.Id == d.CategoriaId)?.Nome ?? "Outros")
            .ToArray();
        var catValores = despesasPorCategoria.Select(d => d.Total).ToArray();
        var catCores = despesasPorCategoria
            .Select(d => categorias.FirstOrDefault(c => c.Id == d.CategoriaId)?.Cor ?? "#6b7280")
            .ToArray();

        // Ãšltimas 5 transaÃ§Ãµes
        var ultimasTransacoes = await _db.Transacoes
            .Include(t => t.Conta)
            .Include(t => t.Categoria)
            .Where(t => t.UsuarioId == usuarioId)
            .OrderByDescending(t => t.Data)
            .Take(5)
            .Select(t => new TransacaoResponse(t.Id, t.ContaId, t.Conta.Nome, t.CategoriaId, t.Categoria.Nome, t.Categoria.Cor,
                t.CartaoId, t.Descricao, t.Valor, t.Data, t.Tipo, t.FormaPagamento, t.Status, t.Observacoes, t.ComprovanteUrl, t.CriadoEm))
            .ToListAsync();

        // Faturas a vencer em 7 dias
        var faturasAVencer = new List<FaturaAlerta>();
        var cartoes = await _db.Cartoes.Where(c => c.UsuarioId == usuarioId && c.Ativo).ToListAsync();
        foreach (var cartao in cartoes)
        {
            var vencimento = new DateTime(hoje.Year, hoje.Month, cartao.DiaVencimento);
            if (vencimento < hoje) vencimento = vencimento.AddMonths(1);
            var diasParaVencer = (vencimento - hoje).Days;
            if (diasParaVencer <= 7)
            {
                var fatura = await _db.FaturasCartao.FirstOrDefaultAsync(f =>
                    f.CartaoId == cartao.Id && f.MesReferencia == hoje.Month && f.AnoReferencia == hoje.Year && !f.Paga);
                if (fatura != null)
                    faturasAVencer.Add(new FaturaAlerta(cartao.Id, cartao.Nome, fatura.ValorTotal, diasParaVencer, cartao.DiaVencimento));
            }
        }

        return new DashboardResponse(
            new DashboardResumo(saldoTotal, entradasMes, saidasMes, entradasMes - saidasMes),
            new GraficoBarras(meses, entradasArr, saidasArr),
            new GraficoPizza(catNomes, catValores, catCores),
            ultimasTransacoes,
            faturasAVencer
        );
    }
}

