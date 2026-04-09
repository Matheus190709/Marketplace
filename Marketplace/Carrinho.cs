using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace
{
    public class Carrinho
    {
        private List<Produto> produtos = new List<Produto>();

        public void Adicionar(Produto p)
        {
            produtos.Add(p);
        }

        public void Remover(Produto p)
        {
            produtos.Remove(p);
        }

        public decimal Total()
        {
            return produtos.Sum(p => p.Preco);
        }

        public List<Produto> ListarProdutos()
        {
            return produtos;
        }
    }
}

