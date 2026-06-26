using FinanceFlow.Domain.Enums;

namespace FinanceFlow.Domain.Entities;

public class Cartao
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int ContaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public BandeiraCartao Bandeira { get; set; }
    public decimal LimiteTotal { get; set; }
    public int DiaFechamento { get; set; }
    public int DiaVencimento { get; set; }
    public bool Ativo { get; set; } = true;

    public Usuario Usuario { get; set; } = null!;
    public Conta Conta { get; set; } = null!;
    public ICollection<FaturaCartao> Faturas { get; set; } = new List<FaturaCartao>();
    public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
}
