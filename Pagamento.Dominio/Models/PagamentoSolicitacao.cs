using Pagamento.Dominio.Enums;

namespace Pagamento.Dominio.Models;

public sealed class PagamentoSolicitacao
{
    public PagamentoSolicitacao(decimal valor, string moeda, MetodoPagamento metodo, string? chavePix = null, string? numeroCartao = null, string? documentoPagador = null)
    {
        if (valor <= 0) throw new ArgumentOutOfRangeException(nameof(valor), "Valor deve ser maior que zero.");
        if (string.IsNullOrWhiteSpace(moeda)) throw new ArgumentException("Moeda é obrigatória.", nameof(moeda));

        Valor = valor;
        Moeda = moeda.Trim().ToUpperInvariant();
        Metodo = metodo;

        ChavePix = string.IsNullOrWhiteSpace(chavePix) ? null : chavePix.Trim();
        NumeroCartao = string.IsNullOrWhiteSpace(numeroCartao) ? null : numeroCartao.Trim();
        DocumentoPagador = string.IsNullOrWhiteSpace(documentoPagador) ? null : documentoPagador.Trim();

        ValidarPorMetodo();
    }

    public decimal Valor { get; }
    public string Moeda { get; }
    public MetodoPagamento Metodo { get; }

    public string? ChavePix { get; }
    public string? NumeroCartao { get; }
    public string? DocumentoPagador { get; }

    private void ValidarPorMetodo()
    {
        if (Metodo == MetodoPagamento.Pix && string.IsNullOrWhiteSpace(ChavePix))
            throw new ArgumentException("Chave Pix é obrigatória para pagamento via Pix.", nameof(ChavePix));

        if (Metodo == MetodoPagamento.Cartao && string.IsNullOrWhiteSpace(NumeroCartao))
            throw new ArgumentException("Número do cartão é obrigatório para pagamento via Cartão.", nameof(NumeroCartao));

        if (Metodo == MetodoPagamento.Boleto && string.IsNullOrWhiteSpace(DocumentoPagador))
            throw new ArgumentException("Documento do pagador é obrigatório para pagamento via Boleto.", nameof(DocumentoPagador));
    }
}
