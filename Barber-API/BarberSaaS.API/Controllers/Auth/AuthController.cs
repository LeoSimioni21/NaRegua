using System;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using BarberSaaS.Application;
using BarberSaaS.Application.Auth.Commands;
using BarberSaaS.Application.Auth.DTOs;

namespace BarberSaaS.API.Controllers.Auth
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var result = await _mediator.Send(new LoginCommand(request));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return Unauthorized(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Ocorreu um erro interno inesperado no servidor.", detalhe = ex.Message });
            }
        }

        // Login/cadastro automático via Google — o token já vem verificado no client
        // (Google Identity Services), aqui só revalidamos a assinatura/audience antes
        // de confiar em qualquer dado dele.
        [HttpPost("google")]
        public async Task<IActionResult> LoginComGoogle([FromBody] GoogleLoginRequest request)
        {
            try
            {
                var result = await _mediator.Send(new LoginComGoogleCommand(request.IdToken));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return Unauthorized(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Ocorreu um erro interno inesperado no servidor.", detalhe = ex.Message });
            }
        }
    }
}
