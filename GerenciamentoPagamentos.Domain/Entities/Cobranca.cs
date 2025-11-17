using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using GerenciamentoPagamentos.Domain.Enums;

namespace GerenciamentoPagamentos.Domain.Entities
{
    public class Cobranca
    {
        protected Cobranca() { }

        public Cobranca(int planoDePagamentoId, decimal valor, DateTime dataVencimento, MetodoPagamento metodoPagamento)
        {
            if (valor <= 0)
                throw new ArgumentOutOfRangeException(nameof(valor), "Valor da cobrança deve ser maior que zero.");

            PlanoDePagamentoId = planoDePagamentoId;
            Valor = valor;
            DataVencimento = dataVencimento.Date;
            MetodoPagamento = metodoPagamento;

            Status = StatusCobranca.Emitida;
            CodigoPagamento = GerarCodigoPagamento(metodoPagamento);
        }

        public int Id { get; private set; }

        public int PlanoDePagamentoId { get; private set; }
        public PlanoDePagamento PlanoDePagamento { get; private set; } = null!;

        public decimal Valor { get; private set; }
        public DateTime DataVencimento { get; private set; }

        public MetodoPagamento MetodoPagamento { get; private set; }
        public StatusCobranca Status { get; private set; }

        public string CodigoPagamento { get; private set; } = null!;

        private readonly List<Pagamento> _pagamentos = new();
        public IReadOnlyCollection<Pagamento> Pagamentos => _pagamentos;

       
        public DateTime? CanceledAt { get; private set; }
        public string? CancelReason { get; private set; }
        public string? CanceledBy { get; private set; }

        
        public byte[]? RowVersion { get; private set; }

        public bool EstaVencida(DateTime dataReferencia)
        {
            return dataReferencia.Date > DataVencimento.Date
                   && Status != StatusCobranca.Paga
                   && Status != StatusCobranca.Cancelada;
        }

        
        public Pagamento RegistrarPagamento(decimal valorPago, DateTime dataPagamento)
        {
            if (Status == StatusCobranca.Cancelada)
                throw new InvalidOperationException("Não é permitido registrar pagamento em cobrança cancelada.");

            if (Status == StatusCobranca.Paga)
                throw new InvalidOperationException("Cobrança já está paga.");

           
            if (valorPago < Valor)
                throw new InvalidOperationException("Pagamento parcial não permitido neste cenário.");

            var pagamento = new Pagamento(Id, valorPago, dataPagamento);
            _pagamentos.Add(pagamento);

            Status = StatusCobranca.Paga;
            return pagamento;
        }

       
        public void Cancelar() => Cancelar(null, null);

        
        public void Cancelar(string? reason = null, string? canceledBy = null)
        {
            if (Status == StatusCobranca.Paga)
                throw new InvalidOperationException("Não é possível cancelar uma cobrança já paga.");

         
            if (Status == StatusCobranca.Cancelada)
                return;

            Status = StatusCobranca.Cancelada;
            CanceledAt = DateTime.UtcNow;
            CancelReason = string.IsNullOrWhiteSpace(reason) ? null : reason;
            CanceledBy = string.IsNullOrWhiteSpace(canceledBy) ? null : canceledBy;
        }

       

        private string GerarCodigoPagamento(MetodoPagamento metodo)
        {
            return metodo switch
            {
                MetodoPagamento.Boleto => GerarLinhaDigitavelFake(),
                MetodoPagamento.Pix => $"PIX-{Guid.NewGuid():N}",
                _ => throw new ArgumentOutOfRangeException(nameof(metodo), metodo, null)
            };
        }

        private static string GerarLinhaDigitavelFake()
        {
            
            var random = new Random();
            var partes = new[]
            {
                random.Next(10000, 99999).ToString(),
                random.Next(10000, 99999).ToString(),
                random.Next(10000, 99999).ToString(),
                random.Next(10000, 99999).ToString()
            };
            return string.Join(" ", partes);
        }
    }
}
