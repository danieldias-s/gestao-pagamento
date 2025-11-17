using GerenciamentoPagamentos.Domain.Entities;

namespace GerenciamentoPagamentos.Application.Interfaces
{
    public interface IResponsavelRepository
    {
        Task<ResponsavelFinanceiro?> ObterPorIdAsync(int id);
        Task AdicionarAsync(ResponsavelFinanceiro responsavel);
        Task<List<ResponsavelFinanceiro>> ListarAsync();
   
        Task<bool> SaveChangesAsync();
    }
}
