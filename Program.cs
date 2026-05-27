namespace TrabalhoN1
{
    class Program
    {
        static void Main(string[] args)
        {
            Controllers.SistemaController sistema = new Controllers.SistemaController();
            sistema.Iniciar();
        }
    }
}