using GerenciamentoPagamentos.Application.Interfaces;
using GerenciamentoPagamentos.Domain.Entities;
using GerenciamentoPagamentos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoPagamentos.Infrastructure.Repositories
{
    public class ResponsavelRepository : IResponsavelRepository
    {
        private readonly PagamentosDbContext _context;

        public ResponsavelRepository(PagamentosDbContext context)
        {
            _context = context;
        }

        public async Task<ResponsavelFinanceiro?> ObterPorIdAsync(int id)
        {
            return await _context.ResponsaveisFinanceiros
                .Include(r => r.Planos)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task AdicionarAsync(ResponsavelFinanceiro responsavel)
        {
            await _context.ResponsaveisFinanceiros.AddAsync(responsavel);
        }
        public async Task<List<ResponsavelFinanceiro>> ListarAsync()
        {
            return await _context.ResponsaveisFinanceiros
                .OrderBy(r => r.Nome)
                .ToListAsync();
        }


        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
