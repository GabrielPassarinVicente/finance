using FinanceFlow.Domain.Entities;
using FinanceFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FinanceFlow.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Conta> Contas => Set<Conta>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Transacao> Transacoes => Set<Transacao>();
    public DbSet<Cartao> Cartoes => Set<Cartao>();
    public DbSet<FaturaCartao> FaturasCartao => Set<FaturaCartao>();
    public DbSet<LancamentoCartao> LancamentosCartao => Set<LancamentoCartao>();
    public DbSet<NotaFiscal> NotasFiscais => Set<NotaFiscal>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Nome).HasMaxLength(200);
            e.Property(u => u.Email).HasMaxLength(200);
        });

        modelBuilder.Entity<Conta>(e =>
        {
            e.Property(c => c.SaldoInicial).HasColumnType("decimal(18,2)");
            e.HasOne(c => c.Usuario).WithMany(u => u.Contas).HasForeignKey(c => c.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Categoria>(e =>
        {
            e.Property(c => c.Nome).HasMaxLength(100);
            e.Property(c => c.Cor).HasMaxLength(20);
            e.Property(c => c.Icone).HasMaxLength(50);
            e.HasOne(c => c.Usuario).WithMany(u => u.Categorias).HasForeignKey(c => c.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Transacao>(e =>
        {
            e.Property(t => t.Valor).HasColumnType("decimal(18,2)");
            e.HasOne(t => t.Usuario).WithMany(u => u.Transacoes).HasForeignKey(t => t.UsuarioId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne(t => t.Conta).WithMany(c => c.Transacoes).HasForeignKey(t => t.ContaId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne(t => t.Categoria).WithMany(c => c.Transacoes).HasForeignKey(t => t.CategoriaId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne(t => t.Cartao).WithMany(c => c.Transacoes).HasForeignKey(t => t.CartaoId).IsRequired(false).OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Cartao>(e =>
        {
            e.Property(c => c.LimiteTotal).HasColumnType("decimal(18,2)");
            e.HasOne(c => c.Usuario).WithMany(u => u.Cartoes).HasForeignKey(c => c.UsuarioId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne(c => c.Conta).WithMany(ct => ct.Cartoes).HasForeignKey(c => c.ContaId).OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<FaturaCartao>(e =>
        {
            e.Property(f => f.ValorTotal).HasColumnType("decimal(18,2)");
            e.HasOne(f => f.Cartao).WithMany(c => c.Faturas).HasForeignKey(f => f.CartaoId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LancamentoCartao>(e =>
        {
            e.Property(l => l.Valor).HasColumnType("decimal(18,2)");
            e.HasOne(l => l.Fatura).WithMany(f => f.Lancamentos).HasForeignKey(l => l.FaturaId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(l => l.Transacao).WithMany().HasForeignKey(l => l.TransacaoId).IsRequired(false).OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<NotaFiscal>(e =>
        {
            e.Property(n => n.ValorTotal).HasColumnType("decimal(18,2)");
            e.HasOne(n => n.Usuario).WithMany(u => u.NotasFiscais).HasForeignKey(n => n.UsuarioId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(n => n.Transacao).WithOne(t => t.NotaFiscal).HasForeignKey<NotaFiscal>(n => n.TransacaoId).IsRequired(false).OnDelete(DeleteBehavior.NoAction);
        });
    }
}
