namespace BarberSaaS.Application.AssinaturasFiliais.DTOs;

// CardToken vem do MP.js (tokenização no navegador) — nunca o número do cartão.
// Bandeira/UltimosDigitos também vêm do retorno da tokenização no navegador (dado de
// exibição, não sensível) — só pra mostrar "Visa terminando em 1234" na tela depois.
public record AssinarPlanoRequest(int PlanoSaasId, string CardToken, string Bandeira, string UltimosDigitos);
