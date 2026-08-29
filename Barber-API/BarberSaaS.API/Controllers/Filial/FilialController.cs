using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using BarberSaaS.Application;
using BarberSaaS.Application.Filiais.Commands;
using BarberSaaS.Application.Filiais.Queries;
using BarberSaaS.Application.Filiais.DTOs;
using BarberSaaS.API.Extensions;

namespace BarberSaaS.API.Controllers.Filial
{
    [Route("api/filiais")]
    [ApiController]
    [Authorize]
    public class FilialController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FilialController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // Lista enxuta de todas as barbearias ativas — alimenta os pins do mapa público.
        [AllowAnonymous]
        [HttpGet("mapa")]
        public async Task<IActionResult> GetMapa()
        {
            try
            {
                var result = await _mediator.Send(new GetFiliaisMapaQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao listar barbearias.", detalhe = ex.Message });
            }
        }

        // Detalhe público de uma barbearia (serviços + barbeiros) — tela de agendamento do cliente.
        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            try
            {
                var result = await _mediator.Send(new GetFilialByIdQuery(id));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao buscar barbearia.", detalhe = ex.Message });
            }
        }

        // Cadastro público de uma nova barbearia — cria a Filial + seu Admin dono.
        [AllowAnonymous]
        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] RegistrarFilialRequest request)
        {
            try
            {
                var result = await _mediator.Send(new RegistrarFilialCommand(request));
                return CreatedAtAction(nameof(GetById), new { id = result.FilialId }, result);
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao cadastrar barbearia.", detalhe = ex.Message });
            }
        }

        // Rastro de interação pública com a barbearia (visualização do detalhe, clique
        // pra agendar externo) — alimenta o painel de visibilidade. Precisa ser público:
        // quem visualiza/clica ainda não tem token nenhum.
        [AllowAnonymous]
        [HttpPost("{id:int}/eventos")]
        public async Task<IActionResult> RegistrarEvento([FromRoute] int id, [FromBody] RegistrarEventoRequest request)
        {
            try
            {
                await _mediator.Send(new RegistrarEventoFilialCommand(id, request.TipoEvento));
                return NoContent();
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao registrar evento.", detalhe = ex.Message });
            }
        }

        // "Quanta gente o marketplace trouxe pra você" — é o que o Plano Básico (Externa)
        // enxerga em vez de agenda/dashboard completo.
        [Authorize(Roles = "Admin")]
        [HttpGet("minha/visibilidade")]
        public async Task<IActionResult> GetMinhaVisibilidade()
        {
            var filialId = this.GetCurrentFilialId();
            if (filialId == null)
            {
                return Forbid();
            }

            try
            {
                var result = await _mediator.Send(new GetPainelVisibilidadeQuery(filialId.Value));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao buscar painel de visibilidade.", detalhe = ex.Message });
            }
        }

        // Todas as barbearias de que o Admin logado é dono — alimenta o seletor de filial.
        [Authorize(Roles = "Admin")]
        [HttpGet("minhas")]
        public async Task<IActionResult> GetMinhas()
        {
            try
            {
                var result = await _mediator.Send(new GetMinhasFiliaisQuery(this.GetCurrentUserId()));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao listar suas barbearias.", detalhe = ex.Message });
            }
        }

        // Admin já logado cadastra mais uma barbearia pra própria conta (rede de barbearias)
        // — mesmo fluxo de plano/pagamento do cadastro público, sem os campos de conta.
        [Authorize(Roles = "Admin")]
        [HttpPost("adicional")]
        public async Task<IActionResult> Adicionar([FromBody] AdicionarFilialRequest request)
        {
            try
            {
                var command = new AdicionarFilialCommand(this.GetCurrentUserId(), this.GetCurrentEmail(), request);
                var result = await _mediator.Send(command);
                return CreatedAtAction(nameof(GetById), new { id = result.FilialId }, result);
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao cadastrar barbearia.", detalhe = ex.Message });
            }
        }

        // Troca a filial ATIVA (a que aparece no dashboard/agenda/etc) reemitindo o token —
        // só entre barbearias das quais o próprio Admin é dono.
        [Authorize(Roles = "Admin")]
        [HttpPost("{id:int}/ativar")]
        public async Task<IActionResult> Ativar([FromRoute] int id)
        {
            try
            {
                var result = await _mediator.Send(new TrocarFilialAtivaCommand(this.GetCurrentUserId(), id));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao trocar de barbearia.", detalhe = ex.Message });
            }
        }

        // Só o próprio Admin dono da filial pode editá-la.
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] FilialRequest request)
        {
            if (this.GetCurrentFilialId() != id)
            {
                return Forbid();
            }

            try
            {
                var result = await _mediator.Send(new UpdateFilialCommand(id, request));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao atualizar barbearia.", detalhe = ex.Message });
            }
        }
    }
}
