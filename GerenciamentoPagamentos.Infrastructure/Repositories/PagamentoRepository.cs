using GerenciamentoPagamentos.Application.Interfaces;
using GerenciamentoPagamentos.Domain.Entities;
using GerenciamentoPagamentos.Infrastructure.Data;

namespace GerenciamentoPagamentos.Infrastructure.Repositories
{
    public class PagamentoRepository : IPagamentoRepository
    {
        private readonly PagamentosDbContext _context;

        public PagamentoRepository(PagamentosDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Pagamento pagamento)
        {
            await _context.Pagamentos.AddAsync(pagamento);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
