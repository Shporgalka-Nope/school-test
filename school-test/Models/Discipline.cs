using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace school_test.Models
{
    public class Discipline
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [Required]
        [MaxLength(100)]
        public required string Title { get; set; }
        
        [JsonIgnore]
        public virtual ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
        [JsonIgnore]
        public virtual ICollection<Test> Tests { get; set; } = new List<Test>();
    }
}
