using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciamentoPagamentos.Domain.Entities
{
    public class Pagamento
    {
        protected Pagamento() { }

        public Pagamento(int cobrancaId, decimal valorPago, DateTime dataPagamento)
        {
            if (valorPago <= 0)
                throw new ArgumentOutOfRangeException(nameof(valorPago), "Valor pago deve ser maior que zero.");

            CobrancaId = cobrancaId;
            ValorPago = valorPago;
            DataPagamento = dataPagamento;
        }

        public int Id { get; private set; }

        public int CobrancaId { get; private set; }
        public Cobranca Cobranca { get; private set; } = null!;

        public decimal ValorPago { get; private set; }
        public DateTime DataPagamento { get; private set; }
    }
}
