using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciamentoPagamentos.Domain.Entities
{
    public class CentroDeCusto
    {
       
        protected CentroDeCusto() { }

        public CentroDeCusto(string nome)
        {
            Nome = nome ?? throw new ArgumentNullException(nameof(nome));
        }

        public int Id { get; private set; }
        public string Nome { get; private set; } = null!;
    }
}
