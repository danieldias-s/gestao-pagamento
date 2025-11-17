using GerenciamentoPagamentos.Domain.Entities;

namespace GerenciamentoPagamentos.Application.Interfaces
{
    public interface ICentroDeCustoRepository
    {
        Task<CentroDeCusto?> ObterPorIdAsync(int id);
        Task<IEnumerable<CentroDeCusto>> ListarAsync();
        Task AdicionarAsync(CentroDeCusto centro);
        Task<bool> SaveChangesAsync();
    }
}
