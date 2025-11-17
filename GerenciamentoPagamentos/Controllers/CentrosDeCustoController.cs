using GerenciamentoPagamentos.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace GerenciamentoPagamentos.Controllers
{
    [ApiController]
    [Route("centros-de-custo")]
    public class CentrosDeCustoController : ControllerBase
    {
        private readonly CentroDeCustoAppService _centroService;

        public CentrosDeCustoController(CentroDeCustoAppService centroService)
        {
            _centroService = centroService;
        }

        public class CriarCentroDeCustoRequest
        {
            public string Nome { get; set; } = string.Empty;
        }

       
        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] CriarCentroDeCustoRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Nome))
                return BadRequest("Nome é obrigatório.");
            var nomeUpper = request.Nome.ToUpperInvariant();

            var id = await _centroService.CriarAsync(nomeUpper);
            return CreatedAtAction(nameof(Listar), new { id }, new { id, request.Nome });
        }

        
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var itens = await _centroService.ListarAsync();
            return Ok(itens.Select(c => new
            {
                c.Id,
                c.Nome
            }));
        }
    }
}
