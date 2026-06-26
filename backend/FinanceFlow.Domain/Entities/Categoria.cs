using FinanceFlow.Domain.Enums;

namespace FinanceFlow.Domain.Entities;

public class Categoria
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public TipoCategoria Tipo { get; set; }
    public string Cor { get; set; } = "#6366f1";
    public string Icone { get; set; } = "tag";
    public bool Padrao { get; set; } = false;

    public Usuario Usuario { get; set; } = null!;
    public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
}
