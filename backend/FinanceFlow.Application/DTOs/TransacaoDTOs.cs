using FinanceFlow.Domain.Enums;

namespace FinanceFlow.Application.DTOs;

public record TransacaoRequest(
    int ContaId,
    int CategoriaId,
    int? CartaoId,
    string Descricao,
    decimal Valor,
    DateTime Data,
    TipoTransacao Tipo,
    FormaPagamento FormaPagamento,
    StatusTransacao Status,
    string? Observacoes,
    string? ComprovanteUrl
);

public record TransacaoResponse(
    int Id,
    int ContaId,
    string ContaNome,
    int CategoriaId,
    string CategoriaNome,
    string CategoriaCor,
    int? CartaoId,
    string Descricao,
    decimal Valor,
    DateTime Data,
    TipoTransacao Tipo,
    FormaPagamento FormaPagamento,
    StatusTransacao Status,
    string? Observacoes,
    string? ComprovanteUrl,
    DateTime CriadoEm
);

public record TransacaoFiltro(
    DateTime? DataInicio,
    DateTime? DataFim,
    int? ContaId,
    int? CategoriaId,
    TipoTransacao? Tipo,
    FormaPagamento? FormaPagamento,
    StatusTransacao? Status,
    int Page = 1,
    int PageSize = 20
);

public record PagedResult<T>(IEnumerable<T> Items, int Total, int Page, int PageSize, int TotalPages);
