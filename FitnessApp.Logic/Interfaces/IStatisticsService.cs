namespace FitnessApp.Logic.Interfaces
{
    /// <summary>
    /// Бизнес-функции: расчёт статистики.
    /// </summary>
    public interface IStatisticsService
    {
        int GetTotalDuration();
        int GetTotalSets();
    }
}
