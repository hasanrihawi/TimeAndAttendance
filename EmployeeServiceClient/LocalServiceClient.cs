using EmployeeServiceClient.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeServiceClient
{
    public class LocalServiceClient
    {
        public LocalServiceClient()
        {
            Service1Client sc = new Service1Client();
            var x = sc.getDeveloperEmployees();
        }
    }
}
