using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace
{
    public class Cliente_Bronze : Cliente
    {
        public Cliente_Bronze(  string email, string password, Endereco endereco) : base(email, password, endereco)
        {
        }
        public override decimal
            CalcularDesconto(decimal total)
        {
            return total * 0.90m;
        }
    }
}
