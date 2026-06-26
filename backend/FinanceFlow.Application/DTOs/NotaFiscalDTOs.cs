namespace FinanceFlow.Application.DTOs;

public record NotaFiscalRequest(
    int? TransacaoId,
    string NumeroNF,
    string Fornecedor,
    string CNPJ,
    DateTime DataEmissao,
    decimal ValorTotal,
    string? Descricao,
    string? ArquivoUrl
);

public record NotaFiscalResponse(
    int Id,
    int? TransacaoId,
    string? TransacaoDescricao,
    string NumeroNF,
    string Fornecedor,
    string CNPJ,
    DateTime DataEmissao,
    decimal ValorTotal,
    string? Descricao,
    string? ArquivoUrl,
    DateTime CriadoEm
);
