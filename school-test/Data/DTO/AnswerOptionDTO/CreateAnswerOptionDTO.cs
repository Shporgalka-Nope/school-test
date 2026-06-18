using System.ComponentModel.DataAnnotations;

namespace school_test.Data.DTO.AnswerOptionDTO
{
    public class CreateAnswerOptionDTO
    {
        [Required]
        public required string QuestionId { get; set; }
        
        [Required]
        public required string Payload { get; set; }

        [Required]
        public required string Type { get; set; }

        public bool IsCorrect { get; set; } = false;
    }
}
