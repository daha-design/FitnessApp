using System;
using System.Collections.Generic;
using FitnessApp.Shared.Dto;

namespace FitnessApp.Shared.Views
{
    /// <summary>
    /// Интерфейс представления (IView).
    /// View генерирует события, Presenter вызывает методы отрисовки.
    /// </summary>
    public interface ITrainingView
    {
        event EventHandler? LoadRequested;
        event EventHandler<TrainingDto>? AddTrainingRequested;
        event EventHandler<TrainingDto>? UpdateTrainingRequested;
        event EventHandler<int>? DeleteTrainingRequested;
        event EventHandler<ExerciseDto>? AddExerciseRequested;
        event EventHandler? StatisticsRequested;

        void ShowTrainings(List<TrainingDto> trainings);
        void ShowStatistics(int totalDuration, int totalSets);
        void ShowMessage(string message);
        void ShowError(string message);
    }
}