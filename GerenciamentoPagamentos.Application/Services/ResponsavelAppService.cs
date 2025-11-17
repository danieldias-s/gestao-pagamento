using GerenciamentoPagamentos.Application.Dtos;
using GerenciamentoPagamentos.Application.Interfaces;
using GerenciamentoPagamentos.Domain.Entities;

namespace GerenciamentoPagamentos.Application.Services
{
    public class ResponsavelAppService
    {
        private readonly IResponsavelRepository _responsavelRepository;

        public ResponsavelAppService(IResponsavelRepository responsavelRepository)
        {
            _responsavelRepository = responsavelRepository;
        }

     
        public async Task<int> CriarAsync(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome é obrigatório.", nameof(nome));

            var responsavel = new ResponsavelFinanceiro(nome);

            await _responsavelRepository.AdicionarAsync(responsavel);
            await _responsavelRepository.SaveChangesAsync();

            return responsavel.Id;
        }

        public async Task<List<ResponsavelDto>> ListarAsync()
        {
            var dados = await _responsavelRepository.ListarAsync();

            return dados.Select(r => new ResponsavelDto
            {
                Id = r.Id,
                Nome = r.Nome
            }).ToList();
        }
        public async Task<ResponsavelDto?> ObterPorIdAsync(int id)
        {
            var r = await _responsavelRepository.ObterPorIdAsync(id);

            if (r == null)
                return null;

            return new ResponsavelDto
            {
                Id = r.Id,
                Nome = r.Nome
            };
        }


    }
}
