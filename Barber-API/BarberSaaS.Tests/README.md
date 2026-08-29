# BarberSaaS.Tests

Projeto de testes automatizados do backend. Rodar com:

```
dotnet test BarberSaaS.Tests/BarberSaaS.Tests.csproj
```

## Como o projeto está organizado

- **`Users/`** — testes de handler (mock de `IUserRepository` via Moq) cobrindo as correções
  de isolamento multi-tenant: um Admin nunca lê/edita/apaga/troca senha de um Admin ou Barber
  de outra Filial, mas continua podendo gerenciar a própria conta e qualquer Client.
- **`AssinaturasFiliais/`** — toda a lógica de assinatura da Filial com o SasBarber (Plano
  Completo/Básico), com `FakeMercadoPagoGateway` no lugar do gateway de verdade — **nenhum
  teste bate na rede do Mercado Pago**.
- **`Assinaturas/`** — `CicloAssinatura` (função pura de cálculo de ciclo de cobrança).
- **`Integration/`** — 2 testes de ponta a ponta pela pilha HTTP real (`WebApplicationFactory<Program>`
  + SQLite em memória, ver `CustomWebApplicationFactory.cs`), confirmando que o isolamento
  multi-tenant também funciona integrado (auth JWT + controller + handler + EF Core), não só
  com mocks. Ambiente roda como `"Testing"` (não `"Development"`) pra pular o
  Swagger/DbSeeder do `Program.cs`, que assume uma migration já aplicada contra SQL Server de
  verdade — cada teste cria e popula seu próprio schema.

## Padrão pra adicionar cobertura nova

**Handler com repositório** — mock a interface do repositório (`Interfaces/*`) com Moq, nunca
o `AppDbContext` direto. Veja `Users/GetUserByIdQueryHandlerTests.cs` como referência.

**Handler que chama o Mercado Pago** — nunca use `MercadoPagoGateway` de verdade. Use (ou
estenda) `AssinaturasFiliais/FakeMercadoPagoGateway.cs`, que implementa `IMercadoPagoGateway`
com comportamento controlável por propriedades públicas.

**Ponta a ponta pela API** — só quando o que se quer testar atravessa mais de uma camada de
propósito (ex: será que o JWT emitido no login realmente carrega a claim certa pro guard do
controller barrar a chamada?). Crie uma nova `CustomWebApplicationFactory` por teste (não
compartilhe via `IClassFixture`) pra não vazar dados semeados de um teste pro outro.

## Cobertura atual

Isso **não é cobertura de 100% do backend** — é a base + o que foi tocado nesta rodada
(isolamento multi-tenant do `UserController` e toda a feature de assinatura SaaS). O resto do
backend (Scheduling, ServiceOffer, Dashboard, Filial, etc.) ainda não tem testes; siga o
mesmo padrão acima ao mexer neles.
