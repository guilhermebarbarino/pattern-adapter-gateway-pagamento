using Pagamento.Aplicacao.Interfaces;
using Pagamento.Aplicacao.Servicos;

namespace Pagamento.ConsoleApp.App;

public sealed class AplicacaoConsole
{
    private readonly ServicoCheckout _checkout;
    private readonly ILeitorConsole _leitor;

    public AplicacaoConsole(ServicoCheckout checkout, ILeitorConsole leitor)
    {
        _checkout = checkout ?? throw new ArgumentNullException(nameof(checkout));
        _leitor = leitor ?? throw new ArgumentNullException(nameof(leitor));
    }

    public async Task ExecutarAsync()
    {
        var solicitacao = _leitor.LerSolicitacao();

        var resultado = await _checkout.RealizarPagamentoAsync(solicitacao, CancellationToken.None);

        Console.WriteLine();
        Console.WriteLine($"Status: {(resultado.Aprovado ? "APROVADO" : "RECUSADO")}");
        Console.WriteLine($"Transação: {resultado.IdTransacao}");
        Console.WriteLine($"Mensagem: {resultado.Mensagem}");
    }
}
