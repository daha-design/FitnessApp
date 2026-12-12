using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FitnessApp.Shared.Dto
{
    /// <summary>
    /// DTO упражнения. Сообщает интерфейсу об изменении свойств.
    /// </summary>
    public class ExerciseDto : INotifyPropertyChanged
    {
        private int id;
        private int trainingId;
        private string name = string.Empty;
        private int sets;
        private int repetitions;
        private double weight;

        public event PropertyChangedEventHandler? PropertyChanged;

        public int ID
        {
            get { return id; }
            set { SetField(ref id, value); }
        }

        public int TrainingID
        {
            get { return trainingId; }
            set { SetField(ref trainingId, value); }
        }

        public string Name
        {
            get { return name; }
            set { SetField(ref name, value); }
        }

        public int Sets
        {
            get { return sets; }
            set { SetField(ref sets, value); }
        }

        public int Repetitions
        {
            get { return repetitions; }
            set { SetField(ref repetitions, value); }
        }

        public double Weight
        {
            get { return weight; }
            set { SetField(ref weight, value); }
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