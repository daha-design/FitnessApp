using System;
using System.Collections.Generic;
using System.Linq;
using FitnessApp.Core.Models;
using FitnessApp.DataAccessLayer.Interfaces;
using FitnessApp.Logic.Interfaces;

namespace FitnessApp.Logic.Services
{
    /// <summary>
    /// Основной сервис: CRUD тренировок и упражнений.
    /// </summary>
    public class TrainingService : ITrainingService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TrainingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void AddTraining(Training training)
        {
            training.ID = 0;
            _unitOfWork.Trainings.Add(training);
        }

        public bool UpdateTraining(int id, string name, DateTime date, int duration)
        {
            var training = _unitOfWork.Trainings.ReadById(id);
            if (training == null)
            {
                return false;
            }

            training.Name = name;
            training.Date = date;
            training.Duration = duration;
            _unitOfWork.Trainings.Update(training);
            return true;
        }

        public bool DeleteTraining(int id)
        {
            var training = _unitOfWork.Trainings.ReadById(id);
            if (training == null)
            {
                return false;
            }

            foreach (Exercise exercise in GetExercises(id))
            {
                _unitOfWork.Exercises.Delete(exercise);
            }

            _unitOfWork.Trainings.Delete(training);
            return true;
        }

        public IEnumerable<Training> GetAllTrainings()
        {
            List<Training> trainings = _unitOfWork.Trainings.ReadAll().ToList();
            List<Exercise> exercises = _unitOfWork.Exercises.ReadAll().ToList();

            foreach (Training training in trainings)
            {
                training.Exercises = exercises.Where(e => e.TrainingID == training.ID).ToList();
            }

            return trainings;
        }

        public bool AddExercise(int trainingId, Exercise exercise)
        {
            var training = _unitOfWork.Trainings.ReadById(trainingId);
            if (training == null)
            {
                return false;
            }

            exercise.ID = 0;
            exercise.TrainingID = trainingId;
            _unitOfWork.Exercises.Add(exercise);
            return true;
        }

        private List<Exercise> GetExercises(int trainingId)
        {
            return _unitOfWork.Exercises.ReadAll().Where(e => e.TrainingID == trainingId).ToList();
        }
    }
}