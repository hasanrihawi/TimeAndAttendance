using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TAA.ObjectModel
{
    public class Attendance_Transaction
    {
        
        public Guid Id { get; set; }
        
        public System.DateTime Transaction_Date { get; set; }
        
        public Transaction_Type Transaction_Type { get; set; }
        
        public bool Is_Fixed { get; set; }
        
        public Guid Employee_Id { get; set; }
        
        public string remarks { get; set; }
        
        public bool? isDeleted { get; set; }
        
        public bool? isSync { get; set; }

    }
}
