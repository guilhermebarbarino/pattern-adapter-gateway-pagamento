using Pagamento.Aplicacao.Interfaces;
using Pagamento.Dominio.Enums;
using Pagamento.Dominio.Models;

namespace Pagamento.ConsoleApp.App;

public sealed class LeitorConsole : ILeitorConsole
{
    public PagamentoSolicitacao LerSolicitacao()
    {
        Console.WriteLine("=== Adapter Pattern — Gateway de Pagamento ===");
        Console.WriteLine("1) Pix");
        Console.WriteLine("2) Cartão");
        Console.WriteLine("3) Boleto");
        Console.Write("Escolha o método: ");

        var metodo = LerMetodo();
        var valor = LerValor();

        return metodo switch
        {
            MetodoPagamento.Pix => CriarPix(valor),
            MetodoPagamento.Cartao => CriarCartao(valor),
            MetodoPagamento.Boleto => CriarBoleto(valor),
            _ => throw new InvalidOperationException("Método inválido.")
        };
    }

    private static MetodoPagamento LerMetodo()
    {
        while (true)
        {
            var opcao = Console.ReadLine()?.Trim();

            if (opcao == "1") return MetodoPagamento.Pix;
            if (opcao == "2") return MetodoPagamento.Cartao;
            if (opcao == "3") return MetodoPagamento.Boleto;

            Console.Write("Opção inválida. Escolha 1, 2 ou 3: ");
        }
    }

    private static decimal LerValor()
    {
        Console.Write("Valor (ex.: 49,90): ");
        while (true)
        {
            var texto = Console.ReadLine();
            if (decimal.TryParse(texto, out var valor) && valor > 0)
                return valor;

            Console.Write("Valor inválido. Digite novamente: ");
        }
    }

    private static PagamentoSolicitacao CriarPix(decimal valor)
    {
        Console.Write("Chave Pix: ");
        var chave = Console.ReadLine();
        return new PagamentoSolicitacao(valor, "BRL", MetodoPagamento.Pix, chavePix: chave);
    }

    private static PagamentoSolicitacao CriarCartao(decimal valor)
    {
        Console.Write("Número do cartão: ");
        var cartao = Console.ReadLine();
        return new PagamentoSolicitacao(valor, "BRL", MetodoPagamento.Cartao, numeroCartao: cartao);
    }

    private static PagamentoSolicitacao CriarBoleto(decimal valor)
    {
        Console.Write("Documento do pagador (CPF/CNPJ): ");
        var doc = Console.ReadLine();
        return new PagamentoSolicitacao(valor, "BRL", MetodoPagamento.Boleto, documentoPagador: doc);
    }
}
