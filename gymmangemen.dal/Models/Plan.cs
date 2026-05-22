using gymmangemen.dal.Models;

namespace WebApplication3.Models
{
    public class Plan: baseentiteq
    {
       
        public string Name { get; set; } = null!;
        public string Description { get; set; } 
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
}
