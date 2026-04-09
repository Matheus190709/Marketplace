using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace
{
    public class Gerenciador
    {
        public Cliente Cliente { get; set; }
        public Estante Estante { get; set; }
        public Carrinho Carrinho { get; set; }

        public Gerenciador(Cliente cliente, Estante estante, Carrinho carrinho)
        {
            Cliente = cliente;
            Estante = estante;
            Carrinho = carrinho;
        }

        public void FinalizarCompra()
        {
            decimal subtotal = Carrinho.Total();
            decimal comDesconto = Cliente.CalcularDesconto(subtotal);
            decimal frete = Cliente.CalcularFrete();

            Console.WriteLine($"Subtotal: R$ {subtotal}");
            Console.WriteLine($"Com desconto: R$ {comDesconto}");
            Console.WriteLine($"Frete: R$ {frete}");
            Console.WriteLine($"Total final: R$ {comDesconto + frete}");
        }
    }
}

