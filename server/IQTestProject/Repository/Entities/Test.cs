using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static IQTestProject.Entities.QuestionTemplate;

namespace IQTestProject.Entities
{   
    public class Test
    {
        public enum eSubject { Logical, Memory, Math, Verbal }

        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }

        [Required]
        public DateTime StartedAt { get; set; }

        public DateTime? FinishedAt { get; set; }

        [Required]
        public Dictionary<eSubject, int> TotalScore { get; set; }

        [Required]
        public List<eSubject> Subjects { get; set; }

        [Required]
        public TimeSpan Duration { get; set; } 

        [Required]
        [Range(1, 5)]
        public int Level { get; set; }

        public virtual User User { get; set; }

        public virtual ICollection<Answer> Answers { get; set; }

    }
}
