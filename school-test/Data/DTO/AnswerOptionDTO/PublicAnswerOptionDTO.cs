using school_test.Models;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace school_test.Data.DTO.AnswerOptionDTO
{
    public class PublicAnswerOptionDTO
    {
        [Required]
        public required Guid AnswerOptionId { get; set; }

        [Required]
        public required string Payload { get; set; }

        [SetsRequiredMembers]
        public PublicAnswerOptionDTO(AnswerOption a)
        {
            AnswerOptionId = a.Id;
            Payload = a.Payload;
        }
    }
}
