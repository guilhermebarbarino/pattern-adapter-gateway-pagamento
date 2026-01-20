# 🔌 Adapter Pattern — Gateway de Pagamento (.NET)

Projeto Console em **.NET** para demonstrar o **Design Pattern Adapter** em um cenário realista de **integração com gateway de pagamento**.

O sistema suporta **Pix**, **Cartão** e **Boleto**, mas o processamento real é feito por um **cliente legado (simulado)** com interface e formatos diferentes.  
O **Adapter** traduz tudo para o modelo do domínio, mantendo o código limpo e desacoplado.

---

## 🎯 O que este projeto demonstra

- Como proteger seu domínio contra SDKs/APIs externas
- Como evitar espalhar DTOs externos e regras de conversão pela aplicação
- Como aplicar Adapter com nomes e camadas bem definidas
- Como manter **Clean Code** e **SOLID** (principalmente DIP e SRP)
- Como testar a integração (adapter) sem depender de internet

---

## 🧠 O que é o Adapter Pattern

O **Adapter Pattern** permite que duas interfaces incompatíveis trabalhem juntas, através de um objeto “tradutor”.

Neste projeto:
- O domínio fala `IGatewayPagamento`
- O sistema externo (legado) expõe `LegacyPayClient`
- O `GatewayPagamentoAdapter` converte:
  - **Domínio → Legado** (requisição)
  - **Legado → Domínio** (resposta)

Assim, se amanhã você trocar o fornecedor (Stripe, Adyen, PagSeguro), o domínio continua intacto.

---

## 🧩 Cenário

O console simula um checkout:

1. Usuário escolhe o método: **Pix / Cartão / Boleto**
2. Informa o valor e dados mínimos do método
3. O caso de uso (`ServicoCheckout`) chama o gateway (abstração)
4. O adapter traduz a solicitação e chama o cliente legado
5. O adapter traduz a resposta e devolve `ResultadoPagamento`

---

## 🏗️ Arquitetura da solução

- **Pagamento.Dominio**
  - Contratos (`IGatewayPagamento`)
  - Modelos (`PagamentoSolicitacao`, `ResultadoPagamento`)
  - Tipos (`MetodoPagamento`)
- **Pagamento.Aplicacao**
  - Caso de uso (`ServicoCheckout`)
- **Pagamento.Infra**
  - Cliente legado simulado (`LegacyPayClient`)
  - Adapter (`GatewayPagamentoAdapter`)
- **Pagamento.ConsoleApp**
  - Menu e input do usuário (camada de apresentação)
- **Pagamento.Testes**
  - Testes unitários do adapter e do serviço

---


## ▶️ Como executar

### Rodar a aplicação
```bash
dotnet run --project Pagamento.ConsoleApp
