using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitControl //nome do sistema
{
    internal class StudentModel
    {

        //
        // atributos / propriedades
        //
        public string enrollment; //atributo
        public string name;
        public string phone;
        public string plan;
         

        //
        // operacoes / metodos
        //
        public StudentModel(string enrollment, string name, string phone, string plan) //variavel assinatura do metodo

        {
            this.enrollment = enrollment;
            this.name = name;
            this.phone = phone;
            this.plan = plan;
        }

    }
}