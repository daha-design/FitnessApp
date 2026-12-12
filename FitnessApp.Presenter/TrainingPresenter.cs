using System;
using FitnessApp.Logic.Interfaces;
using FitnessApp.Shared.Dto;
using FitnessApp.Shared.Views;

namespace FitnessApp.Presenter
{
    /// <summary>
    /// Presenter. Подписан на события View и Model,
    /// работает с ними только через интерфейсы.
    /// </summary>
    public class TrainingPresenter
    {
        private readonly ITrainingView _view;
        private readonly IFitnessFacade _model;

        public TrainingPresenter(ITrainingView view, IFitnessFacade model)
        {
            _view = view;
            _model = model;

            // События View
            _view.LoadRequested += OnLoadRequested;
            _view.AddTrainingRequested += OnAddTrainingRequested;
            _view.UpdateTrainingRequested += OnUpdateTrainingRequested;
            _view.DeleteTrainingRequested += OnDeleteTrainingRequested;
            _view.AddExerciseRequested += OnAddExerciseRequested;
            _view.StatisticsRequested += OnStatisticsRequested;

            // События Model
            _model.TrainingsChanged += OnTrainingsChanged;
        }

        private void OnLoadRequested(object? sender, EventArgs e)
        {
            Execute(RefreshTrainings);
        }

        private void OnAddTrainingRequested(object? sender, TrainingDto dto)
        {
            Execute(() =>
            {
                int id = _model.AddTraining(dto);
                _view.ShowMessage("Тренировка добавлена! ID: " + id);
            });
        }

        private void OnUpdateTrainingRequested(object? sender, TrainingDto dto)
        {
            Execute(() =>
            {
                if (_model.UpdateTraining(dto))
                    _view.ShowMessage("Данные обновлены!");
                else
                    _view.ShowError("Тренировка с таким ID не найдена!");
            });
        }

        private void OnDeleteTrainingRequested(object? sender, int id)
        {
            Execute(() =>
            {
                if (_model.DeleteTraining(id))
                    _view.ShowMessage("Тренировка удалена!");
                else
                    _view.ShowError("Тренировка с таким ID не найдена!");
            });
        }

        private void OnAddExerciseRequested(object? sender, ExerciseDto dto)
        {
            Execute(() =>
            {
                if (_model.AddExercise(dto))
                    _view.ShowMessage("Упражнение добавлено!");
                else
                    _view.ShowError("Тренировка с таким ID не найдена!");
            });
        }

        private void OnStatisticsRequested(object? sender, EventArgs e)
        {
            Execute(() => _view.ShowStatistics(_model.GetTotalDuration(), _model.GetTotalSets()));
        }

        /// <summary>
        /// Model сообщила, что данные изменились: перерисовываем View.
        /// </summary>
        private void OnTrainingsChanged(object? sender, EventArgs e)
        {
            Execute(RefreshTrainings);
        }

        private void RefreshTrainings()
        {
            _view.ShowTrainings(_model.GetAllTrainings());
        }

        private void Execute(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                _view.ShowError("Ошибка: " + ex.Message);
            }
        }
    }
}