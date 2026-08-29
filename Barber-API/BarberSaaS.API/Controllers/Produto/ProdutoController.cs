using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using BarberSaaS.Application;
using BarberSaaS.Application.Produtos.Commands;
using BarberSaaS.Application.Produtos.Queries;
using BarberSaaS.Application.Produtos.DTOs;
using BarberSaaS.API.Extensions;

namespace BarberSaaS.API.Controllers.Produto
{
    [Route("api/produtos")]
    [ApiController]
    [Authorize]
    public class ProdutoController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProdutoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // Client não tem FilialId — vê os produtos de uma barbearia através de
        // FilialController.GetById (que já embute a lista pública), não por aqui.
        [Authorize(Roles = "Admin,Barber")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var filialId = this.GetCurrentFilialId() ?? 0;
                var result = await _mediator.Send(new GetProdutosQuery(filialId));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao listar produtos.", detalhe = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,Barber")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            try
            {
                var result = await _mediator.Send(new GetProdutoByIdQuery(id));
                if (result.FilialId != this.GetCurrentFilialId())
                {
                    return NotFound(new { mensagem = "Produto não encontrado na base de dados" });
                }
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao buscar produto.", detalhe = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProdutoRequest request)
        {
            try
            {
                var filialId = this.GetCurrentFilialId() ?? 0;
                var result = await _mediator.Send(new CreateProdutoCommand(filialId, request));
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao criar produto.", detalhe = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] ProdutoRequest request)
        {
            try
            {
                var filialId = this.GetCurrentFilialId() ?? 0;
                var result = await _mediator.Send(new UpdateProdutoCommand(id, filialId, request));
                return Ok(result);
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao atualizar produto.", detalhe = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            try
            {
                var filialId = this.GetCurrentFilialId() ?? 0;
                await _mediator.Send(new DeleteProdutoCommand(id, filialId));
                return NoContent();
            }
            catch (BusinessException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao excluir produto.", detalhe = ex.Message });
            }
        }
    }
}
