using Pagamento.Aplicacao.Servicos;
using Pagamento.ConsoleApp.App;
using Pagamento.Infra.Adapters;
using Pagamento.Infra.Legado;

var gateway = new GatewayPagamentoAdapter(new LegacyPayClient());
var checkout = new ServicoCheckout(gateway);

var app = new AplicacaoConsole(checkout, new LeitorConsole());
await app.ExecutarAsync();
