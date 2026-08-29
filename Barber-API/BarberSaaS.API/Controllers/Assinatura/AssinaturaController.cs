using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using BarberSaaS.Application.Assinaturas.Queries;
using BarberSaaS.API.Extensions;

namespace BarberSaaS.API.Controllers.Assinatura
{
    [Route("api/assinaturas")]
    [ApiController]
    [Authorize(Roles = "Client")]
    public class AssinaturaController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AssinaturaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // Assinatura ativa do cliente logado + quanto já foi usado no ciclo atual —
        // usado na tela de agendamento pra oferecer "usar meu plano".
        [HttpGet("minha")]
        public async Task<IActionResult> GetMinha()
        {
            try
            {
                var result = await _mediator.Send(new GetMinhaAssinaturaQuery(this.GetCurrentUserId()));
                return result == null
                    ? NotFound(new { mensagem = "Nenhuma assinatura ativa." })
                    : Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao buscar assinatura.", detalhe = ex.Message });
            }
        }
    }
}
