using Pagamento.Dominio.Enums;
using Pagamento.Dominio.Models;
using Pagamento.Infra.Adapters;
using Pagamento.Infra.Legado;

namespace Pagamento.Testes;

public sealed class GatewayPagamentoAdapterTests
{
    [Fact]
    public async Task ProcessarAsync_quando_legado_retornar_ok_deve_retornar_aprovado()
    {
        var adapter = new GatewayPagamentoAdapter(new LegacyPayClient());

        var solicitacao = new PagamentoSolicitacao(
            valor: 100m,
            moeda: "BRL",
            metodo: MetodoPagamento.Pix,
            chavePix: "chave@pix");

        var resultado = await adapter.ProcessarAsync(solicitacao, CancellationToken.None);

        Assert.True(resultado.Aprovado);
        Assert.StartsWith("LEG-", resultado.IdTransacao);
    }

    [Fact]
    public async Task ProcessarAsync_quando_valor_alto_deve_retornar_recusado()
    {
        var adapter = new GatewayPagamentoAdapter(new LegacyPayClient());

        var solicitacao = new PagamentoSolicitacao(
            valor: 999m,
            moeda: "BRL",
            metodo: MetodoPagamento.Cartao,
            numeroCartao: "4111111111111111");

        var resultado = await adapter.ProcessarAsync(solicitacao, CancellationToken.None);

        Assert.False(resultado.Aprovado);
        Assert.StartsWith("LEG-", resultado.IdTransacao);
    }
}
