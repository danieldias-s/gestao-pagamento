using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciamentoPagamentos.Application.Dtos
{
    public record CancelarCobrancaDto(string Reason, string CanceledBy);

}
