using System;
using System.Collections.Generic;
using FitnessApp.Shared.Dto;
using FitnessApp.Shared.Views;

namespace FitnessApp.ConsoleApp
{
    /// <summary>
    /// Консольное представление. Реализует тот же ITrainingView, что и Form1.
    /// </summary>
    public class ConsoleView : ITrainingView
    {
        public event EventHandler? LoadRequested;
        public event EventHandler<TrainingDto>? AddTrainingRequested;
        public event EventHandler<TrainingDto>? UpdateTrainingRequested;
        public event EventHandler<int>? DeleteTrainingRequested;
        public event EventHandler<ExerciseDto>? AddExerciseRequested;
        public event EventHandler? StatisticsRequested;

        /// <summary>
        /// Главный цикл меню.
        /// </summary>
        public void Run()
        {
            while (true)
            {
                PrintMenu();
                string choice = Console.ReadLine() ?? string.Empty;

                switch (choice)
                {
                    case "1": AddTraining(); break;
                    case "2": LoadRequested?.Invoke(this, EventArgs.Empty); break;
                    case "3": UpdateTraining(); break;
                    case "4": DeleteTrainingRequested?.Invoke(this, ReadInt("ID тренировки: ")); break;
                    case "5": AddExercise(); break;
                    case "6": StatisticsRequested?.Invoke(this, EventArgs.Empty); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор!"); break;
                }
            }
        }

        private static void PrintMenu()
        {
            Console.WriteLine("\n===== FITNESS APP =====");
            Console.WriteLine("1. Добавить тренировку");
            Console.WriteLine("2. Показать тренировки");
            Console.WriteLine("3. Изменить тренировку");
            Console.WriteLine("4. Удалить тренировку");
            Console.WriteLine("5. Добавить упражнение");
            Console.WriteLine("6. Статистика");
            Console.WriteLine("0. Выход");
            Console.Write("\nВыберите действие: ");
        }

        // ---------- Генерация событий ----------

        private void AddTraining()
        {
            string name = ReadString("Название: ");
            int duration = ReadInt("Продолжительность (мин): ");

            AddTrainingRequested?.Invoke(this, new TrainingDto
            {
                Name = name,
                Date = DateTime.Now,
                Duration = duration
            });
        }

        private void UpdateTraining()
        {
            int id = ReadInt("ID тренировки: ");
            string name = ReadString("Новое название: ");
            int duration = ReadInt("Новая продолжительность: ");

            UpdateTrainingRequested?.Invoke(this, new TrainingDto
            {
                ID = id,
                Name = name,
                Date = DateTime.Now,
                Duration = duration
            });
        }

        private void AddExercise()
        {
            int trainingId = ReadInt("ID тренировки: ");
            string name = ReadString("Название упражнения: ");
            int sets = ReadInt("Количество подходов: ");
            int repetitions = ReadInt("Количество повторений: ");
            double weight = ReadDouble("Вес (кг): ");

            AddExerciseRequested?.Invoke(this, new ExerciseDto
            {
                TrainingID = trainingId,
                Name = name,
                Sets = sets,
                Repetitions = repetitions,
                Weight = weight
            });
        }

        // ---------- Отрисовка (методы ITrainingView) ----------

        public void ShowTrainings(List<TrainingDto> trainings)
        {
            if (trainings.Count == 0)
            {
                Console.WriteLine("Тренировок пока нет.");
                return;
            }

            foreach (TrainingDto t in trainings)
            {
                Console.WriteLine(
                    $"\nID: {t.ID} | Название: {t.Name} | " +
                    $"Дата: {t.Date.ToShortDateString()} | " +
                    $"Длительность: {t.Duration} мин");

                foreach (ExerciseDto e in t.Exercises)
                {
                    Console.WriteLine(
                        $"  Упражнение: {e.Name}, подходы: {e.Sets}, " +
                        $"повторения: {e.Repetitions}, вес: {e.Weight} кг");
                }
            }
        }

        public void ShowStatistics(int totalDuration, int totalSets)
        {
            Console.WriteLine("Общая продолжительность: " + totalDuration + " минут");
            Console.WriteLine("Общее количество подходов: " + totalSets);
        }

        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        public void ShowError(string message)
        {
            Console.WriteLine(message);
        }

        // ---------- Вспомогательные методы ввода ----------

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;
                Console.WriteLine("Ошибка: введите целое число.");
            }
        }

        private static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double value))
                    return value;
                Console.WriteLine("Ошибка: введите число.");
            }
        }

        private static string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? value = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(value))
                    return value;
                Console.WriteLine("Поле не может быть пустым.");
            }
        }
    }
}