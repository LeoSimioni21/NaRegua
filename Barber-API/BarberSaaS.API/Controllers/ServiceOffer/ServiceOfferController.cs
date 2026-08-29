using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using BarberSaaS.Application;
using BarberSaaS.Application.ServiceOffers.Commands;
using BarberSaaS.Application.ServiceOffers.Queries;
using BarberSaaS.Application.ServiceOffers.DTOs;
using BarberSaaS.API.Extensions;

namespace BarberSaaS.API.Controllers.ServiceOffer
{
    [Route("api/services")]
    [ApiController]
    [Authorize]
    public class ServiceOfferController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ServiceOfferController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // Client não tem FilialId (é agnóstico de filial por design) — listar/detalhar por
        // aqui nunca faz sentido pra esse papel; ele vê os serviços de uma barbearia através
        // de FilialController.GetById (que já embute a lista pública). Restringe pra
        // Admin/Barber, que são os únicos com FilialId na claim.
        [Authorize(Roles = "Admin,Barber")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var filialId = this.GetCurrentFilialId() ?? 0;
                var result = await _mediator.Send(new GetServiceOffersQuery(filialId));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao listar serviços.", detalhe = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,Barber")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            try
            {
                var result = await _mediator.Send(new GetServiceOfferByIdQuery(id));
                if (result.FilialId != this.GetCurrentFilialId())
                {
                    return NotFound(new { mensagem = "Serviço não encontrado na base de dados" });
                }
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao buscar serviço.", detalhe = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ServiceOfferRequest request)
        {
            try
            {
                var filialId = this.GetCurrentFilialId() ?? 0;
                var result = await _mediator.Send(new CreateServiceOfferCommand(filialId, request));
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao criar serviço.", detalhe = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] ServiceOfferRequest request)
        {
            try
            {
                var filialId = this.GetCurrentFilialId() ?? 0;
                var result = await _mediator.Send(new UpdateServiceOfferCommand(id, filialId, request));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao atualizar serviço.", detalhe = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            try
            {
                var filialId = this.GetCurrentFilialId() ?? 0;
                await _mediator.Send(new DeleteServiceOfferCommand(id, filialId));
                return NoContent();
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao excluir serviço.", detalhe = ex.Message });
            }
        }
    }
}
