using Pagamento.Aplicacao.Servicos;
using Pagamento.Dominio.Enums;
using Pagamento.Dominio.Interfaces;
using Pagamento.Dominio.Models;

namespace Pagamento.Testes;

public sealed class ServicoCheckoutTests
{
    [Fact]
    public async Task RealizarPagamentoAsync_deve_delegar_para_gateway()
    {
        var gateway = new GatewayFake();
        var checkout = new ServicoCheckout(gateway);

        var solicitacao = new PagamentoSolicitacao(10m, "BRL", MetodoPagamento.Pix, chavePix: "x");

        var resultado = await checkout.RealizarPagamentoAsync(solicitacao, CancellationToken.None);

        Assert.True(gateway.FoiChamado);
        Assert.True(resultado.Aprovado);
    }

    private sealed class GatewayFake : IGatewayPagamento
    {
        public bool FoiChamado { get; private set; }

        public Task<ResultadoPagamento> ProcessarAsync(PagamentoSolicitacao solicitacao, CancellationToken cancellationToken)
        {
            FoiChamado = true;
            return Task.FromResult(new ResultadoPagamento(true, "T-123", "ok"));
        }
    }
}
