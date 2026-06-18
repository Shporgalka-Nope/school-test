using school_test.Models;
using System.ComponentModel.DataAnnotations;

namespace school_test.Data.DTO
{
    public class UserStatisticsDTO
    {
        
        public string UserName { get; set; }

        
        public string TestName { get; set; }
        
        public string? Discipline { get; set; }

        
        public int Score { get; set; }
    }
}
