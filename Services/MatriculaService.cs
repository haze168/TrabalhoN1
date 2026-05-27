using System;
using TrabalhoN1.Models;
using TrabalhoN1.DataStructures;

namespace TrabalhoN1.Services
{
    public class MatriculaService
    {
        private AlunoService alunoService = new AlunoService();
        private DisciplinaService disciplinaService = new DisciplinaService();

        public void CadastrarMatricula()
        {
            Console.Clear();
            Console.WriteLine("-- Cadastro de Matrícula --");

            Aluno aluno = null;
            while (aluno == null)
            {
                aluno = alunoService.AlunoPorIdentificacao();
                if (aluno == null) Console.WriteLine("Aluno não encontrado!");
            }

            Disciplina disciplina = null;
            while (disciplina == null)
            {
                disciplina = disciplinaService.DisciplinaPorIdentificacao();
                if (disciplina == null) Console.WriteLine("Disciplina não encontrada!");
            }

            if (EstaMatriculado(aluno.GetMatricula(), disciplina.getCodigo_Disciplina()))
            {
                Console.WriteLine($"\nAluno {aluno.GetNome()} já está matriculado em {disciplina.getNome_Disciplina()}!");
                Pausar();
                return;
            }

            Matricula novaMatricula = new Matricula();
            novaMatricula.setMatriculaAluno(aluno.GetMatricula());
            novaMatricula.setCodigoDisciplina(disciplina.getCodigo_Disciplina());
            novaMatricula.setNota1(0);
            novaMatricula.setNota2(0);

            SistemaRepository.matriculas.Adicionar(novaMatricula);

            Console.WriteLine($"\nAluno {aluno.GetNome()} matriculado em {disciplina.getNome_Disciplina()} com sucesso!");
            Pausar();
        }

        public void AtribuirNota()
        {
            Console.Clear();
            Console.WriteLine("-- Atribuir Notas --");

            Aluno aluno = null;
            while (aluno == null)
            {
                aluno = alunoService.AlunoPorIdentificacao();
                if (aluno == null) Console.WriteLine("Aluno não encontrado!");
            }

            Disciplina disciplina = null;
            while (disciplina == null)
            {
                disciplina = disciplinaService.DisciplinaPorIdentificacao();
                if (disciplina == null) Console.WriteLine("Disciplina não encontrada!");
            }

            Matricula matricula = ObterMatricula(aluno.GetMatricula(), disciplina.getCodigo_Disciplina());

            if (matricula == null)
            {
                Console.WriteLine($"\nAluno {aluno.GetNome()} não está matriculado em {disciplina.getNome_Disciplina()}!");
                Pausar();
                return;
            }

            Console.WriteLine($"\nAluno: {aluno.GetNome()}");
            Console.WriteLine($"Disciplina: {disciplina.getNome_Disciplina()}");
            Console.WriteLine($"Nota mínima para aprovação: {disciplina.getNotaMinima():F1}\n");

            Console.Write("Digite a nota 1: ");
            double.TryParse(Console.ReadLine(), out double nota1);

            Console.Write("Digite a nota 2: ");
            double.TryParse(Console.ReadLine(), out double nota2);

            matricula.setNota1(nota1);
            matricula.setNota2(nota2);

            double media = matricula.CalcularMedia();
            Console.WriteLine($"\nMédia calculada: {media:F1}");

            Console.WriteLine(matricula.Aprovado(disciplina.getNotaMinima()) ? "Situação: APROVADO!" : "Situação: REPROVADO!");
            Console.WriteLine("\nNotas atribuídas com sucesso!");

            Pausar();
        }

