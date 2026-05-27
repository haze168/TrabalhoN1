using System;

namespace TrabalhoN1.Models
{
    public class Matricula
    {
        private string matriculaAluno;
        private string codigoDisciplina;
        private double nota1;
        private double nota2;

        public string getMatriculaAluno() => matriculaAluno;
        public void setMatriculaAluno(string matriculaAluno) => this.matriculaAluno = matriculaAluno;

        public string getCodigoDisciplina() => codigoDisciplina;
        public void setCodigoDisciplina(string codigoDisciplina) => this.codigoDisciplina = codigoDisciplina;

        public double getNota1() => nota1;
        public void setNota1(double nota1) => this.nota1 = nota1;

        public double getNota2() => nota2;
        public void setNota2(double nota2) => this.nota2 = nota2;

        public double CalcularMedia() => (nota1 + nota2) / 2;

        public bool Aprovado(double notaMinima) => CalcularMedia() >= notaMinima;

        public void ExibirDados()
        {
            Console.WriteLine($"Matrícula do aluno: {matriculaAluno}");
            Console.WriteLine($"Código da disciplina: {codigoDisciplina}");
            Console.WriteLine($"Nota 1: {nota1:F1}");
            Console.WriteLine($"Nota 2: {nota2:F1}");
            Console.WriteLine($"Média: {CalcularMedia():F1}");
            Console.WriteLine(new string('-', 40));
        }
    }
}