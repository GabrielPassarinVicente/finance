namespace FinanceFlow.Domain.Entities;

public class LancamentoCartao
{
    public int Id { get; set; }
    public int FaturaId { get; set; }
    public int? TransacaoId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime Data { get; set; }
    public int Parcelas { get; set; } = 1;
    public int NumeroParcela { get; set; } = 1;

    public FaturaCartao Fatura { get; set; } = null!;
    public Transacao? Transacao { get; set; }
}
