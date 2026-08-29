using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using BarberSaaS.Application;
using BarberSaaS.Application.WorkSchedules.Commands;
using BarberSaaS.Application.WorkSchedules.Queries;
using BarberSaaS.Application.WorkSchedules.DTOs;
using BarberSaaS.API.Extensions;

namespace BarberSaaS.API.Controllers.WorkSchedule
{
    // Ajuste de expediente semanal e folgas por profissional — só o Admin da filial mexe
    // aqui; o próprio Barber não edita sua própria grade pelo app hoje.
    [Route("api/barbers/{barberId:int}/workschedule")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class WorkScheduleController : ControllerBase
    {
        private readonly IMediator _mediator;

        public WorkScheduleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromRoute] int barberId)
        {
            try
            {
                var filialId = this.GetCurrentFilialId() ?? 0;
                var result = await _mediator.Send(new GetWorkScheduleQuery(barberId, filialId));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao buscar horário do profissional.", detalhe = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromRoute] int barberId, [FromBody] UpdateWorkScheduleRequest request)
        {
            try
            {
                var filialId = this.GetCurrentFilialId() ?? 0;
                var result = await _mediator.Send(new UpdateWorkScheduleCommand(barberId, filialId, request));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao atualizar horário do profissional.", detalhe = ex.Message });
            }
        }

        [HttpPost("folgas")]
        public async Task<IActionResult> AddFolga([FromRoute] int barberId, [FromBody] AddFolgaRequest request)
        {
            try
            {
                var filialId = this.GetCurrentFilialId() ?? 0;
                var result = await _mediator.Send(new AddFolgaCommand(barberId, filialId, request));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao lançar folga.", detalhe = ex.Message });
            }
        }

        [HttpDelete("folgas/{folgaId:int}")]
        public async Task<IActionResult> RemoveFolga([FromRoute] int barberId, [FromRoute] int folgaId)
        {
            try
            {
                var filialId = this.GetCurrentFilialId() ?? 0;
                await _mediator.Send(new RemoveFolgaCommand(folgaId, filialId));
                return NoContent();
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao remover folga.", detalhe = ex.Message });
            }
        }
    }
}
