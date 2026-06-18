using System.ComponentModel.DataAnnotations;

namespace school_test.Data.DTO.AnswerDTO
{
    public class CreateAnswerDTO
    {
        [Required]
        public required Guid AttemptId { get; set; }

        [Required]
        public required Guid QuestionId { get; set; }

        [Required]
        public required string Payload { get; set; }
    }
}
