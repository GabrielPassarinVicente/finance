using FinanceFlow.Domain.Entities;
using FinanceFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FinanceFlow.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedCategoriasAsync(AppDbContext db, int usuarioId)
    {
        var jaTemCategorias = await db.Categorias.AnyAsync(c => c.UsuarioId == usuarioId);
        if (jaTemCategorias) return;

        var categoriasPadrao = new List<Categoria>
        {
            new() { UsuarioId = usuarioId, Nome = "Alimentação",   Tipo = TipoCategoria.Despesa, Cor = "#ef4444", Icone = "utensils",      Padrao = true },
            new() { UsuarioId = usuarioId, Nome = "Transporte",    Tipo = TipoCategoria.Despesa, Cor = "#f97316", Icone = "car",            Padrao = true },
            new() { UsuarioId = usuarioId, Nome = "Saúde",         Tipo = TipoCategoria.Despesa, Cor = "#10b981", Icone = "heart-pulse",    Padrao = true },
            new() { UsuarioId = usuarioId, Nome = "Moradia",       Tipo = TipoCategoria.Despesa, Cor = "#3b82f6", Icone = "house",          Padrao = true },
            new() { UsuarioId = usuarioId, Nome = "Lazer",         Tipo = TipoCategoria.Despesa, Cor = "#8b5cf6", Icone = "gamepad-2",      Padrao = true },
            new() { UsuarioId = usuarioId, Nome = "Educação",      Tipo = TipoCategoria.Despesa, Cor = "#06b6d4", Icone = "graduation-cap", Padrao = true },
            new() { UsuarioId = usuarioId, Nome = "Salário",       Tipo = TipoCategoria.Receita, Cor = "#22c55e", Icone = "banknote",       Padrao = true },
            new() { UsuarioId = usuarioId, Nome = "Freelance",     Tipo = TipoCategoria.Receita, Cor = "#84cc16", Icone = "briefcase",      Padrao = true },
            new() { UsuarioId = usuarioId, Nome = "Investimentos", Tipo = TipoCategoria.Receita, Cor = "#eab308", Icone = "trending-up",    Padrao = true },
            new() { UsuarioId = usuarioId, Nome = "Outros",        Tipo = TipoCategoria.Despesa, Cor = "#6b7280", Icone = "tag",            Padrao = true },
        };

        db.Categorias.AddRange(categoriasPadrao);
        await db.SaveChangesAsync();
    }
}
