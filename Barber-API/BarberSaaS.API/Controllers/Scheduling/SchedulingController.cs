using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using BarberSaaS.API.Extensions;
using BarberSaaS.Application;
using BarberSaaS.Application.Schedulings.Commands;
using BarberSaaS.Application.Schedulings.Queries;
using BarberSaaS.Application.Schedulings.DTOs;

namespace BarberSaaS.API.Controllers.Scheduling
{
    [Route("api/schedulings")]
    [ApiController]
    [Authorize]
    public class SchedulingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SchedulingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] DateTime? dateFrom,
            [FromQuery] DateTime? dateTo,
            [FromQuery] int? barberId,
            [FromQuery] string? status,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                // Cliente só vê os próprios agendamentos (sem filtro de filial — pode ter
                // agendado em qualquer barbearia); Barbeiro só vê a própria agenda, dentro da
                // própria filial; Admin usa os filtros livremente, mas sempre restrito à
                // própria filial — nunca enxerga agendamentos de outra barbearia.
                int? clientId = null;
                var effectiveBarberId = barberId;
                int? effectiveFilialId = null;

                if (User.IsInRole("Client"))
                {
                    clientId = this.GetCurrentUserId();
                    effectiveBarberId = null;
                }
                else if (User.IsInRole("Barber"))
                {
                    effectiveBarberId = this.GetCurrentUserId();
                    effectiveFilialId = this.GetCurrentFilialId();
                }
                else if (User.IsInRole("Admin"))
                {
                    effectiveFilialId = this.GetCurrentFilialId();
                }

                var result = await _mediator.Send(new GetSchedulingsQuery(dateFrom, dateTo, effectiveBarberId, status, clientId, effectiveFilialId, page, pageSize));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao listar agendamentos.", detalhe = ex.Message });
            }
        }

        // Precisa ser público: o cliente escolhe o horário antes de logar/se cadastrar.
        [AllowAnonymous]
        [HttpGet("availability")]
        public async Task<IActionResult> GetAvailability(
            [FromQuery] int barberId, [FromQuery] DateTime date, [FromQuery] int serviceOfferId)
        {
            try
            {
                var result = await _mediator.Send(new GetAvailableSlotsQuery(barberId, date, serviceOfferId));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao buscar horários disponíveis.", detalhe = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            try
            {
                var result = await _mediator.Send(new GetSchedulingByIdQuery(id));

                if (!PodeAcessar(result))
                {
                    return Forbid();
                }

                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao buscar agendamento.", detalhe = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SchedulingRequest request)
        {
            try
            {
                // Cliente só pode marcar para si mesmo (a filial vem do que ele escolheu no
                // mapa, validada dentro do handler); Barbeiro só pode se atribuir a própria
                // agenda, na própria filial; Admin monta livremente, mas sempre na própria
                // filial — nunca pode criar agendamento em nome de outra barbearia.
                if (User.IsInRole("Client"))
                {
                    request = request with { ClientId = this.GetCurrentUserId() };
                }
                else if (User.IsInRole("Barber"))
                {
                    request = request with { BarberId = this.GetCurrentUserId(), FilialId = this.GetCurrentFilialId() };
                }
                else if (User.IsInRole("Admin"))
                {
                    request = request with { FilialId = this.GetCurrentFilialId() };
                }

                var result = await _mediator.Send(new CreateSchedulingCommand(request));
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao criar agendamento.", detalhe = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] SchedulingRequest request)
        {
            try
            {
                var existente = await _mediator.Send(new GetSchedulingByIdQuery(id));
                if (!PodeAcessar(existente))
                {
                    return Forbid();
                }

                if (User.IsInRole("Client"))
                {
                    request = request with { ClientId = this.GetCurrentUserId() };
                }
                else if (User.IsInRole("Barber"))
                {
                    request = request with { BarberId = this.GetCurrentUserId(), FilialId = this.GetCurrentFilialId() };
                }
                else if (User.IsInRole("Admin"))
                {
                    request = request with { FilialId = this.GetCurrentFilialId() };
                }

                var result = await _mediator.Send(new UpdateSchedulingCommand(id, request));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao atualizar agendamento.", detalhe = ex.Message });
            }
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus([FromRoute] int id, [FromBody] UpdateSchedulingStatusRequest request)
        {
            try
            {
                var existente = await _mediator.Send(new GetSchedulingByIdQuery(id));
                if (!PodeAcessar(existente))
                {
                    return Forbid();
                }

                // Cliente só pode cancelar o próprio agendamento — não pode se
                // auto-confirmar ou marcar como concluído.
                if (User.IsInRole("Client") && request.Status != "Cancelled")
                {
                    return Forbid();
                }

                var result = await _mediator.Send(new UpdateSchedulingStatusCommand(id, request.Status));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao atualizar status.", detalhe = ex.Message });
            }
        }

        // Registrar pagamento é ação de quem atende no balcão — Cliente nunca
        // confirma o próprio pagamento.
        [Authorize(Roles = "Admin,Barber")]
        [HttpPatch("{id:int}/pagamento")]
        public async Task<IActionResult> RegisterPayment([FromRoute] int id, [FromBody] RegisterPaymentRequest request)
        {
            try
            {
                var existente = await _mediator.Send(new GetSchedulingByIdQuery(id));
                if (!PodeAcessar(existente))
                {
                    return Forbid();
                }

                var result = await _mediator.Send(new RegisterPaymentCommand(id, request.PaymentMethod));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao registrar pagamento.", detalhe = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            try
            {
                var existente = await _mediator.Send(new GetSchedulingByIdQuery(id));
                if (!PodeAcessar(existente))
                {
                    return Forbid();
                }

                await _mediator.Send(new DeleteSchedulingCommand(id));
                return NoContent();
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao excluir agendamento.", detalhe = ex.Message });
            }
        }

        private bool PodeAcessar(SchedulingResponse scheduling)
        {
            // Admin só acessa agendamentos da própria filial — antes qualquer Admin
            // acessava qualquer barbearia, o que quebra o isolamento multi-tenant.
            if (User.IsInRole("Admin")) return scheduling.FilialId == this.GetCurrentFilialId();
            if (User.IsInRole("Barber")) return scheduling.BarberId == this.GetCurrentUserId();
            if (User.IsInRole("Client")) return scheduling.ClientId == this.GetCurrentUserId();
            return false;
        }
    }
}
