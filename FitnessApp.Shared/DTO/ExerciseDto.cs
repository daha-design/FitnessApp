namespace FitnessApp.Shared.Dto
{
    /// <summary>
    /// DTO упражнения.
    /// </summary>
    public class ExerciseDto
    {
        public int ID { get; set; }
        public int TrainingID { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Sets { get; set; }
        public int Repetitions { get; set; }
        public double Weight { get; set; }
    }
}