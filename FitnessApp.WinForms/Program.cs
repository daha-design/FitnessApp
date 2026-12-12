using System;
using System.Windows.Forms;
using FitnessApp.Presenter;

namespace FitnessApp.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Form1 form = new Form1();
            TrainingPresenter presenter = AppBootstrapper.CreatePresenter(form);

            Application.Run(form);
        }
    }
}