using System;
using System.Collections.Generic;
using FitnessApp.Shared.Dto;

namespace FitnessApp.Logic.Interfaces
{
    /// <summary>
    /// Суперсервис (фасад). В MVP это интерфейс модели (IModel).
    /// Наружу отдаёт только DTO, об изменениях данных сообщает событием.
    /// </summary>
    public interface IFitnessFacade
    {
        /// <summary>
        /// Срабатывает, когда данные тренировок изменились.
        /// </summary>
        event EventHandler? TrainingsChanged;

        List<TrainingDto> GetAllTrainings();
        int AddTraining(TrainingDto dto);
        bool UpdateTraining(TrainingDto dto);
        bool DeleteTraining(int id);
        bool AddExercise(ExerciseDto dto);
        int GetTotalDuration();
        int GetTotalSets();
    }
}