using school_test.Models;
using System.ComponentModel.DataAnnotations;

namespace school_test.Data.DTO
{
    public class TestsDTO
    {
        /// <summary>
        /// List of tests
        /// </summary>
        [Required]
        public required List<Test> Tests { get; set; }
    }
}
