using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TAA.ObjectModel
{
    public enum Transaction_Type : int
    {
        Check_In = 1,
        Check_Out = 2,
        Step_In = 3,
        Step_Out = 4,
        Extend = 5
    }
}
