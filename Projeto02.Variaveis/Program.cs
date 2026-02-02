using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto02.Variaveis
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Comentário de uma linha

            /*
             Comentário
             de múltiplas
             linhas
            */

            // Números inteiros 

            sbyte medida = 127;       // valor entre -128 e 127
            byte tamanho = 255;       // valor entre 0 e 255
            short quantidade = 32767; // valor entre -32.768 e 32.767
            int idade = 25;           // valor entre -2.147.483.648 e 2.147.483.647

            // Números com casas decimais
            float peso = 70.5f;       // valor com casas decimais (sufixo 'f' para float), ele é menos preciso e ocupa menos espaço na memória
            double altura = 1.75;     // valor com casas decimais, ele maior precisão e ocupa mais espaço na memória

            // String e Char
            // String armazena uma sequência de caracteres (texto) e Char armazena um único caractere

            string nome = "João";     // valor de texto
            char letra = 'A';        // valor de caractere

            // Boolean

            bool estudante = true;    // valor booleano (true ou false)
            
            // Exibição dos valores das variáveis
            Console.WriteLine("Nome: " + nome);
            Console.WriteLine("Idade: " + idade);
            Console.WriteLine("Altura: " + altura);
            Console.WriteLine("Estudante: " + estudante);
            Console.ReadKey();

          
        }
    }
}
