using FinanceFlow.Domain.Enums;

namespace FinanceFlow.Application.DTOs;

public record CartaoRequest(int ContaId, string Nome, BandeiraCartao Bandeira, decimal LimiteTotal, int DiaFechamento, int DiaVencimento);
public record CartaoResponse(int Id, int ContaId, string ContaNome, string Nome, BandeiraCartao Bandeira, decimal LimiteTotal, decimal LimiteDisponivel, int DiaFechamento, int DiaVencimento, bool Ativo);

public record FaturaResponse(int Id, int CartaoId, int Mes, int Ano, decimal ValorTotal, bool Paga, DateTime? DataPagamento, IEnumerable<LancamentoResponse> Lancamentos);
public record LancamentoRequest(int FaturaId, int? TransacaoId, string Descricao, decimal Valor, DateTime Data, int Parcelas, int NumeroParcela);
public record LancamentoResponse(int Id, string Descricao, decimal Valor, DateTime Data, int Parcelas, int NumeroParcela);

public record PagarFaturaRequest(int FaturaId, int ContaDebitoId);
