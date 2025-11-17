using GerenciamentoPagamentos.Domain.Enums;

namespace GerenciamentoPagamentos.Application.Dtos
{
    public class CriarCobrancaDto
    {
        public decimal Valor { get; set; }
        public DateTime DataVencimento { get; set; }
        public MetodoPagamento MetodoPagamento { get; set; }
    }
}
