using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace
{
    public class Cliente_Silver : Cliente
    {
        public Cliente_Silver ( string email, string password, Endereco endereco) : base(email, password, endereco) { }

        public override decimal
            CalcularDesconto(decimal totol)
        {
            return totol * 0.80m;
        }
    }
}
