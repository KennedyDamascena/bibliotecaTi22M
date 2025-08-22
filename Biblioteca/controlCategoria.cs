using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal class controlCategoria
    {
        private Categoria categoria;

        public controlCategoria()
        {
            categoria = new Categoria();
        }//Fim do construtor

        public controlCategoria (int codigo, string descricao)
        { 
            categoria= new Categoria(codigo,descricao);
        }//Fim Construtor

        public void imprimir()
        {
            Console.WriteLine(categoria.Imprimir());
        }//Fim do Imprimir

        public void Atualizar(string categoria)
        {
            this.categoria.ModificarDescricao = categoria;                    
        }//fim do atualizar
    }//Fim da Classe
}//Fim Do Projeto
