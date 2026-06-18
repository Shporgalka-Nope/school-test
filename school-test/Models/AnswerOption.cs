using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace school_test.Models
{
    public class AnswerOption
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public required Guid QuestionId { get; set; }
        [JsonIgnore]
        public virtual Question Question { get; set; }

        [Required]
        public required string Payload { get; set; }

        [Required]
        public required string Type { get; set; }

        [Required]
        public required bool IsCorrect { get; set; } = false;

        [JsonIgnore]
        public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();
        
    }
}
