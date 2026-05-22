using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmangemen.dal.Models
{
    internal class healtyrecord:baseentiteq
    {
        public decimal Weight { get; set; }
        public decimal Height { get; set; } 
        public string bloodtype { get; set; } = null!;  
        public string notes { get; set; } = null!;  
    }
}
