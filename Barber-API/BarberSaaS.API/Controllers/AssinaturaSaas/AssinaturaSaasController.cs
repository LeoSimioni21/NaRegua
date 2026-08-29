using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using BarberSaaS.API.Extensions;
using BarberSaaS.Application;
using BarberSaaS.Application.AssinaturasFiliais.Commands;
using BarberSaaS.Application.AssinaturasFiliais.DTOs;
using BarberSaaS.Application.AssinaturasFiliais.Queries;

namespace BarberSaaS.API.Controllers.AssinaturaSaas
{
    // Assinatura da FILIAL com o SasBarber (Plano Completo/Básico) — sempre escopada pela
    // filial do Admin autenticado, nunca aceita filialId no corpo/rota.
    [Route("api/assinatura-saas")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AssinaturaSaasController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AssinaturaSaasController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // Lista os planos disponíveis pra montar a tela de troca de plano — também usado
        // (anônimo) no formulário de cadastro de barbearia, antes de existir login.
        [AllowAnonymous]
        [HttpGet("planos")]
        public async Task<IActionResult> GetPlanos()
        {
            var planos = await _mediator.Send(new GetPlanosSaasQuery());
            return Ok(planos);
        }

        [HttpGet("minha")]
        public async Task<IActionResult> GetMinha()
        {
            var filialId = this.GetCurrentFilialId();
            if (filialId == null)
            {
                return BadRequest(new { mensagem = "Conta sem filial associada." });
            }

            try
            {
                var result = await _mediator.Send(new GetMinhaAssinaturaSaasQuery(filialId.Value));
                return result == null ? NotFound(new { mensagem = "Sua barbearia ainda não tem uma assinatura." }) : Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao buscar assinatura.", detalhe = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Assinar([FromBody] AssinarPlanoRequest request)
        {
            var filialId = this.GetCurrentFilialId();
            if (filialId == null)
            {
                return BadRequest(new { mensagem = "Conta sem filial associada." });
            }

            try
            {
                var command = new AssinarPlanoSaasCommand(filialId.Value, this.GetCurrentUserId(), this.GetCurrentEmail(), request);
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao processar a assinatura.", detalhe = ex.Message });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> Cancelar()
        {
            var filialId = this.GetCurrentFilialId();
            if (filialId == null)
            {
                return BadRequest(new { mensagem = "Conta sem filial associada." });
            }

            try
            {
                await _mediator.Send(new CancelarAssinaturaSaasCommand(filialId.Value));
                return Ok(new { mensagem = "Assinatura cancelada." });
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao cancelar a assinatura.", detalhe = ex.Message });
            }
        }
    }
}
