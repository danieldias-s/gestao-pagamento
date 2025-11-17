using GerenciamentoPagamentos.Domain.Enums;

namespace GerenciamentoPagamentos.Application.Dtos
{
    public class CobrancaResponseDto
    {
        public int Id { get; set; }
        public int PlanoDePagamentoId { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataVencimento { get; set; }
        public MetodoPagamento MetodoPagamento { get; set; }
        public StatusCobranca Status { get; set; }
        public string CodigoPagamento { get; set; } = string.Empty;
        public bool EstaVencida { get; set; }

     
        public DateTime? CanceledAt { get; set; }
        public string? CancelReason { get; set; }
        public string? CanceledBy { get; set; }
    }
}
