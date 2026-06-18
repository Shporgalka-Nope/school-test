using Microsoft.AspNetCore.Identity;

namespace school_test.Models
{
    public class ApplicationUser: IdentityUser<Guid>
    {
        public virtual ICollection<Discipline> Disciplines { get; set; } = new List<Discipline>();
        public virtual ICollection<Test> OwnedTests { get; set; } = new List<Test>();
        public virtual ICollection<Attempt> Attempts { get; set; } = new List<Attempt>();
    }
}
