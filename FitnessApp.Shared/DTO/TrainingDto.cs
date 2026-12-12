using System;
using System.Collections.Generic;

namespace FitnessApp.Shared.Dto
{
    /// <summary>
    /// DTO тренировки. Передаёт данные между Model, Presenter и View.
    /// </summary>
    public class TrainingDto
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int Duration { get; set; }
        public List<ExerciseDto> Exercises { get; set; } = new List<ExerciseDto>();
    }
}