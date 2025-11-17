namespace GerenciamentoPagamentos.Application.Dtos
{
    public class CriarPlanoDePagamentoDto
    {
        public int ResponsavelId { get; set; }
        public int CentroDeCustoId { get; set; }

    
        public List<CriarCobrancaDto> Cobrancas { get; set; } = new();
    }
}
