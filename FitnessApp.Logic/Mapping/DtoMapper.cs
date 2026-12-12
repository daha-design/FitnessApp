using System.Collections.Generic;
using System.Linq;
using FitnessApp.Core.Models;
using FitnessApp.Shared.Dto;

namespace FitnessApp.Logic.Mapping
{
    /// <summary>
    /// Преобразование доменных объектов в DTO и обратно.
    /// </summary>
    public static class DtoMapper
    {
        public static TrainingDto ToDto(Training training)
        {
            return new TrainingDto
            {
                ID = training.ID,
                Name = training.Name,
                Date = training.Date,
                Duration = training.Duration,
                Exercises = (training.Exercises ?? new List<Exercise>()).Select(ToDto).ToList()
            };
        }

        public static ExerciseDto ToDto(Exercise exercise)
        {
            return new ExerciseDto
            {
                ID = exercise.ID,
                TrainingID = exercise.TrainingID,
                Name = exercise.Name,
                Sets = exercise.Sets,
                Repetitions = exercise.Repetitions,
                Weight = exercise.Weight
            };
        }

        public static Training ToEntity(TrainingDto dto)
        {
            return new Training(dto.ID, dto.Name, dto.Date, dto.Duration);
        }

        public static Exercise ToEntity(ExerciseDto dto)
        {
            Exercise exercise = new Exercise(dto.Name, dto.Sets, dto.Repetitions, dto.Weight);
            exercise.TrainingID = dto.TrainingID;
            return exercise;
        }
    }
}