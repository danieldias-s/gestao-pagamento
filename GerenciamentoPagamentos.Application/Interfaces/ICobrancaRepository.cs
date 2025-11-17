using GerenciamentoPagamentos.Domain.Entities;

namespace GerenciamentoPagamentos.Application.Interfaces
{
    public interface ICobrancaRepository
    {
        Task<Cobranca?> ObterPorIdAsync(int id);
        Task<IEnumerable<Cobranca>> ObterPorResponsavelAsync(int responsavelId);
        Task<int> ObterQuantidadePorResponsavelAsync(int responsavelId);
        Task<bool> SaveChangesAsync();
    }
}
