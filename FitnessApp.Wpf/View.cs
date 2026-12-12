using System.Windows;
using FitnessApp.ViewModels;

namespace FitnessApp.Wpf
{
    /// <summary>
    /// Базовый класс всех окон. Задаёт DataContext.
    /// </summary>
    public class View : Window
    {
        public void Bind(ViewModel viewModel)
        {
            DataContext = viewModel;
        }
    }
}