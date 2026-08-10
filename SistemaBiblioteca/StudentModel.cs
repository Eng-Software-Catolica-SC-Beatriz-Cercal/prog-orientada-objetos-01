using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca //nome do sistema
{
    internal class StudentModel
    {

        //
        // atributos / propriedades
        //
        public string enrollment; //atributo
        public string name;
        public string email;
        public string phone;
         

        //
        // operacoes / metodos
        //
        public StudentModel(string enrollment, string name, string email, string phone) //variavel assinatura do metodo

        {
            this.enrollment = enrollment;
            this.name = name;
            this.email = email;
            this.phone = phone;
        }

    }
}
