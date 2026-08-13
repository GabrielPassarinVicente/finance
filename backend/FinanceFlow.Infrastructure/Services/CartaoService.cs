using FinanceFlow.Application.DTOs;
using FinanceFlow.Application.Interfaces;
using FinanceFlow.Domain.Entities;
using FinanceFlow.Domain.Enums;
using FinanceFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FinanceFlow.Infrastructure.Services;

public class CartaoService : ICartaoService
{
    private readonly AppDbContext _db;

    public CartaoService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<CartaoResponse>> ListarAsync(int usuarioId)
    {
        var cartoes = await _db.Cartoes
            .Include(c => c.Conta)
            .Include(c => c.Faturas).ThenInclude(f => f.Lancamentos)
            .Where(c => c.UsuarioId == usuarioId && c.Ativo)
            .ToListAsync();

        return cartoes.Select(c =>
        {
            var fatura = ObterFaturaAtual(c);
            var gasto = fatura?.ValorTotal ?? 0;
            return new CartaoResponse(c.Id, c.ContaId, c.Conta.Nome, c.Nome, c.Bandeira,
                c.LimiteTotal, c.LimiteTotal - gasto, c.DiaFechamento, c.DiaVencimento, c.Ativo);
        });
    }

    public async Task<CartaoResponse> CriarAsync(int usuarioId, CartaoRequest request)
    {
        var conta = await _db.Contas.FirstOrDefaultAsync(c => c.Id == request.ContaId && c.UsuarioId == usuarioId)
            ?? throw new KeyNotFoundException("Conta não encontrada.");

        var cartao = new Cartao
        {
            UsuarioId = usuarioId,
            ContaId = request.ContaId,
            Nome = request.Nome,
            Bandeira = request.Bandeira,
            LimiteTotal = request.LimiteTotal,
            DiaFechamento = request.DiaFechamento,
            DiaVencimento = request.DiaVencimento
        };
        _db.Cartoes.Add(cartao);
        await _db.SaveChangesAsync();
        return new CartaoResponse(cartao.Id, cartao.ContaId, conta.Nome, cartao.Nome, cartao.Bandeira,
            cartao.LimiteTotal, cartao.LimiteTotal, cartao.DiaFechamento, cartao.DiaVencimento, cartao.Ativo);
    }

    public async Task<CartaoResponse> AtualizarAsync(int usuarioId, int id, CartaoRequest request)
    {
        var cartao = await _db.Cartoes.Include(c => c.Conta).FirstOrDefaultAsync(c => c.Id == id && c.UsuarioId == usuarioId)
            ?? throw new KeyNotFoundException("Cartão não encontrado.");
        cartao.Nome = request.Nome;
        cartao.Bandeira = request.Bandeira;
        cartao.LimiteTotal = request.LimiteTotal;
        cartao.DiaFechamento = request.DiaFechamento;
        cartao.DiaVencimento = request.DiaVencimento;
        await _db.SaveChangesAsync();
        return new CartaoResponse(cartao.Id, cartao.ContaId, cartao.Conta.Nome, cartao.Nome, cartao.Bandeira,
            cartao.LimiteTotal, cartao.LimiteTotal, cartao.DiaFechamento, cartao.DiaVencimento, cartao.Ativo);
    }

    public async Task ExcluirAsync(int usuarioId, int id)
    {
        var cartao = await _db.Cartoes.FirstOrDefaultAsync(c => c.Id == id && c.UsuarioId == usuarioId)
            ?? throw new KeyNotFoundException("Cartão não encontrado.");
        cartao.Ativo = false;
        await _db.SaveChangesAsync();
    }

    public async Task<FaturaResponse> ObterFaturaAtualAsync(int usuarioId, int cartaoId)
    {
        var cartao = await _db.Cartoes.FirstOrDefaultAsync(c => c.Id == cartaoId && c.UsuarioId == usuarioId)
            ?? throw new KeyNotFoundException("Cartão não encontrado.");
        var hoje = DateTime.Today;
        var mes = hoje.Month;
        var ano = hoje.Year;
        var fatura = await ObterOuCriarFaturaAsync(cartaoId, mes, ano);
        return MapearFaturaResponse(fatura);
    }

