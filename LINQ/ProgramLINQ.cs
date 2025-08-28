using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQ
{
    class ProgramLINQ
    {
        class Produto
        {
            public required string Nome { get; set; }
            public required string Categoria { get; set; }
            public double Preco { get; set; }
            public int Quantidade { get; set; }
        }

        static void Main(string[] args)
        {
            List<Produto> produtos = new List<Produto>
            {
                new Produto { Nome = "Camiseta", Categoria = "Roupas", Preco = 49.9, Quantidade = 50 },
                new Produto { Nome = "Calça Jeans", Categoria = "Roupas", Preco = 120.0, Quantidade = 20 },
                new Produto { Nome = "Tênis", Categoria = "Calçados", Preco = 199.9, Quantidade = 15 },
                new Produto { Nome = "Meias", Categoria = "Calçados", Preco = 15.0, Quantidade = 100 },
                new Produto { Nome = "Relógio", Categoria = "Acessórios", Preco = 350.5, Quantidade = 5 },
                new Produto { Nome = "Cinto", Categoria = "Acessórios", Preco = 85.0, Quantidade = 30 }
            };


            // 1. Where
            IEnumerable<Produto> produtosCaros = produtos.Where(p => p.Preco > 100);
            // Output: Calça Jeans, Tênis, Relógio


            // 2. Select 
            IEnumerable<string> nomesProdutos = produtos.Select(p => p.Nome);
            // Output: Camiseta, Calça Jeans, Tênis, Meias, Relógio, Cinto


            // 3. OrderByDescending 
            IOrderedEnumerable<Produto> produtosOrdenadosPreco = produtos.OrderByDescending(p => p.Preco);
            // Output: Relógio, Tênis, Calça Jeans, Cinto, Camiseta, Meias


            // 4. Take 
            IEnumerable<Produto> tresMaisBaratos = produtos.OrderBy(p => p.Preco).Take(3);
            // Output: Meias, Camiseta, Cinto


            // 5. Aggregate 
            double valorTotalEstoque = produtos.Aggregate(0.0, (total, p) => total + (p.Preco * p.Quantidade));
            // Output: 18672.5


            // 6. Any 
            bool temEletronico = produtos.Any(p => p.Categoria == "Eletrônicos");
            // Output: False


            // 7. All 
            bool todosEmEstoque = produtos.All(p => p.Quantidade > 0);
            // Output: True


            // 8. Count - contar quantos produtos da categoria "Calçados" existem
            int totalCalcados = produtos.Count(p => p.Categoria == "Calçados");
            // Output: 2
        }
    }
}
