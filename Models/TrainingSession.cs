using System;
using System.ComponentModel.DataAnnotations;

namespace BeFitApp.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }
    }
}
