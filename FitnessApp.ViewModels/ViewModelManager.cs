using FitnessApp.Logic;
using FitnessApp.Logic.Interfaces;
using Ninject;

namespace FitnessApp.ViewModels
{
    /// <summary>
    /// Менеджер ViewModel. Создаёт контейнер, создаёт ViewModel
    /// и просит менеджер окон показать её (ViewModelFirst).
    /// </summary>
    public class ViewModelManager
    {
        private readonly IViewManager viewManager;
        private readonly IKernel ninjectKernel;

        public ViewModelManager(IViewManager viewManager)
        {
            this.viewManager = viewManager;
            ninjectKernel = new StandardKernel(new SimpleConfigModule());
        }

        public void Start()
        {
            IFitnessFacade facade = ninjectKernel.Get<IFitnessFacade>();
            MainViewModel mainViewModel = new MainViewModel(facade);
            viewManager.Show(mainViewModel);
        }
    }
}