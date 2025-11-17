using GerenciamentoPagamentos.Domain.Entities;

namespace GerenciamentoPagamentos.Application.Interfaces
{
    public interface IPagamentoRepository
    {
        Task AdicionarAsync(Pagamento pagamento);
        Task<bool> SaveChangesAsync();
    }
}
