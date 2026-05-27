using System;

namespace TrabalhoN1.Models
{
    public class Aluno
    {
        private string matricula;
        private string nome;
        private int idade;

        public string GetMatricula() => matricula;
        public void SetMatricula(string matricula) => this.matricula = matricula;

        public string GetNome() => nome;
        public void SetNome(string nome) => this.nome = nome;

        public int GetIdade() => idade;
        public void SetIdade(int idade) => this.idade = idade;

        public void ExibirDados()
        {
            Console.WriteLine($"Matrícula: {matricula}");
            Console.WriteLine($"Nome: {nome}");
            Console.WriteLine($"Idade: {idade}");
            Console.WriteLine(new string('-', 40));
        }
    }
}