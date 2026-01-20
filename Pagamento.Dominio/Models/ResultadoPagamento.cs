namespace Pagamento.Dominio.Models;

public sealed class ResultadoPagamento
{
    public ResultadoPagamento(bool aprovado, string idTransacao, string mensagem)
    {
        if (string.IsNullOrWhiteSpace(idTransacao)) throw new ArgumentException("Id da transação é obrigatório.", nameof(idTransacao));
        if (string.IsNullOrWhiteSpace(mensagem)) throw new ArgumentException("Mensagem é obrigatória.", nameof(mensagem));

        Aprovado = aprovado;
        IdTransacao = idTransacao.Trim();
        Mensagem = mensagem.Trim();
    }

    public bool Aprovado { get; }
    public string IdTransacao { get; }
    public string Mensagem { get; }
}
