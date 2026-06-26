namespace FinanceFlow.Domain.Entities;

public class NotaFiscal
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int? TransacaoId { get; set; }
    public string NumeroNF { get; set; } = string.Empty;
    public string Fornecedor { get; set; } = string.Empty;
    public string CNPJ { get; set; } = string.Empty;
    public DateTime DataEmissao { get; set; }
    public decimal ValorTotal { get; set; }
    public string? Descricao { get; set; }
    public string? ArquivoUrl { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public Usuario Usuario { get; set; } = null!;
    public Transacao? Transacao { get; set; }
}
