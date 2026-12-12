using FitnessApp.Core.Models;

namespace FitnessApp.DataAccessLayer.Interfaces
{
    /// <summary>
    /// Единица работы. Абстракция над репозиториями двух сущностей:
    /// даёт единую точку доступа к тренировкам и упражнениям.
    /// </summary>
    public interface IUnitOfWork
    {
        /// <summary>
        /// Репозиторий тренировок.
        /// </summary>
        IRepository<Training> Trainings { get; }

        /// <summary>
        /// Репозиторий упражнений.
        /// </summary>
        IRepository<Exercise> Exercises { get; }
    }
}
