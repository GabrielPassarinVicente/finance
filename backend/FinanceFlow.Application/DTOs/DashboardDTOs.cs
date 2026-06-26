namespace FinanceFlow.Application.DTOs;

public record DashboardResumo(decimal SaldoTotal, decimal EntradasMes, decimal SaidasMes, decimal SaldoMes);
public record GraficoBarras(string[] Meses, decimal[] Entradas, decimal[] Saidas);
public record GraficoPizza(string[] Categorias, decimal[] Valores, string[] Cores);
public record FaturaAlerta(int CartaoId, string CartaoNome, decimal Valor, int DiasParaVencer, int DiaVencimento);
public record DashboardResponse(
    DashboardResumo Resumo,
    GraficoBarras GraficoMensal,
    GraficoPizza GraficoCategorias,
    IEnumerable<TransacaoResponse> UltimasTransacoes,
    IEnumerable<FaturaAlerta> FaturasAVencer
);
