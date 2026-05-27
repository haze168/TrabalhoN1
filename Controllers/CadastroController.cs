using System;
using TrabalhoN1.Services;
using TrabalhoN1.Views;

namespace TrabalhoN1.Controllers
{
    public class CadastroController
    {
        private AlunoService alunoService;
        private DisciplinaService disciplinaService;
        private MatriculaService matriculaService;

        private MenuView menuView;
        private ConsoleView consoleView;

        public CadastroController()
        {
            alunoService = new AlunoService();
            disciplinaService = new DisciplinaService();
            matriculaService = new MatriculaService();

            menuView = new MenuView();
            consoleView = new ConsoleView();
        }

        public void ExecutarSubmenuCadastros()
        {
            bool voltar = false;

            while (!voltar)
            {
                string opcao = menuView.MenuCadastros();

                switch (opcao)
                {
                    case "1":
                        alunoService.CadastrarAluno();
                        break;

                    case "2":
                        disciplinaService.CadastrarDisciplina();
                        break;

                    case "3":
                        matriculaService.CadastrarMatricula();
                        break;

                    case "4":
                        matriculaService.AtribuirNota();
                        break;

                    case "0":
                        voltar = true;
                        break;

                    default:
                        consoleView.MostrarMensagem("Opção inválida!");
                        consoleView.Pausar();
                        break;
                }
            }
        }
    }
}