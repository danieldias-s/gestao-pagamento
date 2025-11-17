using GerenciamentoPagamentos.Domain.Entities;

namespace GerenciamentoPagamentos.Application.Interfaces
{
    public interface IPlanoDePagamentoRepository
    {
        Task<PlanoDePagamento?> ObterPorIdAsync(int id);
        Task<IEnumerable<PlanoDePagamento>> ObterPorResponsavelAsync(int responsavelId);
        Task AdicionarAsync(PlanoDePagamento plano);
        Task<bool> SaveChangesAsync();
    }
}
