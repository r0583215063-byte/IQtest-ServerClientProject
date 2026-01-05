using System.ComponentModel.DataAnnotations;

namespace IQTestProject.Entities
{
    public class QuestionTemplate
    {
        public enum eSubject { Logical, Memory, Math, Verbal }

        [Key]
        public int Id { get; set; }

        [Required]
        public eSubject Type { get; set; }

        [Required]
        [Range(1, 5)]
        public int Difficulty { get; set; }

        [Required]
        public TimeSpan Time { get; set; }
    }
}
