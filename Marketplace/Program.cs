using Marketplace;
using System;

class Program
{
    static void Main()
    {
        // PRODUTOS
        Produto p1 = new Produto("Produto1", "Cat", 100);
        Produto p2 = new Produto("Produto2", "Cat", 50);
        Produto p3 = new Produto("Produto3", "Cat", 30);

        // =========================
        // CENÁRIO A (Bronze - Votorantim)
        // =========================
        Endereco end1 = new Endereco { Cidade = "Votorantim", Estado = "SP" };
        Cliente cliente1 = new Cliente_Bronze("email@email.com", "123", end1);

        Carrinho carrinho1 = new Carrinho();
        carrinho1.Adicionar(p1);
        carrinho1.Adicionar(p2);
        carrinho1.Adicionar(p3);

        Gerenciador g1 = new Gerenciador(cliente1, new Estante(), carrinho1);

        Console.WriteLine("=== CENÁRIO A ===");
        g1.FinalizarCompra();

        // =========================
        // CENÁRIO B (Gold - Ceará)
        // =========================
        Endereco end2 = new Endereco { Cidade = "Fortaleza", Estado = "CE" };
        Cliente cliente2 = new Cliente_Gold("gold@email.com", "123", end2);

        Carrinho carrinho2 = new Carrinho();

        for (int i = 0; i < 8; i++)
        {
            carrinho2.Adicionar(new Produto("Produto", "Cat", 50));
        }

        Gerenciador g2 = new Gerenciador(cliente2, new Estante(), carrinho2);

        Console.WriteLine("\n=== CENÁRIO B ===");
        g2.FinalizarCompra();
    }
}