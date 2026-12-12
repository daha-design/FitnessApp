using System;
using System.Collections.Generic;
using FitnessApp.ViewModels;

namespace FitnessApp.Wpf
{
    /// <summary>
    /// Менеджер окон. Подбирает окно под ViewModel и показывает его.
    /// </summary>
    public class ViewManager : IViewManager
    {
        private readonly List<Func<ViewModel, View?>> factories = new List<Func<ViewModel, View?>>();

        /// <summary>
        /// Регистрирует, какое окно создавать для ViewModel указанного типа.
        /// </summary>
        public void Register<TViewModel>(Func<View> createView) where TViewModel : ViewModel
        {
            factories.Add(viewModel => viewModel is TViewModel ? createView() : null);
        }

        public void Show(ViewModel viewModel)
        {
            foreach (Func<ViewModel, View?> factory in factories)
            {
                View? view = factory(viewModel);
                if (view != null)
                {
                    view.Bind(viewModel);
                    view.Show();
                    return;
                }
            }

            throw new InvalidOperationException("Для этой ViewModel не зарегистрировано окно.");
        }
    }
}