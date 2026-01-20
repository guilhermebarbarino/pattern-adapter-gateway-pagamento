namespace Pagamento.Infra.Legado
{
    public sealed class LegacyPayClient
    {
        // Simula um SDK legado que trabalha com centavos, status "OK"/"NOK" e campos com nomes diferentes.
        public LegacyPayResposta ProcessPayment(LegacyPayRequisicao requisicao)
        {
            // regra fake: aprova se valorCentavos <= 50000 (R$ 500,00)
            var aprovado = requisicao.AmountInCents <= 50000;

            return new LegacyPayResposta
            {
                Status = aprovado ? "OK" : "NOK",
                TransactionCode = $"LEG-{Guid.NewGuid():N}".ToUpperInvariant(),
                Message = aprovado ? "Pagamento aprovado no legado." : "Pagamento recusado no legado."
            };
        }
    }

    public sealed class LegacyPayRequisicao
    {
        public int AmountInCents { get; set; }
        public string Currency { get; set; } = "BRL";
        public string PaymentType { get; set; } = ""; // "PIX" | "CARD" | "BOLETO"
        public string? PixKey { get; set; }
        public string? CardNumber { get; set; }
        public string? PayerDocument { get; set; }
    }

    public sealed class LegacyPayResposta
    {
        public string Status { get; set; } = "";
        public string TransactionCode { get; set; } = "";
        public string Message { get; set; } = "";
    }
}
