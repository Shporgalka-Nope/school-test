using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace school_test.Models
{
    public class Answer
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public required Guid AttemptId { get; set; }
        
        [JsonIgnore]
        public virtual Attempt Attempt { get; set; }

        [Required]
        public required Guid QuestionId { get; set; }

        [JsonIgnore]
        public virtual Question Question { get; set; }

        [Required]
        public required string Payload { get; set; }
    }
}
