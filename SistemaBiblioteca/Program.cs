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

             //e define seus respectivos dados
            StudentModel student1 = new StudentModel("001", "Ana Clara", "anaclara@gmail.com", "98844-1234");
            StudentModel student2 = new StudentModel("002", "Mateus Silva", "mateussilva@gmail.com", "34467-0098");
            StudentModel student3 = new StudentModel("003","Maria Joana", "mariajoana@gmail.com", "23356-9976");

            //Mostra os dados dos dois livros
            Console.SetCursorPosition(11, 5);
            Console.WriteLine("Nome : " + student1.name);

            Console.SetCursorPosition(11, 6);
            Console.WriteLine("Nome : " + student2.name);

            Console.SetCursorPosition(11, 7);
            Console.WriteLine("Nome : " + student3.name);
        }
    }
}