    public async Task<IEnumerable<FaturaResponse>> ListarFaturasAsync(int usuarioId, int cartaoId)
    {
        var cartao = await _db.Cartoes.FirstOrDefaultAsync(c => c.Id == cartaoId && c.UsuarioId == usuarioId)
            ?? throw new KeyNotFoundException("Cartão não encontrado.");
        var faturas = await _db.FaturasCartao
            .Include(f => f.Lancamentos)
            .Where(f => f.CartaoId == cartaoId)
            .OrderByDescending(f => f.AnoReferencia).ThenByDescending(f => f.MesReferencia)
            .Take(12)
            .ToListAsync();
        return faturas.Select(MapearFaturaResponse);
    }

    public async Task AdicionarLancamentoAsync(int usuarioId, LancamentoRequest request)
    {
        var fatura = await _db.FaturasCartao.Include(f => f.Cartao)
            .FirstOrDefaultAsync(f => f.Id == request.FaturaId && f.Cartao.UsuarioId == usuarioId)
            ?? throw new KeyNotFoundException("Fatura não encontrada.");

        var lancamento = new LancamentoCartao
        {
            FaturaId = request.FaturaId,
            TransacaoId = request.TransacaoId,
            Descricao = request.Descricao,
            Valor = request.Valor,
            Data = request.Data,
            Parcelas = request.Parcelas,
            NumeroParcela = request.NumeroParcela
        };
        _db.LancamentosCartao.Add(lancamento);
        fatura.ValorTotal += request.Valor;
        await _db.SaveChangesAsync();
    }

    public async Task PagarFaturaAsync(int usuarioId, PagarFaturaRequest request)
    {
        var fatura = await _db.FaturasCartao.Include(f => f.Cartao)
            .FirstOrDefaultAsync(f => f.Id == request.FaturaId && f.Cartao.UsuarioId == usuarioId)
            ?? throw new KeyNotFoundException("Fatura não encontrada.");

        var conta = await _db.Contas.FirstOrDefaultAsync(c => c.Id == request.ContaDebitoId && c.UsuarioId == usuarioId)
            ?? throw new KeyNotFoundException("Conta não encontrada.");

        var categoriaId = await _db.Categorias
            .Where(c => c.UsuarioId == usuarioId && c.Nome == "Outros")
            .Select(c => (int?)c.Id)
            .FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Categoria \"Outros\" não encontrada.");

        var transacao = new Transacao
        {
            UsuarioId = usuarioId,
            ContaId = request.ContaDebitoId,
            CategoriaId = categoriaId,
            CartaoId = fatura.CartaoId,
            Descricao = $"Pagamento fatura {fatura.MesReferencia:00}/{fatura.AnoReferencia} - {fatura.Cartao.Nome}",
            Valor = fatura.ValorTotal,
            Data = DateTime.Today,
            Tipo = TipoTransacao.Saida,
            FormaPagamento = FormaPagamento.PIX,
            Status = StatusTransacao.Pago
        };
        _db.Transacoes.Add(transacao);

        fatura.Paga = true;
        fatura.DataPagamento = DateTime.Today;
        await _db.SaveChangesAsync();
    }

    private FaturaCartao? ObterFaturaAtual(Cartao cartao)
    {
        var hoje = DateTime.Today;
        return cartao.Faturas.FirstOrDefault(f => f.MesReferencia == hoje.Month && f.AnoReferencia == hoje.Year);
    }

    private async Task<FaturaCartao> ObterOuCriarFaturaAsync(int cartaoId, int mes, int ano)
    {
        var fatura = await _db.FaturasCartao.Include(f => f.Lancamentos)
            .FirstOrDefaultAsync(f => f.CartaoId == cartaoId && f.MesReferencia == mes && f.AnoReferencia == ano);

        if (fatura == null)
        {
            fatura = new FaturaCartao { CartaoId = cartaoId, MesReferencia = mes, AnoReferencia = ano };
            _db.FaturasCartao.Add(fatura);
            await _db.SaveChangesAsync();
        }
        return fatura;
    }

    private static FaturaResponse MapearFaturaResponse(FaturaCartao f) =>
        new(f.Id, f.CartaoId, f.MesReferencia, f.AnoReferencia, f.ValorTotal, f.Paga, f.DataPagamento,
            f.Lancamentos.Select(l => new LancamentoResponse(l.Id, l.Descricao, l.Valor, l.Data, l.Parcelas, l.NumeroParcela)));
}

