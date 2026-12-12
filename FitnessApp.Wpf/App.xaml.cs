using System.Windows;
using FitnessApp.ViewModels;

namespace FitnessApp.Wpf
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ViewManager viewManager = new ViewManager();
            viewManager.Register<MainViewModel>(() => new MainView());

            ViewModelManager viewModelManager = new ViewModelManager(viewManager);
            viewModelManager.Start();
        }
    }
}