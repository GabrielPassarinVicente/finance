using FinanceFlow.Domain.Enums;

namespace FinanceFlow.Domain.Entities;

public class Transacao
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int ContaId { get; set; }
    public int CategoriaId { get; set; }
    public int? CartaoId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime Data { get; set; }
    public TipoTransacao Tipo { get; set; }
    public FormaPagamento FormaPagamento { get; set; }
    public StatusTransacao Status { get; set; } = StatusTransacao.Pago;
    public string? Observacoes { get; set; }
    public string? ComprovanteUrl { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public Usuario Usuario { get; set; } = null!;
    public Conta Conta { get; set; } = null!;
    public Categoria Categoria { get; set; } = null!;
    public Cartao? Cartao { get; set; }
    public NotaFiscal? NotaFiscal { get; set; }
}
