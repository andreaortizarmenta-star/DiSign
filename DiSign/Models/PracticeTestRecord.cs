using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace DiSign.Models
{
    [Table("PracticeTests")]
    public class PracticeTestRecord
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int UserId { get; set; }
        public DateTime CompletedAt { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public int WrongAnswers { get; set; }
        public int PointsEarned { get; set; }
        public string? Level { get; set; }
        public bool IsPerfect { get; set; }

    }
}
