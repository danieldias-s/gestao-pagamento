using GerenciamentoPagamentos.Application.Dtos;
using GerenciamentoPagamentos.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace GerenciamentoPagamentos.Controllers
{
    [ApiController]
    [Route("planos-de-pagamento")]
    public class PlanosDePagamentoController : ControllerBase
    {
        private readonly PlanoDePagamentoAppService _planoService;

        public PlanosDePagamentoController(PlanoDePagamentoAppService planoService)
        {
            _planoService = planoService;
        }

       
        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] CriarPlanoDePagamentoDto dto)
        {
            try
            {
                var plano = await _planoService.CriarAsync(dto);
                return CreatedAtAction(nameof(ObterPorId), new { id = plano.Id }, plano);
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException?.Message;
                return BadRequest(new
                {
                    erro = ex.Message,
                    innerError = inner
                });
            }

        }

        
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var plano = await _planoService.ObterPorIdAsync(id);
            if (plano is null)
                return NotFound();

            return Ok(plano);
        }

        
        [HttpGet("{id:int}/total")]
        public async Task<IActionResult> ObterTotal(int id)
        {
            var total = await _planoService.ObterTotalAsync(id);
            if (total is null) return NotFound();

            return Ok(total);
        }

        
        [HttpGet("/responsaveis/{responsavelId:int}/planos-de-pagamento")]
        public async Task<IActionResult> ObterPorResponsavel(int responsavelId)
        {
            var planos = await _planoService.ObterPorResponsavelAsync(responsavelId);
            return Ok(planos);
        }
    }
}
