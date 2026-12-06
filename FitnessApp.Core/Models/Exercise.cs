using FitnessApp.Core.Interfaces;

namespace FitnessApp.Core.Models
{
    /// <summary>
    /// Представляет упражнение в составе тренировки.
    /// </summary>
    public class Exercise : IDomainObject
    {
        /// <summary>
        /// Уникальный идентификатор упражнения (первичный ключ).
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Идентификатор тренировки, к которой относится упражнение (внешний ключ).
        /// </summary>
        public int TrainingID { get; set; }

        /// <summary>
        /// Название упражнения.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Количество подходов.
        /// </summary>
        public int Sets { get; set; }

        /// <summary>
        /// Количество повторений.
        /// </summary>
        public int Repetitions { get; set; }

        /// <summary>
        /// Рабочий вес в килограммах.
        /// </summary>
        public double Weight { get; set; }

        /// <summary>
        /// Создаёт новое упражнение.
        /// </summary>
        public Exercise(string name, int sets, int repetitions, double weight)
        {
            Name = name;
            Sets = sets;
            Repetitions = repetitions;
            Weight = weight;
        }

        /// <summary>
        /// Пустой конструктор для Entity Framework.
        /// </summary>
        public Exercise()
        {
            Name = string.Empty;
        }
    }
}