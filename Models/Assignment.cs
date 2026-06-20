using SQLite;
using System;

namespace UniTrack.Models
{
    [Table("Assignments")]
    public class Assignment
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string Title { get; set; } = string.Empty;

        [NotNull]
        public string Subject { get; set; } = string.Empty;

        [NotNull]
        public DateTime DueDate { get; set; }

        public PriorityLevel Priority { get; set; }

        public string? Notes { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? CompletedAt { get; set; }
    }

    public enum PriorityLevel
    {
        Low = 0,
        Medium = 1,
        High = 2
    }
}