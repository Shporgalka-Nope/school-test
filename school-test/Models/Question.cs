using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace school_test.Models
{
    public class Question
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(100)]
        public required string Title { get; set; }
        
        [Required]
        public required int Order { get; set; }

        [MaxLength(250)]
        public string? Description { get; set; }

        [Required]
        public required int Score { get; set; }

        [Required]
        public required Guid TestId { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Type { get; set; }

        [JsonIgnore]
        public virtual Test Test { get; set; }

        [JsonIgnore]
        public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();
        public virtual ICollection<AnswerOption> AnswerOptions { get; set; } = new List<AnswerOption>();
    }
}
