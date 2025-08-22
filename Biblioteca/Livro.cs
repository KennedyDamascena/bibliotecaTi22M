using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal class Livro
    {
        //Variavel
        private int codigo;
        private long ISBN;
        private string titulo;
        private DateTime anoLancamento;
        private string editora;
        private int codigoCategoria;

        public Livro()
        {
            ModificarCodigo = 0;
            ModificarISBN = 0;
            ModificarTitulo = "";
            ModificaranoLancamento = new DateTime();
            ModificarEditora = "";
            ModificarcodigoCategoria = 0;
        }//Fim do Construtor

        public Livro(int codigo, long iSBN, string titulo, DateTime anoLancamento, string editora, int codigoCategoria)
        {
            ModificarCodigo = codigo;
            ModificarISBN = iSBN;
            ModificarTitulo = titulo;
            ModificaranoLancamento = anoLancamento;
            ModificarEditora = editora;
            ModificarcodigoCategoria = codigoCategoria;
        }//Fim do Construtor

        //Metodos GETs e SETs
        public int ModificarCodigo
        {
            get
            {
                return this.codigo;
            }//FIM
            set
            {
                this.codigo = value;
            }//Fim do Set
        }

        public long ModificarISBN
        {
            get { return this.ISBN; }
            set { this.ISBN = value; }
        } 
        
        public string ModificarTitulo
        { 
            get { return this.titulo; }
            set { this.titulo = value;}
        }

        public DateTime ModificaranoLancamento
        {
            get { return this.anoLancamento;}
            set {this.anoLancamento = value;}
        }

        public string ModificarEditora
        {
            get { return this.editora; }
            set { this.editora = value; }
        }

        public int ModificarcodigoCategoria
        {
            get { return this.codigoCategoria;}
            set { this.codigoCategoria = value; }
        }

        public string imprimir()
        {
            return  "\ncodigo:"          + ModificarCodigo +
                    "\nISBN:"            + ModificarISBN+
                    "\nTitulo:"          + ModificarTitulo +
                    "\nanoLancamento:"   + ModificaranoLancamento +
                    "\neditora:"         + ModificarEditora +
                    "\ncodigoCategoria:" + ModificarcodigoCategoria;
        }//Fim do Imprimir
    }//Fim da classe
}//Fim do Projeto
