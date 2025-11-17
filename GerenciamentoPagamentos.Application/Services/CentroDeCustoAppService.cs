using GerenciamentoPagamentos.Application.Interfaces;
using GerenciamentoPagamentos.Domain.Entities;

namespace GerenciamentoPagamentos.Application.Services
{
    public class CentroDeCustoAppService
    {
        private readonly ICentroDeCustoRepository _centroDeCustoRepository;

        public CentroDeCustoAppService(ICentroDeCustoRepository centroDeCustoRepository)
        {
            _centroDeCustoRepository = centroDeCustoRepository;
        }

        public async Task<int> CriarAsync(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome é obrigatório.", nameof(nome));

            var centro = new CentroDeCusto(nome);
            await _centroDeCustoRepository.AdicionarAsync(centro);
            await _centroDeCustoRepository.SaveChangesAsync();

            return centro.Id;
        }

        public async Task<IEnumerable<CentroDeCusto>> ListarAsync()
        {
            return await _centroDeCustoRepository.ListarAsync();
        }
    }
}
