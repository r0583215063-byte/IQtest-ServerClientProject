using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IQTestProject.Entities
{
    public class Answer
    {

        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Test")]
        public int TestId { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string UserAnswerJson { get; set; } 

        [Required]
        public bool IsCorrect { get; set; }

        [Required]
        public int Score { get; set; }

        [Required]
        public int TimeSpentSeconds { get; set; }

        public virtual Test Test { get; set; }

    }
}
