using System;
using System.Collections.Generic;
using FitnessApp.Core.Models;

namespace FitnessApp.Logic.Interfaces
{
    /// <summary>
    /// Основной сервис: CRUD-операции с тренировками и упражнениями.
    /// </summary>
    public interface ITrainingService
    {
        void AddTraining(Training training);
        bool UpdateTraining(int id, string name, DateTime date, int duration);
        bool DeleteTraining(int id);
        IEnumerable<Training> GetAllTrainings();
        bool AddExercise(int trainingId, Exercise exercise);
    }
}
