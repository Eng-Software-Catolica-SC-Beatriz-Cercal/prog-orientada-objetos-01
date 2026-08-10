using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineClub //nome do sistema
{
    internal class ClientModel
    {

        //
        // atributos / propriedades
        //
        public string cpf; //atributo
        public string name;
        public string phone;
         

        //
        // operacoes / metodos
        //
        public ClientModel(string cpf, string name, string phone) //variavel assinatura do metodo

        {
            this.cpf = cpf;
            this.name = name;
            this.phone = phone;
        }

    }
}
