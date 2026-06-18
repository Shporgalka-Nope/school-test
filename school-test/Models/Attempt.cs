using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace school_test.Models
{
    public class Attempt
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid UserId { get; set; }
        [JsonIgnore]
        public virtual ApplicationUser User { get; set; }

        [Required]
        public Guid TestId { get; set; }
        
        [JsonIgnore]
        public virtual Test Test { get; set; }

        [Required]
        public DateTime StartDateTime { get; set; }
        public int? Score { get; set; }

        [JsonIgnore]
        public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();

    }
}
