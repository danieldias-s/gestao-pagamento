namespace GerenciamentoPagamentos.Application.Dtos
{
    public class PlanoDePagamentoResponseDto
    {
        public int Id { get; set; }
        public int ResponsavelId { get; set; }
        public int CentroDeCustoId { get; set; }
        public string NomeCentroDeCusto { get; set; }
        public decimal ValorTotal { get; set; }
        public int QuantidadeCobrancas { get; set; }

        public List<CobrancaResponseDto> Cobrancas { get; set; } = new();
    }
}
