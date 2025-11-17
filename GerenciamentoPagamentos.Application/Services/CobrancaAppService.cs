using GerenciamentoPagamentos.Application.Dtos;
using GerenciamentoPagamentos.Application.Interfaces;
using GerenciamentoPagamentos.Domain.Entities;
using GerenciamentoPagamentos.Domain.Enums;

namespace GerenciamentoPagamentos.Application.Services
{
    public class CobrancaAppService
    {
        private readonly ICobrancaRepository _cobrancaRepository;
        private readonly IPagamentoRepository _pagamentoRepository;

        public CobrancaAppService(
            ICobrancaRepository cobrancaRepository,
            IPagamentoRepository pagamentoRepository)
        {
            _cobrancaRepository = cobrancaRepository;
            _pagamentoRepository = pagamentoRepository;
        }



        public async Task RegistrarPagamentoAsync(int cobrancaId, RegistrarPagamentoDto dto)
        {
            var cobranca = await _cobrancaRepository.ObterPorIdAsync(cobrancaId);
            if (cobranca is null)
                throw new InvalidOperationException("Cobrança não encontrada.");

            var pagamento = cobranca.RegistrarPagamento(dto.ValorPago, dto.DataPagamento);

            await _pagamentoRepository.AdicionarAsync(pagamento);
            await _cobrancaRepository.SaveChangesAsync();
            await _pagamentoRepository.SaveChangesAsync();
        }



        public async Task<CobrancaResponseDto?> ObterPorIdAsync(int id)
        {
            var cobranca = await _cobrancaRepository.ObterPorIdAsync(id);
            if (cobranca is null) return null;

            return MapearCobranca(cobranca, DateTime.UtcNow);
        }



        public async Task<IEnumerable<CobrancaResponseDto>> ObterPorResponsavelAsync(int responsavelId)
        {
            var cobrancas = await _cobrancaRepository.ObterPorResponsavelAsync(responsavelId);
            var agora = DateTime.UtcNow;

            return cobrancas.Select(c => MapearCobranca(c, agora));
        }



        public Task<int> ObterQuantidadePorResponsavelAsync(int responsavelId)
        {
            return _cobrancaRepository.ObterQuantidadePorResponsavelAsync(responsavelId);
        }



        private static CobrancaResponseDto MapearCobranca(Cobranca c, DateTime agora)
        {
            return new CobrancaResponseDto
            {
                Id = c.Id,
                PlanoDePagamentoId = c.PlanoDePagamentoId,
                Valor = c.Valor,
                DataVencimento = c.DataVencimento,
                MetodoPagamento = c.MetodoPagamento,
                Status = c.Status,
                CodigoPagamento = c.CodigoPagamento,
                EstaVencida = c.EstaVencida(agora),

               
                CanceledAt = c.CanceledAt,
                CancelReason = c.CancelReason,
                CanceledBy = c.CanceledBy
            };
        }

        public async Task CancelarAsync(int cobrancaId, CancelarCobrancaDto dto)
        {
            var cobranca = await _cobrancaRepository.ObterPorIdAsync(cobrancaId);
            if (cobranca is null)
                throw new InvalidOperationException("Cobrança não encontrada.");

            if (cobranca.Status == StatusCobranca.Paga)
                throw new InvalidOperationException("Não é possível cancelar uma cobrança já paga.");

            if (cobranca.Status == StatusCobranca.Cancelada)
                throw new InvalidOperationException("Cobrança já está cancelada.");

            cobranca.Cancelar(); 

         
            await _cobrancaRepository.SaveChangesAsync();
        }

    }
}
