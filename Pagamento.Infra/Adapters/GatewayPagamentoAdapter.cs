using Pagamento.Dominio.Enums;
using Pagamento.Dominio.Interfaces;
using Pagamento.Dominio.Models;
using Pagamento.Infra.Legado;

namespace Pagamento.Infra.Adapters;

public sealed class GatewayPagamentoAdapter : IGatewayPagamento
{
    private readonly LegacyPayClient _clienteLegado;

    public GatewayPagamentoAdapter(LegacyPayClient clienteLegado)
    {
        _clienteLegado = clienteLegado ?? throw new ArgumentNullException(nameof(clienteLegado));
    }

    public Task<ResultadoPagamento> ProcessarAsync(PagamentoSolicitacao solicitacao, CancellationToken cancellationToken)
    {
        if (solicitacao is null) throw new ArgumentNullException(nameof(solicitacao));

        // Adapter traduz: Domínio -> Legado
        var requisicao = new LegacyPayRequisicao
        {
            AmountInCents = ConverterParaCentavos(solicitacao.Valor),
            Currency = solicitacao.Moeda,
            PaymentType = MapearTipoPagamento(solicitacao.Metodo),
            PixKey = solicitacao.ChavePix,
            CardNumber = solicitacao.NumeroCartao,
            PayerDocument = solicitacao.DocumentoPagador
        };

        var respostaLegado = _clienteLegado.ProcessPayment(requisicao);

        // Adapter traduz: Legado -> Domínio
        var aprovado = string.Equals(respostaLegado.Status, "OK", StringComparison.OrdinalIgnoreCase);

        var resultado = new ResultadoPagamento(
            aprovado: aprovado,
            idTransacao: respostaLegado.TransactionCode,
            mensagem: respostaLegado.Message);

        return Task.FromResult(resultado);
    }

    private static int ConverterParaCentavos(decimal valor)
    {
        // Regra simples: arredonda para 2 casas e converte
        var arredondado = decimal.Round(valor, 2, MidpointRounding.AwayFromZero);
        return (int)(arredondado * 100m);
    }

    private static string MapearTipoPagamento(MetodoPagamento metodo)
    {
        return metodo switch
        {
            MetodoPagamento.Pix => "PIX",
            MetodoPagamento.Cartao => "CARD",
            MetodoPagamento.Boleto => "BOLETO",
            _ => throw new NotSupportedException($"Método não suportado: {metodo}")
        };
    }
}
