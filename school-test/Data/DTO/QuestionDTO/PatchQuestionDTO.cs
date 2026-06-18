using System.ComponentModel.DataAnnotations;

namespace school_test.Data.DTO.QuestionDTO
{
    public class PatchQuestionDTO
    {
        [Required]
        public required string QuestionId { get; set; }

        [Required]
        public required string Title { get; set; }

        public string? Description { get; set; }

        [Required]
        public required int Score { get; set; }

        [Required]
        public required string Type { get; set; }
    }
}
