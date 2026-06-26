namespace FinanceFlow.Domain.Entities;

public class FaturaCartao
{
    public int Id { get; set; }
    public int CartaoId { get; set; }
    public int MesReferencia { get; set; }
    public int AnoReferencia { get; set; }
    public decimal ValorTotal { get; set; }
    public bool Paga { get; set; } = false;
    public DateTime? DataPagamento { get; set; }

    public Cartao Cartao { get; set; } = null!;
    public ICollection<LancamentoCartao> Lancamentos { get; set; } = new List<LancamentoCartao>();
}
