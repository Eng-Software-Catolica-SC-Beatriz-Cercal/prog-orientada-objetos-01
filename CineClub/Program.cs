using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineClub
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //cria dois objetivos do tipo BookModel 
            //e define seus respectivos dados
            ClientModel client1 = new ClientModel("123-093-456-87", "Maria Madalena", "855604495");
            ClientModel client2 = new ClientModel("331-879-456-56", "Paulo Jose", "895604465");
            ClientModel client3 = new ClientModel("123-345-467-89", "Carlos Jesus", "855656445");

            //Mostra os dados dos dois livros
            Console.SetCursorPosition(10, 5);
            Console.WriteLine("Nome : " + client1.name);

            Console.SetCursorPosition(10, 6);
            Console.WriteLine("Nome : " + client2.name);

            Console.SetCursorPosition(10, 7);
            Console.WriteLine("Nome : " + client3.name);

             //e define seus respectivos dados
            FilmModel film1 = new FilmModel("001", "Indo e Vindo", "Ana Maria", 2019,"Acao" );
            FilmModel film2 = new FilmModel("002", "Musica é vida", "Claudia Dias", 2020, "Suspense" );
            FilmModel film3 = new FilmModel("003","Um dia incrivel", "Joana Silva", 2021, "Drama");

            //Mostra os dados dos dois livros
            Console.SetCursorPosition(11, 5);
            Console.WriteLine("Nome : " + film1.name);

            Console.SetCursorPosition(11, 6);
            Console.WriteLine("Nome : " + film2.name);

            Console.SetCursorPosition(11, 7);
            Console.WriteLine("Nome : " + film3.name);
        }
    }
}
