using System;
using TrabalhoN1.Services;
using TrabalhoN1.Views;

namespace TrabalhoN1.Controllers
{
    public class SistemaController
    {
        private CadastroController cadastroController;
        private ConsultaController consultaController;
        private ArquivoService arquivoService;

        private MenuView menuView;
        private ConsoleView consoleView;

        public SistemaController()
        {
            cadastroController = new CadastroController();
            consultaController = new ConsultaController();
            arquivoService = new ArquivoService();

            menuView = new MenuView();
            consoleView = new ConsoleView();
        }

        public void Iniciar()
        {
            consoleView.MostrarMensagem("-- Sistema de Notas --");

            arquivoService.CarregarDados();

            ExecutarMenu();
        }

        private void ExecutarMenu()
        {
            bool executando = true;

            while (executando)
            {
                string opcao = menuView.MenuPrincipal();

                switch (opcao)
                {
                    case "1":
                        consultaController.ExecutarSubmenuConsultas();
                        break;

                    case "2":
                        cadastroController.ExecutarSubmenuCadastros();
                        break;

                    case "3":
                        arquivoService.SalvarDados();
                        consoleView.Pausar();
                        break;

                    case "4":
                        executando = Sair();
                        break;

                    default:
                        consoleView.MostrarMensagem("Opção inválida!");
                        consoleView.Pausar();
                        break;
                }
            }
        }

        private bool Sair()
        {
            Console.Clear();

            consoleView.MostrarMensagem("-- Finalizado!! --");

            consoleView.MostrarMensagem("Salvar alterações? (S/N)");

            string resposta = Console.ReadLine();

            if (resposta.ToUpper() == "S")
            {
                arquivoService.SalvarDados();
            }

            consoleView.MostrarMensagem("Programa finalizado.");

            return false;
        }
    }
}