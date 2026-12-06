using System.Linq;
using FitnessApp.Core.Models;
using FitnessApp.DataAccessLayer.Interfaces;

namespace FitnessApp.Logic.Services
{
    /// <summary>
    /// Сервис статистики (вынесен отдельно по принципу S из SOLID).
    /// </summary>
    public class TrainingStatisticsService
    {
        private readonly IRepository<Training> _repository;
        private readonly IRepository<Exercise> _exerciseRepository;

        public TrainingStatisticsService(IRepository<Training> repository, IRepository<Exercise> exerciseRepository)
        {
            _repository = repository;
            _exerciseRepository = exerciseRepository;
        }

        /// <summary>
        /// Общая продолжительность всех тренировок в минутах.
        /// </summary>
        public int GetTotalDuration()
        {
            return _repository.ReadAll().Sum(t => t.Duration);
        }

        /// <summary>
        /// Общее количество подходов во всех упражнениях.
        /// </summary>
        public int GetTotalSets()
        {
            return _exerciseRepository.ReadAll().Sum(e => e.Sets);
        }
    }
}