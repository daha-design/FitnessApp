using FitnessApp.Logic;
using FitnessApp.Logic.Interfaces;
using FitnessApp.Shared.Views;
using Ninject;

namespace FitnessApp.Presenter
{
    /// <summary>
    /// Точка сборки: создаёт контейнер Ninject, берёт из него модель
    /// и связывает её с View через Presenter.
    /// </summary>
    public static class AppBootstrapper
    {
        public static TrainingPresenter CreatePresenter(ITrainingView view)
        {
            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            IFitnessFacade model = ninjectKernel.Get<IFitnessFacade>();
            return new TrainingPresenter(view, model);
        }
    }
}