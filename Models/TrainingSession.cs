using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography.X509Certificates;

namespace BeFitApp.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }

        [DataType(DataType.DateTime)]
        [Required]
        public DateTime StartTime { get; set; }

        [DataType(DataType.DateTime)]
        [Required]
        public DateTime EndTime { get; set; }

       public string? CreatedById { get; set;  }
        public AppUser? CreatedBy { get; set;  }
    }
}
