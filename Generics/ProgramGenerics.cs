using System;
using System.Collections.Generic;

namespace Generics
{
    class ProgramGenerics
    {
        static void Main(string[] args)
        {
            // Generics
            List<int> numeros = new List<int>();
            numeros.Add(5);
            numeros.Add(10);
            // Output: 5, 10

            List<string> nomes = new List<string>();
            nomes.Add("João");
            nomes.Add("Maria");
            // Output: João, Maria


            // Boxing
            int idade = 25;
            object objIdade = idade;
            // Output: 25


            // Unboxing 
            int idadeDeVolta = (int)objIdade;
            // Output: 25


            // Stack vs Heap
            // Stack é onde ficam os valores simples tipo int
            int contador = 0;
            for (int i = 0; i < 3; i++)
            {
                contador += i;
            }
            // Output: contador = 3

            // Heap é onde ficam os objetos, como essa página do livro
            PaginaLivro pagina = new PaginaLivro();
            pagina.Numero = 1;
            pagina.Conteudo = "Era uma vez...";
            // Output: 1, Era uma vez...
        }
    }

    class PaginaLivro
    {
        public int Numero { get; set; }
        public string? Conteudo { get; set; }
    }
}