        public void ConsultarAlunosPorDisciplina()
        {
            Console.Clear();
            Console.WriteLine("-- Alunos da Disciplina --\n");

            Disciplina disciplina = null;
            while (disciplina == null)
            {
                disciplina = disciplinaService.DisciplinaPorIdentificacao();
                if (disciplina == null) Console.WriteLine("Disciplina não encontrada!");
            }

            Console.WriteLine($"\nDisciplina: {disciplina.getNome_Disciplina()} (Código: {disciplina.getCodigo_Disciplina()})");
            Console.WriteLine($"Nota mínima: {disciplina.getNotaMinima():F1}\n");
            Console.WriteLine(new string('=', 60));

            bool encontrou = false;

            No atual = SistemaRepository.matriculas.GetCabeca();
            while (atual != null)
            {
                Matricula matricula = (Matricula)atual.GetElemento();

                if (matricula.getCodigoDisciplina() == disciplina.getCodigo_Disciplina())
                {
                    encontrou = true;

                    Aluno aluno = alunoService.AlunoPorMatricula(matricula.getMatriculaAluno());

                    if (aluno != null)
                    {
                        Console.WriteLine($"\nAluno: {aluno.GetNome()} (Matrícula: {aluno.GetMatricula()})");
                        Console.WriteLine($"Nota 1: {matricula.getNota1():F1}");
                        Console.WriteLine($"Nota 2: {matricula.getNota2():F1}");
                        Console.WriteLine($"Média: {matricula.CalcularMedia():F1}");

                        Console.WriteLine(
                            matricula.Aprovado(disciplina.getNotaMinima())
                                ? "Situação: APROVADO"
                                : "Situação: REPROVADO"
                        );

                        Console.WriteLine(new string('-', 40));
                    }
                }

                atual = atual.GetProximo();
            }

            if (!encontrou)
                Console.WriteLine("\nNenhum aluno matriculado nesta disciplina.");

            Pausar();
        }

        public void ConsultarDisciplinasPorAluno()
        {
            Console.Clear();
            Console.WriteLine("-- Disciplinas do Aluno --\n");

            Aluno aluno = null;
            while (aluno == null)
            {
                aluno = alunoService.AlunoPorIdentificacao();
                if (aluno == null) Console.WriteLine("Aluno não encontrado!");
            }

            Console.WriteLine($"Aluno: {aluno.GetNome()}\n");
            Console.WriteLine(new string('=', 60));

            bool encontrou = false;

            No atual = SistemaRepository.matriculas.GetCabeca();
            while (atual != null)
            {
                Matricula matricula = (Matricula)atual.GetElemento();

                if (matricula.getMatriculaAluno() == aluno.GetMatricula())
                {
                    encontrou = true;

                    Disciplina disciplina = disciplinaService.DisciplinaPorCodigo(matricula.getCodigoDisciplina());

                    if (disciplina != null)
                    {
                        Console.WriteLine($"\nDisciplina: {disciplina.getNome_Disciplina()} (Código: {disciplina.getCodigo_Disciplina()})");
                        Console.WriteLine($"Nota 1: {matricula.getNota1():F1}");
                        Console.WriteLine($"Nota 2: {matricula.getNota2():F1}");
                        Console.WriteLine($"Média: {matricula.CalcularMedia():F1}");

                        Console.WriteLine(
                            matricula.Aprovado(disciplina.getNotaMinima())
                                ? "Situação: APROVADO"
                                : "Situação: REPROVADO"
                        );

                        Console.WriteLine(new string('-', 40));
                    }
                }

                atual = atual.GetProximo();
            }

            if (!encontrou)
                Console.WriteLine("\nAluno não está matriculado em nenhuma disciplina.");

            Pausar();
        }

        public Matricula ObterMatricula(string matriculaAluno, string codigoDisciplina)
        {
            No atual = SistemaRepository.matriculas.GetCabeca();

            while (atual != null)
            {
                Matricula matricula = (Matricula)atual.GetElemento();

                if (matricula.getMatriculaAluno() == matriculaAluno &&
                    matricula.getCodigoDisciplina() == codigoDisciplina)
                    return matricula;

                atual = atual.GetProximo();
            }

            return null;
        }

        public bool EstaMatriculado(string matriculaAluno, string codigoDisciplina)
        {
            return ObterMatricula(matriculaAluno, codigoDisciplina) != null;
        }

        private void Pausar()
        {
            Console.WriteLine("\nPressione qualquer tecla para continuar.");
            Console.ReadKey();
        }
    }
}