using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using FitnessApp.Shared.Dto;
using FitnessApp.Shared.Views;

namespace FitnessApp.WinForms
{
    /// <summary>
    /// View. Генерирует события и отрисовывает данные.
    /// Не знает ни о бизнес-логике, ни о Ninject.
    /// </summary>
    public partial class Form1 : Form, ITrainingView
    {
        private TextBox txtId = new TextBox();
        private TextBox txtName = new TextBox();
        private TextBox txtDuration = new TextBox();
        private TextBox txtExercise = new TextBox();
        private TextBox txtSets = new TextBox();
        private TextBox txtRepetitions = new TextBox();
        private TextBox txtWeight = new TextBox();

        private ListBox lstTrainings = new ListBox();

        public event EventHandler? LoadRequested;
        public event EventHandler<TrainingDto>? AddTrainingRequested;
        public event EventHandler<TrainingDto>? UpdateTrainingRequested;
        public event EventHandler<int>? DeleteTrainingRequested;
        public event EventHandler<ExerciseDto>? AddExerciseRequested;
        public event EventHandler? StatisticsRequested;

        /// <summary>
        /// Инициализирует новый экземпляр главного окна.
        /// </summary>
        public Form1()
        {
            Text = "Fitness App";
            Size = new Size(600, 650);
            StartPosition = FormStartPosition.CenterScreen;

            AutoScaleMode = AutoScaleMode.Font;

            CreateInterface();

            Load += (sender, e) => LoadRequested?.Invoke(this, EventArgs.Empty);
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
            AddButton("Показать тренировки", 230, y, () => LoadRequested?.Invoke(this, EventArgs.Empty));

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
            AddButton("Статистика", 20, y, () => StatisticsRequested?.Invoke(this, EventArgs.Empty));

            lstTrainings.Location = new Point(20, y + 45);
            lstTrainings.Size = new Size(540, 150);

            Controls.Add(lstTrainings);
        }

        private void AddLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.Size = new Size(160, 25);
            Controls.Add(label);
        }

        private TextBox AddTextBox(int x, int y)
        {
            TextBox box = new TextBox();
            box.Location = new Point(x, y);
            box.Size = new Size(200, 25);
            Controls.Add(box);
            return box;
        }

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

        // ---------- Генерация событий ----------

        private void AddTraining()
        {
            if (!int.TryParse(txtDuration.Text, out int duration) ||
                string.IsNullOrWhiteSpace(txtName.Text))
            {
                ShowError("Проверьте введённые данные!");
                return;
            }

            AddTrainingRequested?.Invoke(this, new TrainingDto
            {
                Name = txtName.Text,
                Date = DateTime.Now,
                Duration = duration
            });
        }

        private void UpdateTraining()
        {
            if (!int.TryParse(txtId.Text, out int id) ||
                !int.TryParse(txtDuration.Text, out int duration) ||
                string.IsNullOrWhiteSpace(txtName.Text))
            {
                ShowError("Проверьте введённые данные!");
                return;
            }

            UpdateTrainingRequested?.Invoke(this, new TrainingDto
            {
                ID = id,
                Name = txtName.Text,
                Date = DateTime.Now,
                Duration = duration
            });
        }

        private void DeleteTraining()
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                ShowError("Введите корректный ID!");
                return;
            }

            DeleteTrainingRequested?.Invoke(this, id);
        }

        private void AddExercise()
        {
            if (!int.TryParse(txtId.Text, out int id) ||
                !int.TryParse(txtSets.Text, out int sets) ||
                !int.TryParse(txtRepetitions.Text, out int reps) ||
                !double.TryParse(txtWeight.Text.Replace(',', '.'),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double weight) ||
                string.IsNullOrWhiteSpace(txtExercise.Text))
            {
                ShowError("Проверьте данные упражнения!");
                return;
            }

            AddExerciseRequested?.Invoke(this, new ExerciseDto
            {
                TrainingID = id,
                Name = txtExercise.Text,
                Sets = sets,
                Repetitions = reps,
                Weight = weight
            });
        }

        // ---------- Отрисовка (методы ITrainingView) ----------

        public void ShowTrainings(List<TrainingDto> trainings)
        {
            lstTrainings.Items.Clear();

            foreach (TrainingDto t in trainings)
            {
                lstTrainings.Items.Add($"ID: {t.ID} | {t.Name} | {t.Duration} мин.");

                foreach (ExerciseDto e in t.Exercises)
                {
                    lstTrainings.Items.Add($"   {e.Name}: {e.Sets} подходов, {e.Repetitions} повторений, {e.Weight} кг");
                }
            }
        }

        public void ShowStatistics(int totalDuration, int totalSets)
        {
            MessageBox.Show(
                "Общая продолжительность: " + totalDuration + " минут\n" +
                "Общее количество подходов: " + totalSets,
                "Статистика");
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message, "Fitness App");
        }

        public void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}