using System;
using System.Drawing;
using System.Windows.Forms;
using Ninject;
using FitnessApp.Core.Models;
using FitnessApp.Logic.Services;
using FitnessApp.Logic;

namespace FitnessApp.WinForms
{
    /// <summary>
    /// Главное окно приложения для управления тренировками.
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// Сервис бизнес-логики, полученный через IoC-контейнер.
        /// </summary>
        private readonly TrainingService service;

        /// <summary>
        /// Сервис статистики, полученный через IoC-контейнер.
        /// </summary>
        private readonly TrainingStatisticsService statistics;

        private TextBox txtId = new TextBox();
        private TextBox txtName = new TextBox();
        private TextBox txtDuration = new TextBox();
        private TextBox txtExercise = new TextBox();
        private TextBox txtSets = new TextBox();
        private TextBox txtRepetitions = new TextBox();
        private TextBox txtWeight = new TextBox();

        private ListBox lstTrainings = new ListBox();

        /// <summary>
        /// Инициализирует новый экземпляр главного окна.
        /// </summary>
        public Form1()
        {
            // 1. Создаем ядро Ninject с модулем из проекта Logic
            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());

            // 2. Достаем готовые сервисы из контейнера
            service = ninjectKernel.Get<TrainingService>();
            statistics = ninjectKernel.Get<TrainingStatisticsService>();

            Text = "Fitness App";
            Size = new Size(600, 650);
            StartPosition = FormStartPosition.CenterScreen;

            AutoScaleMode = AutoScaleMode.Font;

            CreateInterface();
        }

        /// <summary>
        /// Создает и размещает все элементы управления на форме.
        /// </summary>
        private void CreateInterface()
        {
            int y = 20;

            AddLabel("ID тренировки:", 20, y);
            txtId = AddTextBox(180, y);

            y += 40;
            AddLabel("Название:", 20, y);
            txtName = AddTextBox(180, y);

            y += 40;
            AddLabel("Продолжительность:", 20, y);
            txtDuration = AddTextBox(180, y);

            y += 45;
            AddButton("Добавить тренировку", 20, y, AddTraining);
            AddButton("Изменить тренировку", 230, y, UpdateTraining);

            y += 45;
            AddButton("Удалить тренировку", 20, y, DeleteTraining);
            AddButton("Показать тренировки", 230, y, ShowTrainings);

            y += 55;
            AddLabel("Название упражнения:", 20, y);
            txtExercise = AddTextBox(180, y);

            y += 40;
            AddLabel("Подходы:", 20, y);
            txtSets = AddTextBox(180, y);

            y += 40;
            AddLabel("Повторения:", 20, y);
            txtRepetitions = AddTextBox(180, y);

            y += 40;
            AddLabel("Вес (кг):", 20, y);
            txtWeight = AddTextBox(180, y);

            y += 45;
            AddButton("Добавить упражнение", 20, y, AddExercise);

            y += 45;
            AddButton("Статистика", 20, y, ShowStatistics);

            lstTrainings.Location = new Point(20, y + 45);
            lstTrainings.Size = new Size(540, 150);

            Controls.Add(lstTrainings);
        }

        /// <summary>
        /// Создает текстовую подпись (Label) на форме.
        /// </summary>
        private void AddLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.Size = new Size(160, 25);
            Controls.Add(label);
        }

        /// <summary>
        /// Создает текстовое поле (TextBox) на форме.
        /// </summary>
        private TextBox AddTextBox(int x, int y)
        {
            TextBox box = new TextBox();
            box.Location = new Point(x, y);
            box.Size = new Size(200, 25);
            Controls.Add(box);
            return box;
        }

        /// <summary>
        /// Создает кнопку и привязывает к ней обработчик нажатия.
        /// </summary>
        private void AddButton(string text, int x, int y, Action action)
        {
            Button button = new Button();
            button.Text = text;
            button.Left = x;
            button.Top = y;
            button.Size = new Size(200, 30);

            button.Click += (sender, e) => action();
            Controls.Add(button);
        }

        /// <summary>
        /// Добавляет новую тренировку на основе введенных данных.
        /// ID назначается базой данных автоматически.
        /// </summary>
        private void AddTraining()
        {
            if (!int.TryParse(txtDuration.Text, out int duration) ||
                string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Проверьте введённые данные!");
                return;
            }

            Training training = new Training(0, txtName.Text, DateTime.Now, duration);
            service.AddTraining(training);

            txtId.Text = training.ID.ToString();
            MessageBox.Show($"Тренировка добавлена! ID: {training.ID}");
            ShowTrainings();
        }

        /// <summary>
        /// Изменяет данные существующей тренировки.
        /// </summary>
        private void UpdateTraining()
        {
            if (!int.TryParse(txtId.Text, out int id) ||
                !int.TryParse(txtDuration.Text, out int duration) ||
                string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Проверьте введённые данные!");
                return;
            }

            bool updated = service.UpdateTraining(id, txtName.Text, DateTime.Now, duration);

            if (updated)
            {
                MessageBox.Show("Данные обновлены!");
                ShowTrainings();
            }
            else
            {
                MessageBox.Show("Тренировка с таким ID не найдена!");
            }
        }

        /// <summary>
        /// Удаляет тренировку по введенному ID.
        /// </summary>
        private void DeleteTraining()
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Введите корректный ID!");
                return;
            }

            bool deleted = service.DeleteTraining(id);

            if (deleted)
            {
                MessageBox.Show("Тренировка удалена!");
                ShowTrainings();
            }
            else
            {
                MessageBox.Show("Тренировка с таким ID не найдена!");
            }
        }

        /// <summary>
        /// Добавляет новое упражнение к указанной тренировке.
        /// </summary>
        private void AddExercise()
        {
            if (!int.TryParse(txtId.Text, out int id) ||
                !int.TryParse(txtSets.Text, out int sets) ||
                !int.TryParse(txtRepetitions.Text, out int reps) ||
                !double.TryParse(txtWeight.Text,
                    System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double weight) ||
                string.IsNullOrWhiteSpace(txtExercise.Text))
            {
                MessageBox.Show("Проверьте данные упражнения!");
                return;
            }

            Exercise exercise = new Exercise(txtExercise.Text, sets, reps, weight);

            bool added = service.AddExercise(id, exercise);

            if (added)
            {
                MessageBox.Show("Упражнение добавлено!");
                ShowTrainings();
            }
            else
            {
                MessageBox.Show("Тренировка с таким ID не найдена!");
            }
        }

        /// <summary>
        /// Отображает список всех тренировок и их упражнений в ListBox.
        /// </summary>
        private void ShowTrainings()
        {
            lstTrainings.Items.Clear();

            foreach (Training t in service.GetAllTrainings())
            {
                lstTrainings.Items.Add($"ID: {t.ID} | {t.Name} | {t.Duration} мин.");

                foreach (Exercise e in t.Exercises)
                {
                    lstTrainings.Items.Add($"   {e.Name}: {e.Sets} подходов, {e.Repetitions} повторений, {e.Weight} кг");
                }
            }
        }

        /// <summary>
        /// Показывает окно с общей статистикой по тренировкам.
        /// </summary>
        private void ShowStatistics()
        {
            MessageBox.Show(
                "Общая продолжительность: " + statistics.GetTotalDuration() + " минут\n" +
                "Общее количество подходов: " + statistics.GetTotalSets(),
                "Статистика");
        }
    }
}