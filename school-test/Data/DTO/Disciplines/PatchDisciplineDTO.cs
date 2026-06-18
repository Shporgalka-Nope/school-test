using System.ComponentModel.DataAnnotations;

namespace school_test.Data.DTO.Disciplines
{
    public class PatchDisciplineDTO
    {
        [Required]
        public required string DisciplineId { get; set; }

        [Required]
        public required string Name { get; set; }
    }
}
