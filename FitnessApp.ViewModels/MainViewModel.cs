using System;
using System.ComponentModel;
using System.Linq;
using FitnessApp.Logic.Interfaces;
using FitnessApp.Shared.Dto;

namespace FitnessApp.ViewModels
{
    /// <summary>
    /// ViewModel главного окна. Работает только с DTO и с интерфейсом IFitnessFacade.
    /// </summary>
    public class MainViewModel : ViewModel
    {
        private readonly IFitnessFacade facade;

        private TrainingDto? selectedTraining;
        private ExerciseDto editExercise = new ExerciseDto();
        private int totalDuration;
        private int totalSets;
        private string statusMessage = string.Empty;

        public MainViewModel(IFitnessFacade facade)
        {
            this.facade = facade;

            LoadCommand = new RelayCommand(LoadTrainings);
            AddTrainingCommand = new RelayCommand(AddTraining);
            UpdateTrainingCommand = new RelayCommand(UpdateTraining, HasSelection);
            DeleteTrainingCommand = new RelayCommand(DeleteTraining, HasSelection);
            AddExerciseCommand = new RelayCommand(AddExercise, HasSelection);
            StatisticsCommand = new RelayCommand(UpdateStatistics);

            // Синхронизация: модель сообщает об изменении данных, и мы перечитываем их
            this.facade.TrainingsChanged += (sender, args) => LoadTrainings();

            LoadTrainings();
        }

        // ---------- Данные для привязки ----------

        /// <summary>
        /// Список тренировок для таблицы.
        /// </summary>
        public BindingList<TrainingDto> Trainings { get; } = new BindingList<TrainingDto>();

        /// <summary>
        /// Поля ввода тренировки.
        /// </summary>
        public TrainingDto EditTraining { get; } = new TrainingDto();

        /// <summary>
        /// Поля ввода упражнения.
        /// </summary>
        public ExerciseDto EditExercise
        {
            get { return editExercise; }
            set { SetField(ref editExercise, value); }
        }

        /// <summary>
        /// Выбранная в таблице тренировка.
        /// </summary>
        public TrainingDto? SelectedTraining
        {
            get { return selectedTraining; }
            set
            {
                if (!SetField(ref selectedTraining, value))
                {
                    return;
                }

                if (value != null)
                {
                    EditTraining.Name = value.Name;
                    EditTraining.Duration = value.Duration;
                }

                UpdateTrainingCommand.RaiseCanExecuteChanged();
                DeleteTrainingCommand.RaiseCanExecuteChanged();
                AddExerciseCommand.RaiseCanExecuteChanged();
            }
        }

        public int TotalDuration
        {
            get { return totalDuration; }
            set { SetField(ref totalDuration, value); }
        }

        public int TotalSets
        {
            get { return totalSets; }
            set { SetField(ref totalSets, value); }
        }

        public string StatusMessage
        {
            get { return statusMessage; }
            set { SetField(ref statusMessage, value); }
        }

        // ---------- Команды ----------

        public RelayCommand LoadCommand { get; }
        public RelayCommand AddTrainingCommand { get; }
        public RelayCommand UpdateTrainingCommand { get; }
        public RelayCommand DeleteTrainingCommand { get; }
        public RelayCommand AddExerciseCommand { get; }
        public RelayCommand StatisticsCommand { get; }

        // ---------- Логика команд ----------

        private bool HasSelection()
        {
            return SelectedTraining != null;
        }

        private void LoadTrainings()
        {
            Execute(() =>
            {
                int? selectedId = SelectedTraining?.ID;

                Trainings.Clear();
                foreach (TrainingDto dto in facade.GetAllTrainings())
                {
                    Trainings.Add(dto);
                }

                SelectedTraining = Trainings.FirstOrDefault(t => t.ID == selectedId);
                UpdateStatistics();
            });
        }

        private void AddTraining()
        {
            if (string.IsNullOrWhiteSpace(EditTraining.Name) || EditTraining.Duration <= 0)
            {
                StatusMessage = "Введите название и продолжительность больше 0.";
                return;
            }

            Execute(() =>
            {
                int id = facade.AddTraining(new TrainingDto
                {
                    Name = EditTraining.Name,
                    Date = DateTime.Now,
                    Duration = EditTraining.Duration
                });

                StatusMessage = "Тренировка добавлена. ID: " + id;
            });
        }

        private void UpdateTraining()
        {
            if (SelectedTraining == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(EditTraining.Name) || EditTraining.Duration <= 0)
            {
                StatusMessage = "Введите название и продолжительность больше 0.";
                return;
            }

            TrainingDto dto = new TrainingDto
            {
                ID = SelectedTraining.ID,
                Name = EditTraining.Name,
                Date = SelectedTraining.Date,
                Duration = EditTraining.Duration
            };

            Execute(() =>
            {
                StatusMessage = facade.UpdateTraining(dto)
                    ? "Данные обновлены."
                    : "Тренировка не найдена.";
            });
        }

        private void DeleteTraining()
        {
            if (SelectedTraining == null)
            {
                return;
            }

            int id = SelectedTraining.ID;

            Execute(() =>
            {
                StatusMessage = facade.DeleteTraining(id)
                    ? "Тренировка удалена."
                    : "Тренировка не найдена.";
            });
        }

        private void AddExercise()
        {
            if (SelectedTraining == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(EditExercise.Name) ||
                EditExercise.Sets <= 0 ||
                EditExercise.Repetitions <= 0 ||
                EditExercise.Weight < 0)
            {
                StatusMessage = "Проверьте данные упражнения.";
                return;
            }

            ExerciseDto dto = new ExerciseDto
            {
                TrainingID = SelectedTraining.ID,
                Name = EditExercise.Name,
                Sets = EditExercise.Sets,
                Repetitions = EditExercise.Repetitions,
                Weight = EditExercise.Weight
            };

            Execute(() =>
            {
                if (facade.AddExercise(dto))
                {
                    EditExercise = new ExerciseDto();
                    StatusMessage = "Упражнение добавлено.";
                }
                else
                {
                    StatusMessage = "Тренировка не найдена.";
                }
            });
        }

        private void UpdateStatistics()
        {
            Execute(() =>
            {
                TotalDuration = facade.GetTotalDuration();
                TotalSets = facade.GetTotalSets();
            });
        }

        private void Execute(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                StatusMessage = "Ошибка: " + ex.Message;
            }
        }
    }
}