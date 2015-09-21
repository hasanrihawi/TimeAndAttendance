using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TAA.ObjectModel
{
    public class Monthly_Schedule
    {
        
        public Guid Id { get; set; }
        
        public System.DateTime Start_Date { get; set; }
        
        public System.DateTime End_Date { get; set; }
        
        public Nullable<System.TimeSpan> Attend_Start_Time { get; set; }
        
        public Nullable<System.TimeSpan> Attend_End_Time { get; set; }
        
        public Schedule_Type Type { get; set; }
        
        public Guid Employee_Id { get; set; }
        
        public string remarks { get; set; }
        
        public bool? isDeleted { get; set; }
        
        public bool? isSync { get; set; }

    }
}
