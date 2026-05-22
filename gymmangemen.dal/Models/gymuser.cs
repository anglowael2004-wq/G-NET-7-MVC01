using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmangemen.dal.Models
{
   public class gymuser:baseentiteq
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateOnly dateofbirth { get; set; }
        public Gender gender { get; set; }
        public address Address { get; set; } = null!;


    }
    public class  address
    {
        public string Street { get; set; } = null!;
        public string City { get; set; } = null!;
        public string buildnumber { get; set; } = null!;

    }
}
