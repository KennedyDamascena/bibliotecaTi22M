using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal class controlMenu
    {
        //Declarar Variavel 
        private controlLivro controleLivro;
        private controlAutor controleAutor;
        private controlCategoria controleCategoria;
        private int opcaoPrincipal;
        private int opcaoGeral;
        public controlMenu()
        {
            controleLivro = new controlLivro();
            controleAutor = new controlAutor();
            controleCategoria= new controlCategoria();
        }//fim do Construtor

        //Metodo GETs e SETs

        public int ModificarOpcaoPrincipal
        {
            get { return this.opcaoPrincipal; }
            set { this.opcaoPrincipal = value; }
        }//Fim do Método

        public int ModificarOpcaoGeral
        {
            get { return this.opcaoGeral; }
            set { this.opcaoGeral = value; }
        }//Fim do getSet

        //Mostrar menu
        public void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("\n\n Menu Principal \n\n" +
                "Escolha uma das opção abaixo" +
                "\n0. Sair" +
                "\n1. Livro" +
                "\n2. Autor" +
                "\n3. Categoria");
            ModificarOpcaoPrincipal = Convert.ToInt32(Console.ReadLine());
        }//Fim do Metodo

        public void ExecutarMenuPrincipal()
        {
            //Mostrar o menu
            do
            {
                MostrarMenu();
                switch (ModificarOpcaoPrincipal)
                {
                    case 0:
                        Console.WriteLine("Obrigado");

                        break;//Fim de cada Caso
                    case 1:
                        Console.WriteLine("Livro");
                        ExecutarLivro();
                        break;
                    case 2:
                        Console.WriteLine("Autor");
                        ExecutarAutor();
                        break;
                    case 3:
                        Console.WriteLine("Categoria");
                        ExecutarCategoria();
                        break;
                    default:
                        Console.WriteLine("Opção Invalida!");
                        break;
                }//Fim do escolha
            } while (ModificarOpcaoPrincipal != 0);//fim While
        }//Fim do Executar
        public void MenuGeral()
        {
            Console.WriteLine("\n Escolha uma das ações do CRUD" +
                "\n0. Sair" +
                "\n1.Cadastrar" +
                "\n2.Consultar" +
                "\n3.Atualizar" +
                "\n4.Excluir");
            ModificarOpcaoGeral = Convert.ToInt32(Console.ReadLine());//Coleto a opção do Usuário
        }//Fim do Metodo

        public void ExecutarLivro()
        {
            do
            {
                Console.WriteLine("Menu livro");
                MenuGeral();//escolher a opção correta
                switch (ModificarOpcaoGeral)
                {
                    case 0:
                        Console.WriteLine("Voltar ao menu anterior");
                        break;
                    case 1:
                        Console.WriteLine("\nCadastrar\n");

                        //pegar os dados do livro
                        Console.WriteLine("\ninforme o codigo do livro");
                        int codigo = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("\ninforme o ISBN");
                        long ISBN = Convert.ToInt64(Console.ReadLine());

                        Console.WriteLine("\ninforme o Titulo do livro");
                        string Titulo = Console.ReadLine();

                        Console.WriteLine("\nInforme o ano do Lançamento");
                        DateTime anoLancamento = Convert.ToDateTime(Console.ReadLine());

                        Console.WriteLine("\ninforme a Editora");
                        string editora = Console.ReadLine();

                        Console.WriteLine("\n Informe a categoria do Livro");
                        int codigoCategoria = Convert.ToInt32(Console.ReadLine());

                        this.controleLivro = new controlLivro(codigo, ISBN, Titulo, anoLancamento, editora, codigoCategoria);
                        Console.WriteLine("Cadastrado com sucesso!!!");
                        break;
                    case 2:
                        Console.WriteLine("\nConsultar");
                        //Chamar os dados do Livro
                        this.controleLivro.Imprimir();
                        break;

                    case 3:
                        Console.WriteLine("\nAtualizar");
                        Console.WriteLine("\nInforme qual dos campos abaixo você deseja atualizar" +
                                          "\n1.titulo" +
                                          "\n2.Ano" +
                                          "\n3.Editora" +
                                          "\n4.Categoria");
                        int opcao = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Informe o novo dado");
                        string dado = Console.ReadLine();
                        //Atualizando..
                        this.controleLivro.Atualizar(opcao, dado);
                        break;
                    case 4:
                        Console.WriteLine("\nExcluir");
                        this.controleLivro = new controlLivro();//zerando todos os dados
                        Console.WriteLine("Dado excluido com sucesso!!");
                        break;
                    default:
                        Console.WriteLine("Opção escolhida não é valida! Tente Novamente");
                        break;
                }//Fim Switch
            } while (ModificarOpcaoGeral != 0);//Fim da Repetição
        }//Fim do Metodo ExecutarLivro

        public void ExecutarAutor()
        {
            do
            {
                Console.WriteLine("\n\n Menu Autor\n\n");
                MenuGeral();
                switch(ModificarOpcaoGeral)
                {
                    case 0: Console.WriteLine("Voltar ao menu anterior");
                        break;
                    case 1: 
                        Console.WriteLine("Cadastrar autor");
                        Console.WriteLine("Informe o codigo:");
                        int codigo = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Informe o Nome do autor");
                        string nome= Console.ReadLine();
                        Console.WriteLine("Informe a sua nacionalidade");
                        string nacionalidade = Console.ReadLine();
                        //criar Construtor
                        this.controleAutor=new controlAutor(codigo,nome,nacionalidade);
                        Console.WriteLine("Cadastrado com Sucesso!");
                        break;
                    case 2:
                        Console.WriteLine("\nConsultar Autor");
                        this.controleAutor.imprimir();
                        break;
                    case 3:
                        Console.WriteLine("\nAtualizar");
                        Console.WriteLine("\nInforme o que deseja atualizar:" +
                                          "\n1. Nome" +
                                          "\n2. Nacionalidade");
                        int opcao = Convert.ToInt32(Console.ReadLine());
                        //pegar Novo dado
                        Console.WriteLine("Informe o novo dado");
                        string dado = Console.ReadLine();
                        //executar operação
                        this.controleAutor.Atualizar(opcao,dado);
                        break;
                    case 4:
                        Console.WriteLine("\nExcluir!");
                        this.controleAutor = new controlAutor();
                        Console.WriteLine("\nExcluido!!!");
                        break;
                    default:
                        Console.WriteLine("Opção escolhida não existe!");
                        break; 
                }//Fim da Escolha
            }while(ModificarOpcaoGeral!= 0);
        }//Fim do Método
         
        //Categoria
        public void ExecutarCategoria()
        {
            do
            {
                Console.WriteLine("\n\nMenu Categoria");
                MenuGeral();
                switch (ModificarOpcaoGeral)
                {
                    case 0:
                        Console.WriteLine("Voltar ao menu Anterior");
                        break;
                    case 1:
                        Console.WriteLine("Cadastrar Categoria");
                        //solicitar os dados
                        Console.WriteLine("Informe o código");
                        int codigo = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Informe a descrição");
                        string descricao = Console.ReadLine();
                        //Criar estrutura
                        this.controleCategoria = new controlCategoria(codigo, descricao);
                        Console.WriteLine("Cadastrado com Sucesso!");
                        break;
                    case 2:
                        Console.WriteLine("Consultar categoria");
                        this.controleCategoria.imprimir();
                        break;
                    case 3:
                        Console.WriteLine("Atualizar categoria");
                        Console.WriteLine("Informe o novo título de categoria");
                        string categoria = Console.ReadLine();
                        
                        this.controleCategoria.Atualizar(categoria);
                        Console.WriteLine("Atualizado com sucesso!");                        
                        break;
                    case 4:
                        this.controleCategoria = new controlCategoria();
                        Console.WriteLine("Excluido com sucesso!");
                        break;
                    default:
                        Console.WriteLine("codigo informado não é válido");
                        break;
                }//Fim do Switch
            } while (ModificarOpcaoGeral != 0);
        }//Fim do Metodo
    }//fim da Classe
}//fim Do projeto
