using FinanceFlow.Domain.Enums;

namespace FinanceFlow.Application.DTOs;

public record CategoriaRequest(string Nome, TipoCategoria Tipo, string Cor, string Icone);
public record CategoriaResponse(int Id, string Nome, TipoCategoria Tipo, string Cor, string Icone, bool Padrao);
