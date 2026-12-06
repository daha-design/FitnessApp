using System;
using System.Collections.Generic;
using System.Linq;
using FitnessApp.Core.Models;
using FitnessApp.DataAccessLayer.Interfaces;

namespace FitnessApp.Logic.Services
{
    /// <summary>
    /// Сервис бизнес-логики для управления тренировками и упражнениями.
    /// </summary>
    public class TrainingService
    {
        private readonly IRepository<Training> _repository;
        private readonly IRepository<Exercise> _exerciseRepository;

        /// <summary>
        /// Инициализирует сервис. Репозитории внедряются через конструктор.
        /// </summary>
        public TrainingService(IRepository<Training> repository, IRepository<Exercise> exerciseRepository)
        {
            _repository = repository;
            _exerciseRepository = exerciseRepository;
        }

        /// <summary>
        /// Добавляет тренировку. ID назначает база данных.
        /// </summary>
        public void AddTraining(Training training)
        {
            training.ID = 0;
            _repository.Add(training);
        }

        /// <summary>
        /// Обновляет тренировку.
        /// </summary>
        public bool UpdateTraining(int id, string name, DateTime date, int duration)
        {
            var training = _repository.ReadById(id);
            if (training == null)
            {
                return false;
            }

            training.Name = name;
            training.Date = date;
            training.Duration = duration;
            _repository.Update(training);
            return true;
        }

        /// <summary>
        /// Удаляет тренировку и её упражнения.
        /// </summary>
        public bool DeleteTraining(int id)
        {
            var training = _repository.ReadById(id);
            if (training == null)
            {
                return false;
            }

            foreach (Exercise exercise in GetExercises(id))
            {
                _exerciseRepository.Delete(exercise);
            }

            _repository.Delete(training);
            return true;
        }

        /// <summary>
        /// Возвращает все тренировки вместе с упражнениями.
        /// </summary>
        public IEnumerable<Training> GetAllTrainings()
        {
            List<Training> trainings = _repository.ReadAll().ToList();
            List<Exercise> exercises = _exerciseRepository.ReadAll().ToList();

            foreach (Training training in trainings)
            {
                training.Exercises = exercises.Where(e => e.TrainingID == training.ID).ToList();
            }

            return trainings;
        }

        /// <summary>
        /// Добавляет упражнение к тренировке.
        /// </summary>
        public bool AddExercise(int trainingId, Exercise exercise)
        {
            var training = _repository.ReadById(trainingId);
            if (training == null)
            {
                return false;
            }

            exercise.ID = 0;
            exercise.TrainingID = trainingId;
            _exerciseRepository.Add(exercise);
            return true;
        }

        private List<Exercise> GetExercises(int trainingId)
        {
            return _exerciseRepository.ReadAll().Where(e => e.TrainingID == trainingId).ToList();
        }
    }
}