using GerenciamentoPagamentos.Application.Dtos;
using GerenciamentoPagamentos.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoPagamentos.Controllers
{
    [ApiController]
    [Route("cobrancas")]
    public class CobrancasController : ControllerBase
    {
        private readonly CobrancaAppService _cobrancaService;

        public CobrancasController(CobrancaAppService cobrancaService)
        {
            _cobrancaService = cobrancaService;
        }

        
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var cobranca = await _cobrancaService.ObterPorIdAsync(id);
            if (cobranca is null)
                return NotFound();

            return Ok(cobranca);
        }

        
        [HttpGet("/responsaveis/{responsavelId:int}/cobrancas")]
        public async Task<IActionResult> ObterPorResponsavel(int responsavelId)
        {
            var cobrancas = await _cobrancaService.ObterPorResponsavelAsync(responsavelId);
            return Ok(cobrancas);
        }

    
        [HttpGet("/responsaveis/{responsavelId:int}/cobrancas/quantidade")]
        public async Task<IActionResult> ObterQuantidadePorResponsavel(int responsavelId)
        {
            var quantidade = await _cobrancaService.ObterQuantidadePorResponsavelAsync(responsavelId);
            return Ok(new { quantidade });
        }

       
        [HttpPost("{id:int}/pagamentos")]
        public async Task<IActionResult> RegistrarPagamento(int id, [FromBody] RegistrarPagamentoDto dto)
        {
            if (dto is null)
                return BadRequest(new { erro = "Corpo da requisição obrigatório." });

            if (dto.ValorPago <= 0)
                return BadRequest(new { erro = "ValorPago deve ser maior que zero." });

            try
            {
                await _cobrancaService.RegistrarPagamentoAsync(id, dto);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = "Erro inesperado ao registrar pagamento.", detalhe = ex.Message });
            }
        }
     
        [HttpPost("{id:int}/cancelar")]
        public async Task<IActionResult> Cancelar(int id, [FromBody] CancelarCobrancaDto dto)
        {
            if (dto is null)
                return BadRequest(new { erro = "Corpo da requisição obrigatório." });

            if (string.IsNullOrWhiteSpace(dto.Reason))
                return BadRequest(new { erro = "Reason é obrigatório." });

            try
            {
                await _cobrancaService.CancelarAsync(id, dto);
                return NoContent(); 
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { erro = "Cobrança não encontrada." });
            }
            catch (InvalidOperationException ex)
            {
               
                return BadRequest(new { erro = ex.Message });
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(new { erro = "Concorrência detectada ao cancelar a cobrança. Tente novamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = "Erro inesperado ao cancelar cobrança.", detalhe = ex.Message });
            }
        }

    }

}
