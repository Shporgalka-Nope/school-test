using System.ComponentModel.DataAnnotations;

namespace school_test.Data.DTO.AnswerOptionDTO
{
    public class PatchAnswerOptionDTO
    {
        [Required]
        public required string AnswerOptionId { get; set; }

        [Required]
        public required string Payload { get; set; }

        public bool IsCorrect { get; set; } = false;
    }
}
