using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal class controlLivro
    {
        //variavel que se conecta,
        private Livro Livro;

        public controlLivro()
        {
           this.Livro= new Livro();//conecta com classe
        }//Fim Construtor

        public controlLivro(int codigo, long ISBN, string titulo, DateTime anoLancamento, string editora, int codigoCategoria)
        { 
            this.Livro= new Livro(codigo,ISBN,titulo,anoLancamento,editora, codigoCategoria);
        }//Fim do Construtor

        public void Imprimir()
        { 
            Console.WriteLine(Livro.imprimir());
        }//Fim do Metodo

        //Metodo Atualizar
        public void Atualizar (int opcao, string dado)
        {
            switch (opcao) 
            {
                case 1:
                    this.Livro.ModificarTitulo = dado;
                    Console.WriteLine("Dado atualizado com sucesso!");
                    break;
                case 2:
                    this.Livro.ModificaranoLancamento = Convert.ToDateTime(dado);
                    Console.WriteLine("Dado atualizado com sucesso!");
                    break;
                case 3:
                    this.Livro.ModificarEditora= dado;
                    Console.WriteLine("Dado atualizado com sucesso!");
                    break;
                case 4:
                    this.Livro.ModificarcodigoCategoria = Convert.ToInt32(dado);
                    Console.WriteLine("Dado atualizado com sucesso!");
                    break;
                        default:
                    Console.WriteLine("Não é Possivel Atualizar este dado! Código Errado");
                    break;
            }
        }
    }//fim da Classe
}//fim do projeto
