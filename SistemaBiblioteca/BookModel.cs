using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca //nome do sistema
{
    internal class BookModel
    {

        //
        // atributos / propriedades
        //
        public string isbn; //atributo
        public string title;
        public string author;
        public string genre;
        public int pages;
        public bool borrowed;
         

        //
        // operacoes / metodos
        //
        public BookModel(string isbn, string title, string author, string genre, int pages) //variavel assinatura do metodo

        {
            this.isbn = isbn;
            this.title = title;
            this.author = author;
            this.genre = genre;
            this.pages = pages;
            this.borrowed = false;
        }

    }
}
