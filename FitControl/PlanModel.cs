using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitControl //nome do sistema
{
    internal class PlanModel
    {

        //
        // atributos / propriedades
        //
        public string enrollment; //atributo
        public string description;
        public int price;
        public int limit;
         

        //
        // operacoes / metodos
        //
        public PlanModel(string enrollment, string description, int price, int limit) //variavel assinatura do metodo

        {
            this.enrollment = enrollment;
            this.description = description;
            this.price = price;
            this.limit = limit;
        }

    }
}