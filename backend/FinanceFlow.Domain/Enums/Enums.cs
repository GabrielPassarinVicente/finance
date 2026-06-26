namespace FinanceFlow.Domain.Enums;

public enum TipoConta { Corrente, Poupanca, Carteira, Digital }
public enum TipoCategoria { Receita, Despesa }
public enum TipoTransacao { Entrada, Saida }
public enum FormaPagamento { PIX, CartaoCredito, CartaoDebito, TED, DOC, Dinheiro, Boleto }
public enum StatusTransacao { Pago, Pendente, Agendado }
public enum BandeiraCartao { Visa, Mastercard, Elo, Amex, Hipercard, Outros }
