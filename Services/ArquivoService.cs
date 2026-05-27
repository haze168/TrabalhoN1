using System;
using System.IO;
using TrabalhoN1.Models;
using TrabalhoN1.DataStructures;

namespace TrabalhoN1.Services
{
    public class ArquivoService
    {
        public void CarregarDados()
        {
            Console.WriteLine("Carregando dados dos arquivos...");

            CarregarAlunos();
            CarregarDisciplinas();
            CarregarMatriculas();

            Console.WriteLine(
                $"Carregados: {SistemaRepository.alunos.Contar()} alunos, " +
                $"{SistemaRepository.disciplinas.Contar()} disciplinas, " +
                $"{SistemaRepository.matriculas.Contar()} matrículas\n"
            );
        }

        public void SalvarDados()
        {
            SalvarAlunos();
            SalvarDisciplinas();
            SalvarMatriculas();

            Console.WriteLine("Dados salvos com sucesso!");
        }

        private void CarregarAlunos()
        {
            if (!File.Exists("Alunos.dat"))
            {
                Console.WriteLine("Arquivo Alunos.dat não encontrado.");
                return;
            }

            string[] linhas = File.ReadAllLines("Alunos.dat");

            foreach (string linha in linhas)
            {
                if (string.IsNullOrWhiteSpace(linha)) continue;

                string[] dados = linha.Split(';');

                Aluno aluno = new Aluno();
                aluno.SetMatricula(dados[0]);
                aluno.SetNome(dados[1]);
                aluno.SetIdade(int.Parse(dados[2]));

                SistemaRepository.alunos.Adicionar(aluno);
            }
        }

        private void SalvarAlunos()
        {
            int total = SistemaRepository.alunos.Contar();
            string[] linhas = new string[total];

            No atual = SistemaRepository.alunos.GetCabeca();
            int i = 0;

            while (atual != null)
            {
                Aluno aluno = (Aluno)atual.GetElemento();

                linhas[i] =
                    $"{aluno.GetMatricula()};{aluno.GetNome()};{aluno.GetIdade()}";

                atual = atual.GetProximo();
                i++;
            }

            File.WriteAllLines("Alunos.dat", linhas);
        }

        private void CarregarDisciplinas()
        {
            if (!File.Exists("Disciplinas.dat"))
            {
                Console.WriteLine("Arquivo Disciplinas.dat não encontrado.");
                return;
            }

            string[] linhas = File.ReadAllLines("Disciplinas.dat");

            foreach (string linha in linhas)
            {
                if (string.IsNullOrWhiteSpace(linha)) continue;

                string[] dados = linha.Split(';');

                Disciplina disciplina = new Disciplina();
                disciplina.setCodigo_Disciplina(dados[0]);
                disciplina.setNome_Disciplina(dados[1]);
                disciplina.SetNotaMinima(double.Parse(dados[2]));

                SistemaRepository.disciplinas.Adicionar(disciplina);
            }
        }

        private void SalvarDisciplinas()
        {
            int total = SistemaRepository.disciplinas.Contar();
            string[] linhas = new string[total];

            No atual = SistemaRepository.disciplinas.GetCabeca();
            int i = 0;

            while (atual != null)
            {
                Disciplina disciplina = (Disciplina)atual.GetElemento();

                linhas[i] =
                    $"{disciplina.getCodigo_Disciplina()};{disciplina.getNome_Disciplina()};{disciplina.getNotaMinima()}";

                atual = atual.GetProximo();
                i++;
            }

            File.WriteAllLines("Disciplinas.dat", linhas);
        }

        private void CarregarMatriculas()
        {
            if (!File.Exists("Matriculas.dat"))
            {
                Console.WriteLine("Arquivo Matriculas.dat não encontrado.");
                return;
            }

            string[] linhas = File.ReadAllLines("Matriculas.dat");

            foreach (string linha in linhas)
            {
                if (string.IsNullOrWhiteSpace(linha)) continue;

                string[] dados = linha.Split(';');

                Matricula matricula = new Matricula();
                matricula.setMatriculaAluno(dados[0]);
                matricula.setCodigoDisciplina(dados[1]);
                matricula.setNota1(double.Parse(dados[2]));
                matricula.setNota2(double.Parse(dados[3]));

                SistemaRepository.matriculas.Adicionar(matricula);
            }
        }

        private void SalvarMatriculas()
        {
            int total = SistemaRepository.matriculas.Contar();
            string[] linhas = new string[total];

            No atual = SistemaRepository.matriculas.GetCabeca();
            int i = 0;

            while (atual != null)
            {
                Matricula matricula = (Matricula)atual.GetElemento();

                linhas[i] =
                    $"{matricula.getMatriculaAluno()};{matricula.getCodigoDisciplina()};{matricula.getNota1()};{matricula.getNota2()}";

                atual = atual.GetProximo();
                i++;
            }

            File.WriteAllLines("Matriculas.dat", linhas);
        }
    }
}