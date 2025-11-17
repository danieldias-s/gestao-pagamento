using GerenciamentoPagamentos.Application.Interfaces;
using GerenciamentoPagamentos.Domain.Entities;
using GerenciamentoPagamentos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoPagamentos.Infrastructure.Repositories
{
    public class CentroDeCustoRepository : ICentroDeCustoRepository
    {
        private readonly PagamentosDbContext _context;

        public CentroDeCustoRepository(PagamentosDbContext context)
        {
            _context = context;
        }

        public async Task<CentroDeCusto?> ObterPorIdAsync(int id)
        {
            return await _context.CentrosDeCusto.FindAsync(id);
        }

        public async Task<IEnumerable<CentroDeCusto>> ListarAsync()
        {
            return await _context.CentrosDeCusto.ToListAsync();
        }

        public async Task AdicionarAsync(CentroDeCusto centro)
        {
            await _context.CentrosDeCusto.AddAsync(centro);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
