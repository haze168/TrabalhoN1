using System;
using TrabalhoN1.Models;
using TrabalhoN1.DataStructures;

namespace TrabalhoN1.Services
{
    public class DisciplinaService
    {
        public void CadastrarDisciplina()
        {
            Console.Clear();
            Console.WriteLine("-- Cadastro de Disciplina --");

            Console.Write("Nome da disciplina: ");
            string nome = Console.ReadLine();

            Console.Write("Nota mínima: ");
            double.TryParse(Console.ReadLine(), out double notaMinima);

            string codigo = GerarCodigoDis();

            Disciplina disciplina = new Disciplina();
            disciplina.setCodigo_Disciplina(codigo);
            disciplina.setNome_Disciplina(nome);
            disciplina.SetNotaMinima(notaMinima);

            SistemaRepository.disciplinas.Adicionar(disciplina);

            Console.WriteLine("\nDisciplina cadastrada!");
            Console.WriteLine($"Código: {codigo}");

            Pausar();
        }

        public void ConsultarDisciplinas()
        {
            Console.Clear();
            Console.WriteLine("-- Lista de Disciplinas --\n");

            if (SistemaRepository.disciplinas.Contar() == 0)
            {
                Console.WriteLine("Nenhuma disciplina cadastrada.");
                Pausar();
                return;
            }

            No atual = SistemaRepository.disciplinas.GetCabeca();

            while (atual != null)
            {
                Disciplina disciplina = (Disciplina)atual.GetElemento();
                disciplina.ExibirDados();
                atual = atual.GetProximo();
            }

            Pausar();
        }

        public Disciplina DisciplinaPorCodigo(string codigo)
        {
            No atual = SistemaRepository.disciplinas.GetCabeca();

            while (atual != null)
            {
                Disciplina disciplina = (Disciplina)atual.GetElemento();

                if (disciplina.getCodigo_Disciplina() == codigo)
                    return disciplina;

                atual = atual.GetProximo();
            }

            return null;
        }

        public Disciplina DisciplinaPorIdentificacao()
        {
            Console.Write("Digite nome ou código da disciplina: ");
            string identificacao = Console.ReadLine();

            No atual = SistemaRepository.disciplinas.GetCabeca();

            while (atual != null)
            {
                Disciplina disciplina = (Disciplina)atual.GetElemento();

                if (disciplina.getCodigo_Disciplina() == identificacao)
                    return disciplina;

                atual = atual.GetProximo();
            }

            atual = SistemaRepository.disciplinas.GetCabeca();

            while (atual != null)
            {
                Disciplina disciplina = (Disciplina)atual.GetElemento();

                if (disciplina.getNome_Disciplina().Equals(identificacao, StringComparison.OrdinalIgnoreCase))
                    return disciplina;

                atual = atual.GetProximo();
            }

            return null;
        }

        private string GerarCodigoDis()
        {
            if (SistemaRepository.disciplinas.Contar() == 0)
                return "D001";

            int maiorCodigo = 0;

            No atual = SistemaRepository.disciplinas.GetCabeca();

            while (atual != null)
            {
                Disciplina disciplina = (Disciplina)atual.GetElemento();

                int numero = int.Parse(disciplina.getCodigo_Disciplina().Substring(1));

                if (numero > maiorCodigo)
                    maiorCodigo = numero;

                atual = atual.GetProximo();
            }

            return $"D{(maiorCodigo + 1):D3}";
        }

        private void Pausar()
        {
            Console.WriteLine("\nPressione qualquer tecla para continuar.");
            Console.ReadKey();
        }
    }
}