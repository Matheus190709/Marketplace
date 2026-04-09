using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace
{
    public class Cliente
    {
            public string Email { get; set; }
            private string Password { get; set; } 
            public Endereco Endereco { get; set; }

            public Cliente(string email, string password, Endereco endereco)
            {
                Email = email;
                Password = password;
                Endereco = endereco;
            }

            public virtual decimal CalcularDesconto(decimal total)
            {
                return total;
            }

            public  virtual decimal CalcularFrete()
            {
                return Endereco.CalcularFrete();
            }
        }
    }

