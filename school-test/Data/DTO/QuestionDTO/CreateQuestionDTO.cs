using school_test.Models;
using System.ComponentModel.DataAnnotations;

namespace school_test.Data.DTO.QuestionDTO
{
    public class CreateQuestionDTO
    {
        [Required]
        public required string Title { get; set; }

        [Required]
        public required int Order { get; set; }
        public string? Description { get; set; }

        [Required]
        public required int Score { get; set; }

        [Required]
        public required string Type { get; set; }

        [Required]
        public required Guid TestId { get; set; }

    }
}
