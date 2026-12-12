using FitnessApp.Core.Models;
using FitnessApp.DataAccessLayer.Interfaces;

namespace FitnessApp.DataAccessLayer
{
    /// <summary>
    /// Реализация единицы работы. Репозитории (EF или Dapper) внедряются через конструктор.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        public IRepository<Training> Trainings { get; }

        public IRepository<Exercise> Exercises { get; }

        public UnitOfWork(IRepository<Training> trainings, IRepository<Exercise> exercises)
        {
            Trainings = trainings;
            Exercises = exercises;
        }
    }
}