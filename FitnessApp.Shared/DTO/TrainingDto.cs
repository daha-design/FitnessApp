using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FitnessApp.Shared.Dto
{
    /// <summary>
    /// DTO тренировки. Сообщает интерфейсу об изменении свойств.
    /// </summary>
    public class TrainingDto : INotifyPropertyChanged
    {
        private int id;
        private string name = string.Empty;
        private DateTime date;
        private int duration;
        private List<ExerciseDto> exercises = new List<ExerciseDto>();

        public event PropertyChangedEventHandler? PropertyChanged;

        public int ID
        {
            get { return id; }
            set { SetField(ref id, value); }
        }

        public string Name
        {
            get { return name; }
            set { SetField(ref name, value); }
        }

        public DateTime Date
        {
            get { return date; }
            set { SetField(ref date, value); }
        }

        public int Duration
        {
            get { return duration; }
            set { SetField(ref duration, value); }
        }

        public List<ExerciseDto> Exercises
        {
            get { return exercises; }
            set { SetField(ref exercises, value); }
        }

        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return false;
            }

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            return true;
        }
    }
}