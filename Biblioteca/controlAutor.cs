using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal class controlAutor
    {
        private Autor autor;

        public controlAutor()
        {
            autor = new Autor();
        }//fim Construtor

        public controlAutor(int codigo, string nome, string nacionalidade)
        {
            autor= new Autor(codigo,nome,nacionalidade);
        }//fim do Construtor

        public void imprimir()
        {
            Console.WriteLine(autor.Imprimir());
        }//Fim do Imprimir

        public void Atualizar(int opcao, string dado)
        {
            switch(opcao) 
            {
             case 1:
                    this.autor.ModificarNome= dado;
                    Console.WriteLine("Nome atualizado com sucesso!");
                    break;
             case 2:
                    this.autor.ModificarNacionalidade= dado;
                    Console.WriteLine("Nacionalidade atualizada com sucesso!");
                    break; 
             default:
                    Console.WriteLine("Opção não e válida!");
                    break;
            }//fim do escolha
        }//fim do metodo
    }//fim da Classe
}//fim do prejoto
