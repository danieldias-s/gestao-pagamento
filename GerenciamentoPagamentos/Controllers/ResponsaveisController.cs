using GerenciamentoPagamentos.Application.Dtos;
using GerenciamentoPagamentos.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace GerenciamentoPagamentos.Controllers
{
    [ApiController]
    [Route("responsaveis")]
    public class ResponsaveisController : ControllerBase
    {
        private readonly ResponsavelAppService _responsavelAppService;

        public ResponsaveisController(ResponsavelAppService responsavelAppService)
        {
            _responsavelAppService = responsavelAppService;
        }

        public class CriarResponsavelRequest
        {
            public string Nome { get; set; } = string.Empty;
        }

        
        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] CriarResponsavelRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Nome))
                return BadRequest("Nome é obrigatório.");

            var id = await _responsavelAppService.CriarAsync(request.Nome);

            return CreatedAtAction(nameof(ObterPorId), new { id }, new { id, request.Nome });
        }

        
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var responsavel = await _responsavelAppService.ObterPorIdAsync(id);

            if (responsavel == null)
                return NotFound();

            return Ok(responsavel);
        }

        
        [HttpGet]
        public async Task<ActionResult<List<ResponsavelDto>>> Listar()
        {
            var lista = await _responsavelAppService.ListarAsync();
            return Ok(lista);
        }
    }
}
