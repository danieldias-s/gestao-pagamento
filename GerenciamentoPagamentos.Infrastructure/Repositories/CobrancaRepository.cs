using GerenciamentoPagamentos.Application.Interfaces;
using GerenciamentoPagamentos.Domain.Entities;
using GerenciamentoPagamentos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoPagamentos.Infrastructure.Repositories
{
    public class CobrancaRepository : ICobrancaRepository
    {
        private readonly PagamentosDbContext _context;

        public CobrancaRepository(PagamentosDbContext context)
        {
            _context = context;
        }

        public async Task<Cobranca?> ObterPorIdAsync(int id)
        {
            return await _context.Cobrancas
                .Include(c => c.Pagamentos)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Cobranca>> ObterPorResponsavelAsync(int responsavelId)
        {
            return await _context.Cobrancas
                .Include(c => c.PlanoDePagamento)
                .Where(c => c.PlanoDePagamento!.ResponsavelFinanceiroId == responsavelId)
                .ToListAsync();
        }

        public async Task<int> ObterQuantidadePorResponsavelAsync(int responsavelId)
        {
            return await _context.Cobrancas
                .CountAsync(c => c.PlanoDePagamento!.ResponsavelFinanceiroId == responsavelId);
        }

        public Task<bool> SaveChangesAsync()
        {
            return Task.FromResult(_context.SaveChanges() > 0);
        }
    }
}
