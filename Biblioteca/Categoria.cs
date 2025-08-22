using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class Categoria
    {
        //Declaracao das Variaveis
        private int codigo;
        private string descricao;

        public Categoria()
        {
            this.codigo    = 0;
            this.descricao = "";
        }//Fim do construtor

        public Categoria(int codigo, string descricao)
        {
            this.codigo = codigo;
            this.descricao = descricao;
        }//Fim Do Construtor Categoria

        //Metodo GETs e SETs
        public int ModificarCodigo 
        {
            get { return this.codigo; }
            set { this.codigo = value; }
        }//Fim do ModificarCodigo

        public string ModificarDescricao
        {
            get { return this.descricao; }
            set { this.descricao = value;}
        }//Fim do modificarDescricao

        public string Imprimir()
        {
            return "\nCodigo:"    + ModificarCodigo +
                   "\nDescricao:" + ModificarDescricao;
        } //Fim do Imprimir
    }//Fim da Classe
}//Fim Do Projeto
