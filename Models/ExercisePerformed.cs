using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace BeFitApp.Models
{
    public class ExercisePerformed
    {
        public int Id { get; set; }

        [Required]
        public int ExerciseTypeId { get; set; }
        public ExerciseType ExerciseType { get; set; }

        [Required]
        public int TrainingSessionId { get; set; }
        public TrainingSession TrainingSession { get; set; }

        public float LoadUsed { get; set; }
        public int Sets { get; set; }
        public int Repetitions { get; set; }
    }
}
