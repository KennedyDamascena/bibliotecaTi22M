using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal class Autor
    {
        //Declaracao de Variaveis
        private int codigo;
        private string nome;
        private string nacionalidade;

        public Autor()
        { 
            this.codigo = 0;
            this.nome = "";
            this.nacionalidade = "";        
        }//Fim do Construtor

        public Autor(int codigo, string nome, string nacionalidade)
        {
            this.codigo = codigo;
            this.nome = nome;
            this.nacionalidade= nacionalidade;
        }//fim do construtor

        //Metodo GETs e SETs
        public int ModificarCodigo
        {
            get { return this.codigo; }
            set { this.codigo = value; }
        }//Fim do ModificarCodigo

        public string ModificarNome
        { 
            get { return this.nome; }
            set { this.nome = value; }        
        } //Fim Do ModificarNome

        public string ModificarNacionalidade
        {
            get { return this.nacionalidade; }
            set { this.nacionalidade = value; }
        }//Fim do modificarNacionalidade

        public string Imprimir()
        {
            return "\nCodigo:"        + ModificarCodigo +
                   "\nNome:"          + ModificarNome +
                   "\nNaciolalidade:" + ModificarNacionalidade;
        } //Fim do Imprimir
    }//Fim da Classe 
}//Fim do Projeto
