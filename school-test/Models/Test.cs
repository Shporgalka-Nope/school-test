using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Text.Json.Serialization;

namespace school_test.Models
{
    public class Test
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(100)]
        public required string Title { get; set; }

        [MaxLength(250)]
        public string? Description { get; set; }

        [Required]
        public bool IsPublished { get; set; } = false;
        
        public DateTime? PublicationDate { get; set; }

        [Required]
        public DateTime CreationDate { get; set; }

        [Required]
        public required Guid AuthorUserId { get; set; }
        [JsonIgnore]
        public virtual ApplicationUser AuthorUser { get; set; }

        public Guid? DisciplineId { get; set; }
        public Discipline? Discipline { get; set; }

        public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
        
        [JsonIgnore]
        public virtual ICollection<Attempt> Attempts { get; set; } = new List<Attempt>();
    }
}
