using school_test.Models;
using System.ComponentModel.DataAnnotations;

namespace school_test.Data.DTO
{
    public class DisciplinesDTO
    {
        /// <summary>
        /// List of disciplines available to the user
        /// </summary>
        [Required]
        public required List<Discipline> Disciplines { get; set; }
    }
}
