using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace
{
    public class Estante
    {
        private List<Produto> produtos = new List<Produto>();

        public void AdicionarProduto(Produto p)
        {
            produtos.Add(p);
        }

        public List<Produto> ListarProdutos()
        {
            return produtos;
        }
    }
}

