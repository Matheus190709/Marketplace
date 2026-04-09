using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace
{
    public class Endereco
    {
        public string Cidade { get; set; }
        public string Estado { get; set; }

        public decimal CalcularFrete()
        {
            if (Cidade.ToLower() == "votorantim")
                return 10;

            if (Estado.ToLower() == "sp")
                return 30;

            return 50;
        }
    }
}  
   
