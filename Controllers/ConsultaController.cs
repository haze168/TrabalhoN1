using System;
using TrabalhoN1.Services;
using TrabalhoN1.Views;

namespace TrabalhoN1.Controllers
{
    public class ConsultaController
    {
        private AlunoService alunoService;
        private DisciplinaService disciplinaService;
        private MatriculaService matriculaService;

        private MenuView menuView;
        private ConsoleView consoleView;

        public ConsultaController()
        {
            alunoService = new AlunoService();
            disciplinaService = new DisciplinaService();
            matriculaService = new MatriculaService();

            menuView = new MenuView();
            consoleView = new ConsoleView();
        }

        public void ExecutarSubmenuConsultas()
        {
            bool voltar = false;

            while (!voltar)
            {
                string opcao = menuView.MenuConsultas();

                switch (opcao)
                {
                    case "1":
                        alunoService.ConsultarAlunos();
                        break;

                    case "2":
                        disciplinaService.ConsultarDisciplinas();
                        break;

                    case "3":
                        matriculaService.ConsultarAlunosPorDisciplina();
                        break;

                    case "4":
                        matriculaService.ConsultarDisciplinasPorAluno();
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