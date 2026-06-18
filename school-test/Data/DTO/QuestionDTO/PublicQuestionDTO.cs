using school_test.Data.DTO.AnswerOptionDTO;
using school_test.Models;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace school_test.Data.DTO.QuestionDTO
{
    public class PublicQuestionDTO
    {
        [Required]
        public required Guid QuestionId { get; set; }

        [Required]
        public required string Title { get; set; }

        public string? Description { get; set; }

        [Required]
        public required int Order { get; set; }

        [Required]
        public required int Score { get; set; }

        [Required]
        public required string Type { get; set; }

        [Required]
        public virtual required ICollection<PublicAnswerOptionDTO> AnswerOptions { get; set; } = new List<PublicAnswerOptionDTO>();

        [SetsRequiredMembers]
        public PublicQuestionDTO(Question q)
        {
            QuestionId = q.Id;
            Title = q.Title;
            Description = q.Description;
            Order = q.Order;
            Score = q.Score;
            Type = q.Type;
            
            List<PublicAnswerOptionDTO> publicAnswers = new List<PublicAnswerOptionDTO>();
            foreach(AnswerOption a in q.AnswerOptions)
            {
                PublicAnswerOptionDTO answer = new(a);
                publicAnswers.Add(answer);
            }
            AnswerOptions = publicAnswers;
        }

    }
}
