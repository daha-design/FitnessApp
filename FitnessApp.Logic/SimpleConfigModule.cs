using FitnessApp.Core.Models;
using FitnessApp.DataAccessLayer.DapperRepo;
using FitnessApp.DataAccessLayer.EF;
using FitnessApp.DataAccessLayer.Interfaces;
using FitnessApp.Logic.Services;
using Ninject.Modules;

namespace FitnessApp.Logic
{
    /// <summary>
    /// Регистрация зависимостей. Репозитории живут как Singleton.
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        private const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=FitnessDatabase;Trusted_Connection=True;TrustServerCertificate=True;";

        /// <summary>
        /// false означает EF, true означает Dapper.
        /// </summary>
        private const bool UseDapper = false;

        public override void Load()
        {
            if (UseDapper)
            {
                Bind<IRepository<Training>>().To<DapperRepository<Training>>()
                    .InSingletonScope()
                    .WithConstructorArgument("connectionString", ConnectionString);

                Bind<IRepository<Exercise>>().To<DapperRepository<Exercise>>()
                    .InSingletonScope()
                    .WithConstructorArgument("connectionString", ConnectionString);
            }
            else
            {
                Bind<FitnessDbContext>().ToSelf()
                    .InSingletonScope()
                    .WithConstructorArgument("connectionString", ConnectionString);

                Bind<IRepository<Training>>().To<EntityRepository<Training>>().InSingletonScope();
                Bind<IRepository<Exercise>>().To<EntityRepository<Exercise>>().InSingletonScope();
            }

            Bind<TrainingService>().ToSelf().InSingletonScope();
            Bind<TrainingStatisticsService>().ToSelf().InSingletonScope();
        }
    }
}