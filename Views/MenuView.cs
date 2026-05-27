using System;

namespace TrabalhoN1.Views
{
    public class MenuView
    {
        public string MenuPrincipal()
        {
            Console.Clear();

            Console.WriteLine("-- Menu Principal --");
            Console.WriteLine("1 - Consultas");
            Console.WriteLine("2 - Cadastros");
            Console.WriteLine("3 - Salvar");
            Console.WriteLine("4 - Sair");

            Console.Write("\nEscolha uma opção: ");

            return Console.ReadLine();
        }

        public string MenuConsultas()
        {
            Console.Clear();

            Console.WriteLine("-- Consultas --");
            Console.WriteLine("1 - Alunos");
            Console.WriteLine("2 - Disciplinas");
            Console.WriteLine("3 - Alunos da Disciplina");
            Console.WriteLine("4 - Disciplinas do Aluno");
            Console.WriteLine("0 - Voltar");

            Console.Write("\nEscolha uma opção: ");

            return Console.ReadLine();
        }

        public string MenuCadastros()
        {
            Console.Clear();

            Console.WriteLine("-- Cadastros --");
            Console.WriteLine("1 - Alunos");
            Console.WriteLine("2 - Disciplinas");
            Console.WriteLine("3 - Matrículas");
            Console.WriteLine("4 - Atribuir Nota");
            Console.WriteLine("0 - Voltar");

            Console.Write("\nEscolha uma opção: ");

            return Console.ReadLine();
        }
    }
}