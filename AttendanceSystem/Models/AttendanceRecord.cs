using System;
using System.ComponentModel.DataAnnotations;

namespace AttendanceSystem.Models
{
    public class AttendanceRecord
    {
        [Key]
        public int Id { get; set; }

        // Idagdag itong StudentId para sa mapping
        public int StudentId { get; set; }

        // Idagdag itong Date para sa filtering
        public DateTime Date { get; set; }

        public string StudentNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime TimeIn { get; set; }
        public string DateString { get; set; } = string.Empty;

        public string? Status { get; set; }
        public string? Remarks { get; set; }

        // Navigation Property para mawala ang error sa Line 106
        public virtual Student? Student { get; set; }
    }
}