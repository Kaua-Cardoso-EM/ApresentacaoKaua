using System;
using System.Globalization;

namespace ConversaoDeTipos
{
    class ProgramConversaoDeTipos
    {
        static void Main(string[] args)
        {
            // Conversão Implícita
            int quantidade = 42;
            double total = quantidade;
            // Output: 42.0

            char inicial = 'C';
            int codigo = inicial;
            // Output: 67


            // Conversão Explícita (cast)
            double preco = 19.99;
            int precoArredondado = (int)preco;
            // Output: 19

            int numero = 280;
            byte limite = (byte)numero;
            // Output: 24


            // Usando Convert
            string idade = "30";
            int idadeInt = Convert.ToInt32(idade);
            // Output: 30

            string altura = "1.75";
            double alturaDouble = Convert.ToDouble(altura, CultureInfo.InvariantCulture);
            // Output: 1.75

            int status = 0;
            bool ativo = Convert.ToBoolean(status);
            // Output: False


            // Usando Parse
            string estoque = "150";
            int itens = int.Parse(estoque);
            // Output: 150

            string peso = "72.5";
            double pesoDouble = double.Parse(peso, CultureInfo.InvariantCulture);
            // Output: 72.5


            // Usando TryParse
            string entrada = "500";
            int valor;
            bool sucesso = int.TryParse(entrada, out valor);
            // Output: True
            // Output: 500

            string erro = "abc123";
            bool falha = int.TryParse(erro, out int resultado);
            // Output: False
            // Output: 0
        }
    }
}
