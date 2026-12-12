using FitnessApp.Presenter;

namespace FitnessApp.ConsoleApp
{
    /// <summary>
    /// Точка входа консольного приложения.
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            ConsoleView view = new ConsoleView();
            TrainingPresenter presenter = AppBootstrapper.CreatePresenter(view);

            view.Run();
        }
    }
}