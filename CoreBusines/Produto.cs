using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreBusines
{
    /// <summary>
    /// Classe produto que com exteds de Base
    /// </summary>
    public class Produto:Base
    {

        
        public string? NomeDoProduto { get; set; }
        public string? DiscricaoDoProduto { get; set; }
        public string? codigoDoProduto { get; set; }
        public decimal PrecoDoProduto { get; set; }
    }
}
