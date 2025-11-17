using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciamentoPagamentos.Domain.Entities
{
    public class ResponsavelFinanceiro
    {
       
        protected ResponsavelFinanceiro() { }

        public ResponsavelFinanceiro(string nome)
        {
            Nome = nome ?? throw new ArgumentNullException(nameof(nome));
        }

        public int Id { get; private set; }
        public string Nome { get; private set; } = null!;

       
        private readonly List<PlanoDePagamento> _planos = new();
        public IReadOnlyCollection<PlanoDePagamento> Planos => _planos;

        public void AdicionarPlano(PlanoDePagamento plano)
        {
            if (plano is null) throw new ArgumentNullException(nameof(plano));
            _planos.Add(plano);
        }
    }
}
