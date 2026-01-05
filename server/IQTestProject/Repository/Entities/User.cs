using System.ComponentModel.DataAnnotations;
using static System.Net.Mime.MediaTypeNames;

namespace IQTestProject.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; }
        
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        [StringLength(255)]
        public string Password { get; set; } // יש להצפין עם bcrypt
        
        public virtual ICollection<Test> Tests { get; set; }
    }
}
