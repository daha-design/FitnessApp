using System;
using System.Collections.Generic;
using System.Linq;
using FitnessApp.Core.Models;
using FitnessApp.Logic.Interfaces;
using FitnessApp.Logic.Mapping;
using FitnessApp.Shared.Dto;

namespace FitnessApp.Logic.Services
{
    /// <summary>
    /// Суперсервис (фасад) и модель для MVP.
    /// Поднимает два сервиса: CRUD и статистику.
    /// </summary>
    public class FitnessFacade : IFitnessFacade
    {
        private readonly ITrainingService _trainingService;
        private readonly IStatisticsService _statisticsService;

        public event EventHandler? TrainingsChanged;

        public FitnessFacade(ITrainingService trainingService, IStatisticsService statisticsService)
        {
            _trainingService = trainingService;
            _statisticsService = statisticsService;
        }

        public List<TrainingDto> GetAllTrainings()
        {
            return _trainingService.GetAllTrainings().Select(DtoMapper.ToDto).ToList();
        }

        public int AddTraining(TrainingDto dto)
        {
            Training training = DtoMapper.ToEntity(dto);
            _trainingService.AddTraining(training);
            OnTrainingsChanged();
            return training.ID;
        }

        public bool UpdateTraining(TrainingDto dto)
        {
            bool updated = _trainingService.UpdateTraining(dto.ID, dto.Name, dto.Date, dto.Duration);
            if (updated)
            {
                OnTrainingsChanged();
            }
            return updated;
        }

        public bool DeleteTraining(int id)
        {
            bool deleted = _trainingService.DeleteTraining(id);
            if (deleted)
            {
                OnTrainingsChanged();
            }
            return deleted;
        }

        public bool AddExercise(ExerciseDto dto)
        {
            bool added = _trainingService.AddExercise(dto.TrainingID, DtoMapper.ToEntity(dto));
            if (added)
            {
                OnTrainingsChanged();
            }
            return added;
        }

        public int GetTotalDuration()
        {
            return _statisticsService.GetTotalDuration();
        }

        public int GetTotalSets()
        {
            return _statisticsService.GetTotalSets();
        }

        private void OnTrainingsChanged()
        {
            TrainingsChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}