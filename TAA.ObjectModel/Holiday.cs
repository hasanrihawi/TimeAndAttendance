using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TAA.ObjectModel
{
    public class Holiday
    {
        public Guid Id { get; set; }
        
        public DateTime date { get; set; }
        
        public string description { get; set; }
        
        public bool? isDeleted { get; set; }
        
        public bool? isSync { get; set; }
    }
}
