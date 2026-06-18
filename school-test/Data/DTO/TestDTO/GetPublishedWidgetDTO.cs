using school_test.Models;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace school_test.Data.DTO.TestDTO
{
    public class GetPublishedWidgetDTO
    {
        [Required]
        public required string TestId { get; set; }

        [Required]
        [MaxLength(100)]
        public required string Title { get; set; }

        [MaxLength(250)]
        public string? Description { get; set; }

        [Required]
        public int QuestionCount { get; set; }

        [Required]
        public DateTime CreationDate { get; set; }

        [Required]
        public required string AuthorUserName { get; set; }

        public string? DisciplineName { get; set; }

        [SetsRequiredMembers]
        public GetPublishedWidgetDTO(Test t)
        {
            TestId = t.Id.ToString();
            Title = t.Title;
            Description = t.Description;
            QuestionCount = t.Questions.Count;
            CreationDate = t.CreationDate;
            AuthorUserName = t.AuthorUser.UserName ?? "Неизвестный пользователь";
            DisciplineName = t.Discipline?.Title;
        }
    }
}
