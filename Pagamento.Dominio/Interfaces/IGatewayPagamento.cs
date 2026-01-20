using Pagamento.Dominio.Models;

namespace Pagamento.Dominio.Interfaces;

public interface IGatewayPagamento
{
    Task<ResultadoPagamento> ProcessarAsync(PagamentoSolicitacao solicitacao, CancellationToken cancellationToken);
}
