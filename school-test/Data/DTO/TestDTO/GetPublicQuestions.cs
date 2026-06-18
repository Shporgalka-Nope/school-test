using school_test.Data.DTO.QuestionDTO;
using System.ComponentModel.DataAnnotations;

namespace school_test.Data.DTO.TestDTO
{
    public class GetPublicQuestions
    {
        [Required]
        public required Guid AttemptId { get; set; }

        [Required]
        public virtual required ICollection<PublicQuestionDTO> Questions { get; set; } = new List<PublicQuestionDTO>();
    }
}
