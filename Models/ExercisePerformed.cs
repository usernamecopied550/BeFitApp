using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeFitApp.Models
{
    public class ExercisePerformed
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Exercise Type")]
        public int ExerciseTypeId { get; set; }
        public ExerciseType ExerciseType { get; set; }

        [Required]
        [Display(Name = "Training Session")]
        public int TrainingSessionId { get; set; }
        public TrainingSession TrainingSession { get; set; }

        [Display(Name = "Load Used (kg)")]
        [Range(1, 999999, ErrorMessage = "Load must be greater than 0.")]
        public float LoadUsed { get; set; }

        [Display(Name = "Number of Sets")]
        [Range(1, 999, ErrorMessage = "Sets must be a positive number.")]
        public int Sets { get; set; }

        [Display(Name = "Repetitions (Reps)")]
        [Range(1, 999, ErrorMessage = "Repetitions must be positive.")]
        public int Repetitions { get; set; }
    }
}
