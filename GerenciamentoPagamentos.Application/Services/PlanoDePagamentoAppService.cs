using GerenciamentoPagamentos.Application.Dtos;
using GerenciamentoPagamentos.Application.Interfaces;
using GerenciamentoPagamentos.Domain.Entities;

namespace GerenciamentoPagamentos.Application.Services
{
    public class PlanoDePagamentoAppService
    {
        private readonly IResponsavelRepository _responsavelRepository;
        private readonly ICentroDeCustoRepository _centroDeCustoRepository;
        private readonly IPlanoDePagamentoRepository _planoDePagamentoRepository;

        public PlanoDePagamentoAppService(
            IResponsavelRepository responsavelRepository,
            ICentroDeCustoRepository centroDeCustoRepository,
            IPlanoDePagamentoRepository planoDePagamentoRepository)
        {
            _responsavelRepository = responsavelRepository;
            _centroDeCustoRepository = centroDeCustoRepository;
            _planoDePagamentoRepository = planoDePagamentoRepository;
        }

      

        public async Task<PlanoDePagamentoResponseDto> CriarAsync(CriarPlanoDePagamentoDto dto)
        {
           
            var responsavel = await _responsavelRepository.ObterPorIdAsync(dto.ResponsavelId);
            if (responsavel is null)
                throw new InvalidOperationException("Responsável financeiro não encontrado.");

            
            var centro = await _centroDeCustoRepository.ObterPorIdAsync(dto.CentroDeCustoId);
            if (centro is null)
                throw new InvalidOperationException("Centro de custo não encontrado.");

    
            var plano = new PlanoDePagamento(dto.ResponsavelId, dto.CentroDeCustoId);

           
            foreach (var c in dto.Cobrancas)
            {
                plano.AdicionarCobranca(c.Valor, c.DataVencimento, c.MetodoPagamento);
            }

            await _planoDePagamentoRepository.AdicionarAsync(plano);
            await _planoDePagamentoRepository.SaveChangesAsync();

         
            return MapearPlanoParaDto(plano, centro.Nome);
        }

      

        public async Task<PlanoDePagamentoResponseDto?> ObterPorIdAsync(int id)
        {
            var plano = await _planoDePagamentoRepository.ObterPorIdAsync(id);
            if (plano is null) return null;

         
            var centro = await _centroDeCustoRepository.ObterPorIdAsync(plano.CentroDeCustoId);
            var nomeCentroDeCusto = centro?.Nome ?? "Centro de Custo Desconhecido";

       
            return MapearPlanoParaDto(plano, nomeCentroDeCusto);
        }

     

        public async Task<decimal?> ObterTotalAsync(int id)
        {
            var plano = await _planoDePagamentoRepository.ObterPorIdAsync(id);
            if (plano is null) return null;

            return plano.ValorTotal;
        }

    

        public async Task<IEnumerable<PlanoDePagamentoResponseDto>> ObterPorResponsavelAsync(int responsavelId)
        {
            var planos = await _planoDePagamentoRepository.ObterPorResponsavelAsync(responsavelId);

           
            var centroDeCustoIds = planos.Select(p => p.CentroDeCustoId).Distinct().ToList();

       

            var dtos = new List<PlanoDePagamentoResponseDto>();
            foreach (var plano in planos)
            {
                var centro = await _centroDeCustoRepository.ObterPorIdAsync(plano.CentroDeCustoId);
                var nomeCentroDeCusto = centro?.Nome ?? "Centro de Custo Desconhecido";

                dtos.Add(MapearPlanoParaDto(plano, nomeCentroDeCusto));
            }

            return dtos;
        }

        private PlanoDePagamentoResponseDto MapearPlanoParaDto(PlanoDePagamento plano, string nomeCentroDeCusto)
        {
            return new PlanoDePagamentoResponseDto
            {
                Id = plano.Id,
                ResponsavelId = plano.ResponsavelFinanceiroId,
                CentroDeCustoId = plano.CentroDeCustoId,
                NomeCentroDeCusto = nomeCentroDeCusto, 
                ValorTotal = plano.ValorTotal,
                QuantidadeCobrancas = plano.Cobrancas.Count(),
                Cobrancas = plano.Cobrancas.Select(c => new CobrancaResponseDto
                {
                    Id = c.Id,
                    PlanoDePagamentoId = c.PlanoDePagamentoId,
                    Valor = c.Valor,
                    DataVencimento = c.DataVencimento,
                    MetodoPagamento = c.MetodoPagamento,
                    Status = c.Status,
                    CodigoPagamento = c.CodigoPagamento,
                    EstaVencida = c.EstaVencida(DateTime.UtcNow)
                }).ToList()
            };
        }
    }
}
