using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //cria dois objetivos do tipo BookModel 
            //e define seus respectivos dados
            BookModel livro1 = new BookModel("123", "O Senhor dos Aneis", "JRR Tolkien", "Fantasia", 1200);
            BookModel livro2 = new BookModel("111", "C# Como Programar", "Harvey Deitel", "Programacao", 1400);
            BookModel livro3 = new BookModel("333","Os Quatro Grandes", "Agatha Christie", "Suspense", 230);

            //Mostra os dados dos dois livros
            Console.SetCursorPosition(10, 5);
            Console.WriteLine("Titulo : " + livro1.title);

            Console.SetCursorPosition(10, 6);
            Console.WriteLine("Titulo : " + livro2.title);

            Console.SetCursorPosition(10, 7);
            Console.WriteLine("Titulo : " + livro3.title);
        }
    }
}
