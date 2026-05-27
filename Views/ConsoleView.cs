using System;

namespace TrabalhoN1.Views
{
    public class ConsoleView
    {
        public void MostrarMensagem(string mensagem)
        {
            Console.WriteLine(mensagem);
        }

        public void Pausar()
        {
            Console.WriteLine("\nPressione qualquer tecla para continuar.");
            Console.ReadKey();
        }
    }
}