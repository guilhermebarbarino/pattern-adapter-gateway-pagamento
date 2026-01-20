using Pagamento.Dominio.Models;

namespace Pagamento.Aplicacao.Interfaces
{
    public interface ILeitorConsole
    {
        PagamentoSolicitacao LerSolicitacao();
    }
}
