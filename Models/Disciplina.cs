using System;

namespace TrabalhoN1.Models
{
    public class Disciplina
    {
        private string codigo_disciplina;
        private string nome_disciplina;
        private double notaMinima;

        public string getCodigo_Disciplina() => codigo_disciplina;
        public void setCodigo_Disciplina(string codigo_disciplina) => this.codigo_disciplina = codigo_disciplina;

        public string getNome_Disciplina() => nome_disciplina;
        public void setNome_Disciplina(string nome_disciplina) => this.nome_disciplina = nome_disciplina;

        public double getNotaMinima() => notaMinima;
        public void SetNotaMinima(double notaMinima) => this.notaMinima = notaMinima;

        public void ExibirDados()
        {
            Console.WriteLine($"Código: {codigo_disciplina}");
            Console.WriteLine($"Disciplina: {nome_disciplina}");
            Console.WriteLine($"Nota mínima: {notaMinima:F1}");
            Console.WriteLine(new string('-', 40));
        }
    }
}