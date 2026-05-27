using System;
using TrabalhoN1.Models;
using TrabalhoN1.DataStructures;

namespace TrabalhoN1.Services
{
    public class AlunoService
    {
        public void CadastrarAluno()
        {
            Console.Clear();
            Console.WriteLine("-- Cadastro de aluno --");

            Console.Write("Nome do aluno: ");
            string nome = Console.ReadLine();

            Console.Write("Idade: ");
            int.TryParse(Console.ReadLine(), out int idade);

            string matricula = GerarNovaMatricula();

            Aluno novoAluno = new Aluno();
            novoAluno.SetMatricula(matricula);
            novoAluno.SetNome(nome);
            novoAluno.SetIdade(idade);

            SistemaRepository.alunos.Adicionar(novoAluno);

            Console.WriteLine("\nAluno cadastrado!");
            Console.WriteLine($"Matrícula: {matricula}");

            Pausar();
        }

        public void ConsultarAlunos()
        {
            Console.Clear();
            Console.WriteLine("-- Lista de Alunos --\n");

            if (SistemaRepository.alunos.Contar() == 0)
            {
                Console.WriteLine("Nenhum aluno cadastrado.");
                Pausar();
                return;
            }

            No atual = SistemaRepository.alunos.GetCabeca();

            while (atual != null)
            {
                Aluno aluno = (Aluno)atual.GetElemento();
                aluno.ExibirDados();
                atual = atual.GetProximo();
            }

            Pausar();
        }

        public Aluno AlunoPorMatricula(string matricula)
        {
            No atual = SistemaRepository.alunos.GetCabeca();

            while (atual != null)
            {
                Aluno aluno = (Aluno)atual.GetElemento();

                if (aluno.GetMatricula() == matricula)
                    return aluno;

                atual = atual.GetProximo();
            }

            return null;
        }

        public Aluno AlunoPorIdentificacao()
        {
            Console.Write("Digite o nome ou matrícula do aluno: ");
            string identificacao = Console.ReadLine();

            No atual = SistemaRepository.alunos.GetCabeca();

            while (atual != null)
            {
                Aluno aluno = (Aluno)atual.GetElemento();

                if (aluno.GetMatricula() == identificacao)
                    return aluno;

                atual = atual.GetProximo();
            }

            atual = SistemaRepository.alunos.GetCabeca();

            while (atual != null)
            {
                Aluno aluno = (Aluno)atual.GetElemento();

                if (aluno.GetNome().Equals(identificacao, StringComparison.OrdinalIgnoreCase))
                    return aluno;

                atual = atual.GetProximo();
            }

            return null;
        }

        private string GerarNovaMatricula()
        {
            if (SistemaRepository.alunos.Contar() == 0)
                return "2026001";

            int maiorMatricula = 0;

            No atual = SistemaRepository.alunos.GetCabeca();

            while (atual != null)
            {
                Aluno aluno = (Aluno)atual.GetElemento();

                int numero = int.Parse(aluno.GetMatricula());

                if (numero > maiorMatricula)
                    maiorMatricula = numero;

                atual = atual.GetProximo();
            }

            return (maiorMatricula + 1).ToString();
        }

        private void Pausar()
        {
            Console.WriteLine("\nPressione qualquer tecla para continuar.");
            Console.ReadKey();
        }
    }
}