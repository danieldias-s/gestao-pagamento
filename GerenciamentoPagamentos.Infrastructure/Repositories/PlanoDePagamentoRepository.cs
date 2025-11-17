using GerenciamentoPagamentos.Application.Interfaces;
using GerenciamentoPagamentos.Domain.Entities;
using GerenciamentoPagamentos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoPagamentos.Infrastructure.Repositories
{
    public class PlanoDePagamentoRepository : IPlanoDePagamentoRepository
    {
        private readonly PagamentosDbContext _context;

        public PlanoDePagamentoRepository(PagamentosDbContext context)
        {
            _context = context;
        }

        public async Task<PlanoDePagamento?> ObterPorIdAsync(int id)
        {
            return await _context.PlanosDePagamento
                .Include(p => p.Cobrancas)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<PlanoDePagamento>> ObterPorResponsavelAsync(int responsavelId)
        {
            return await _context.PlanosDePagamento
                    .Include(p => p.Cobrancas)
                .Where(p => p.ResponsavelFinanceiroId == responsavelId)
                .ToListAsync();
        }

        public async Task AdicionarAsync(PlanoDePagamento plano)
        {
            await _context.PlanosDePagamento.AddAsync(plano);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
