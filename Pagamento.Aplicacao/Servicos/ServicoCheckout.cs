using Pagamento.Dominio.Interfaces;
using Pagamento.Dominio.Models;

namespace Pagamento.Aplicacao.Servicos;

public sealed class ServicoCheckout
{
    private readonly IGatewayPagamento _gateway;

    public ServicoCheckout(IGatewayPagamento gateway)
    {
        _gateway = gateway ?? throw new ArgumentNullException(nameof(gateway));
    }

    public Task<ResultadoPagamento> RealizarPagamentoAsync(PagamentoSolicitacao solicitacao, CancellationToken cancellationToken)
    {
        if (solicitacao is null) throw new ArgumentNullException(nameof(solicitacao));
        return _gateway.ProcessarAsync(solicitacao, cancellationToken);
    }
}
