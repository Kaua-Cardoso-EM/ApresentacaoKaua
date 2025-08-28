using System;

namespace UpcastEDowncast
{
    class ProgramUpcastEDowncast
    {
        static void Main(string[] args)
        {
            // Upcast
            Funcionario funcionario1 = new Gerente();
            Pessoa pessoa1 = funcionario1;
            pessoa1.Apresentar();
            // Output: "Gerente se apresentando..."


            // Downcast direto (com cast)
            Pessoa pessoa2 = new Vendedor();
            Vendedor vendedor1 = (Vendedor)pessoa2;
            vendedor1.RealizarVenda();
            // Output: "Vendedor realizou uma venda"


            // Downcast com is
            Pessoa pessoa3 = new Estagiario();

            if (pessoa3 is Estagiario)
            {
                Estagiario estagiario1 = (Estagiario)pessoa3;
                estagiario1.EntregarCafe();
                // Output: "Estagiário entregou o café"
            }


            // Downcast com as
            Pessoa pessoa4 = new Vendedor();
            Vendedor? vendedor2 = pessoa4 as Vendedor;

            if (vendedor2 != null)
            {
                vendedor2.RealizarVenda();
                // Output: "Vendedor realizou uma venda"
            }

            // Falha no downcast com as
            Pessoa pessoa5 = new Estagiario();
            Gerente? gerente2 = pessoa5 as Gerente;

            if (gerente2 == null)
            {
                // Output: "Não é possível converter Estagiario para Gerente"
            }
        }
    }

    class Pessoa
    {
        public virtual void Apresentar()
        {
            // Output: "Pessoa se apresentando..."
        }
    }

    class Funcionario : Pessoa
    {
        public override void Apresentar()
        {
            // Output: "Funcionário se apresentando..."
        }
    }

    class Gerente : Funcionario
    {
        public override void Apresentar()
        {
            // Output: "Gerente se apresentando..."
        }
    }

    class Vendedor : Funcionario
    {
        public void RealizarVenda()
        {
            // Output: "Vendedor realizou uma venda"
        }

        public override void Apresentar()
        {
            // Output: "Vendedor se apresentando..."
        }
    }

    class Estagiario : Funcionario
    {
        public void EntregarCafe()
        {
            // Output: "Estagiário entregou o café"
        }

        public override void Apresentar()
        {
            // Output: "Estagiário se apresentando..."
        }
    }
}
