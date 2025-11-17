using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciamentoPagamentos.Domain.Entities
{
    public class PlanoDePagamento
    {
        protected PlanoDePagamento() { }

        public PlanoDePagamento(int responsavelFinanceiroId, int centroDeCustoId)
        {
            ResponsavelFinanceiroId = responsavelFinanceiroId;
            CentroDeCustoId = centroDeCustoId;
        }

        public int Id { get; private set; }

  
        public int ResponsavelFinanceiroId { get; private set; }
        public ResponsavelFinanceiro ResponsavelFinanceiro { get; private set; } = null!;


        public int CentroDeCustoId { get; private set; }
        public CentroDeCusto CentroDeCusto { get; private set; } = null!;


        private readonly List<Cobranca> _cobrancas = new();
        public IReadOnlyCollection<Cobranca> Cobrancas => _cobrancas;

 
        public decimal ValorTotal => _cobrancas.Sum(c => c.Valor);

        public Cobranca AdicionarCobranca(decimal valor, DateTime dataVencimento, Enums.MetodoPagamento metodoPagamento)
        {
            if (valor <= 0)
                throw new ArgumentOutOfRangeException(nameof(valor), "Valor da cobrança deve ser maior que zero.");

            var cobranca = new Cobranca(this.Id, valor, dataVencimento, metodoPagamento);
            _cobrancas.Add(cobranca);
            return cobranca;
        }
    }
}
