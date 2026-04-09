using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace
{
    public class Cliente_Gold : Cliente
    {
        public Cliente_Gold(string email, string password, Endereco endereco) : base(email, password, endereco)
        {}
        public override decimal
            CalcularDesconto(decimal total)
        {
            return total * 0.70m;
        }

        public override decimal CalcularFrete()
        {
            return 0;
        }
    }
}
