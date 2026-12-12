using System.Linq;
using FitnessApp.DataAccessLayer.Interfaces;
using FitnessApp.Logic.Interfaces;

namespace FitnessApp.Logic.Services
{
    /// <summary>
    /// Бизнес-функции: статистика по тренировкам.
    /// </summary>
    public class TrainingStatisticsService : IStatisticsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TrainingStatisticsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public int GetTotalDuration()
        {
            return _unitOfWork.Trainings.ReadAll().Sum(t => t.Duration);
        }

        public int GetTotalSets()
        {
            return _unitOfWork.Exercises.ReadAll().Sum(e => e.Sets);
        }
    }
}