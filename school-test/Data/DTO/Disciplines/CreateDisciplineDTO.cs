using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace school_test.Data.DTO.Disciplines
{
    public class CreateDisciplineDTO
    {
        [Required]
        public required string Name {  get; set; }
    }
}
