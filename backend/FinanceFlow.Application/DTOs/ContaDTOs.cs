using FinanceFlow.Domain.Enums;

namespace FinanceFlow.Application.DTOs;

public record ContaRequest(string Nome, string Banco, TipoConta Tipo, decimal SaldoInicial);
public record ContaResponse(int Id, string Nome, string Banco, TipoConta Tipo, decimal SaldoInicial, decimal SaldoAtual, bool Ativa, DateTime CriadoEm);
