using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmangemen.dal.Models
{
    internal class session: baseentiteq
    {
        public string description { get; set; } = null!;
        public int capacity { get; set; }
            public DateTime starttime { get; set; } 
        public DateTime endtime { get; set; }
    }
}
