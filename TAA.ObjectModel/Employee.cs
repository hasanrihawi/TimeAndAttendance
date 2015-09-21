using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TAA.ObjectModel
{
    public class Employee
    {
        public Guid Id { get; set; }

        public string First_Name { get; set; }

        public string Last_Name { get; set; }

        public string Email { get; set; }

        public byte[] FingurePrint { get; set; }

        public System.DateTime Start_Date { get; set; }

        public bool Is_Active { get; set; }

        public System.DateTime Deactivate_Date { get; set; }

        public byte[] Image { get; set; }

        public Employee_Type Employee_Type { get; set; }

        public int Salary { get; set; }

        public bool Is_Admin { get; set; }

        public bool? isDeleted { get; set; }

        public bool? isSync { get; set; }
    }
}
