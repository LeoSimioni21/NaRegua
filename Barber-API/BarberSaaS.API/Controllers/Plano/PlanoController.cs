using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using BarberSaaS.Application;
using BarberSaaS.Application.Planos.Commands;
using BarberSaaS.Application.Planos.Queries;
using BarberSaaS.Application.Planos.DTOs;

namespace BarberSaaS.API.Controllers.Plano
{
    // Catálogo de planos de corte (o que o Cliente final assina numa barbearia) — hoje é
    // global, compartilhado por todas as filiais (ver comentário em IPlanoRepository).
    // Leitura é pública (o cliente vê os planos disponíveis antes de logar/assinar);
    // escrita exige Admin.
    [Route("api/planos")]
    [ApiController]
    public class PlanoController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PlanoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _mediator.Send(new GetPlanosQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao listar planos.", detalhe = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            try
            {
                var result = await _mediator.Send(new GetPlanoByIdQuery(id));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao buscar plano.", detalhe = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PlanoRequest request)
        {
            try
            {
                var result = await _mediator.Send(new CreatePlanoCommand(request));
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao criar plano.", detalhe = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] PlanoRequest request)
        {
            try
            {
                var result = await _mediator.Send(new UpdatePlanoCommand(id, request));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao atualizar plano.", detalhe = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            try
            {
                await _mediator.Send(new DeletePlanoCommand(id));
                return NoContent();
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao excluir plano.", detalhe = ex.Message });
            }
        }
    }
}
