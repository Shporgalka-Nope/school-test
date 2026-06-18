using System.ComponentModel.DataAnnotations;

namespace school_test.Data.DTO.TestDTO
{
    public class EditTestInfoDTO
    {
        [Required]
        public string TestId { get; set; }

        [Required]
        public string Title { get; set; }
        
        public string? Description { get; set; }

        public string? DisciplineId { get; set; }
    }
}
