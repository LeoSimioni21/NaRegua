using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using System;
using System.Threading.Tasks;
using BarberSaaS.API.Extensions;
using BarberSaaS.Application;
using BarberSaaS.Application.Users.Commands.User;
using BarberSaaS.Application.Users.Queries.User;
using BarberSaaS.Application.Users.DTOs.User;

namespace BarberSaaS.API.Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // Cadastro/"Solicitar acesso" precisa ficar público (usuário ainda não tem token).
        // NUNCA confiar no "Role"/"FilialId" vindos do corpo: quem chama anônimo só pode
        // virar Client; um Admin autenticado só pode criar Barber (na própria filial) ou
        // Client por aqui. Admin só nasce via POST /api/filiais/registrar.
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
        {
            try
            {
                CreateUserRequest safeRequest;

                if (!(User.Identity?.IsAuthenticated ?? false))
                {
                    safeRequest = request with { Role = "Client", FilialId = null };
                }
                else if (User.IsInRole("Admin"))
                {
                    var role = BarberSaaS.Application.Users.RoleNormalizer.Normalize(request.Role);
                    if (role != "Barber" && role != "Client")
                    {
                        return BadRequest(new { mensagem = "Admin só pode cadastrar Barbeiros ou Clientes por aqui." });
                    }

                    safeRequest = request with
                    {
                        Role = role,
                        FilialId = role == "Barber" ? this.GetCurrentFilialId() : null,
                    };
                }
                else
                {
                    return Forbid();
                }

                var result = await _mediator.Send(new CreateUserCommand(safeRequest));
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (BusinessException ex)
            {

                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Ocorreu um erro interno inesperado no servidor.", detalhe = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            if (!User.IsInRole("Admin") && this.GetCurrentUserId() != id)
            {
                return Forbid();
            }

            try
            {
                var requestDto = new GetUserByIdRequest(id);

                var query = new GetUserByIdQuery(requestDto, this.GetCurrentUserId(), this.GetCurrentFilialId());

                var result = await _mediator.Send(query);

                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao buscar usuário.", detalhe = ex.Message });
            }
        }

        // Só Admin e Barbeiro podem listar/enumerar usuários (ex: para escolher
        // cliente/profissional ao criar um agendamento). Cliente nunca vê essa lista.
        [Authorize(Roles = "Admin,Barber")]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? role)
        {
            try
            {
                // Barbeiros são sempre escopados pela filial de quem chama — Admin de uma
                // barbearia não pode listar profissionais de outra. Client continua global
                // por design (não pertence a filial nenhuma).
                var filialId = string.Equals(role, "Barber", StringComparison.OrdinalIgnoreCase)
                    ? this.GetCurrentFilialId()
                    : null;
                var result = await _mediator.Send(new GetUsersByRoleQuery(role, filialId));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao listar usuários.", detalhe = ex.Message });
            }
        }

        // Admin edita qualquer usuário; qualquer outra pessoa só edita a própria conta
        // (o próprio UpdateUserRequest não tem Role/FilialId, então não dá pra se
        // auto-promover por aqui — só Nome/Email/Cpf/Celular/Cep).
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateUserRequest request)
        {
            if (!User.IsInRole("Admin") && this.GetCurrentUserId() != id)
            {
                return Forbid();
            }

            try
            {
                var result = await _mediator.Send(new UpdateUserCommand(id, request, this.GetCurrentUserId(), this.GetCurrentFilialId()));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao atualizar usuário.", detalhe = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            try
            {
                await _mediator.Send(new DeleteUserCommand(id, this.GetCurrentFilialId()));
                return NoContent();
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao excluir usuário.", detalhe = ex.Message });
            }
        }

        [HttpPut("{id:int}/senha")]
        public async Task<IActionResult> ChangePassword([FromRoute] int id, [FromBody] ChangePasswordRequest request)
        {
            if (!User.IsInRole("Admin") && this.GetCurrentUserId() != id)
            {
                return Forbid();
            }

            try
            {
                await _mediator.Send(new ChangePasswordCommand(id, request, this.GetCurrentUserId(), this.GetCurrentFilialId()));
                return Ok(new { mensagem = "Senha alterada com sucesso." });
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao alterar senha.", detalhe = ex.Message });
            }
        }
    }
}