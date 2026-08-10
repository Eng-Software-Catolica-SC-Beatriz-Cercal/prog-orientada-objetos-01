using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineClub //nome do sistema
{
    internal class FilmModel
    {

        //
        // atributos / propriedades
        //
        public string enrollment; //atributo
        public string title;
        public string director;
        public int year;
        public string gender;
         

        //
        // operacoes / metodos
        //
        public ClientModel(string enrollment, string title, string director, int year, string gender) //variavel assinatura do metodo

        {
            this.enrollment = enrollment;
            this.title = title;
            this.director = director;
            this.year = year;
            this.gender = gender;
        }

    }
}