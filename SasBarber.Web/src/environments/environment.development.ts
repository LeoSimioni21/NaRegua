export const environment = {
  production: false,
  apiUrl: 'http://localhost:5204/api',
  googleClientId: '463448182054-8d43vqnilqdndfragvv8paj4tooahemp.apps.googleusercontent.com',
  // Public Key de TESTE do Mercado Pago — só serve pra tokenizar cartão no navegador, nunca
  // cobra nada sozinha (não é sensível, é feita pra ficar exposta no front). Troque pela sua
  // ao criar a aplicação em https://www.mercadopago.com.br/developers/panel/app.
  mercadoPagoPublicKey: '',
};
