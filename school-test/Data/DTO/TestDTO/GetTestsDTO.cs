using System.ComponentModel.DataAnnotations;

namespace school_test.Data.DTO.TestDTO
{
    public class GetTestsDTO
    {
        [Required]
        public required string TestId { get; set; }

        [Required]
        public required string TestName { get; set; }
    }
}
