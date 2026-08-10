using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitControl
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //cria dois objetivos do tipo BookModel 
            //e define seus respectivos dados
            PlanModel plan1 = new PlanModel("001", "Treino de força", 150, 3);
            PlanModel plan2 = new PlanModel("002", "Treino de musculacao", 140, 2);
            PlanModel plan3 = new PlanModel("003", "Treino de perna", 100, 3);

            //Mostra os dados dos dois livros
            Console.SetCursorPosition(10, 5);
            Console.WriteLine("Descricao : " + plan1.description);

            Console.SetCursorPosition(10, 6);
            Console.WriteLine("Descricao : " + plan2.description);

            Console.SetCursorPosition(10, 7);
            Console.WriteLine("Descricao : " + plan3.description);

             //e define seus respectivos dados
            StudentModel student1 = new StudentModel("001", "Maria", "966795564","Completo" );
            StudentModel student2 = new StudentModel("002", "Ana", "455708896", "Intermediario" );
            StudentModel student3 = new StudentModel("003","Miguel", "344507786", "Completo");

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
