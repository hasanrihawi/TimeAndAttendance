using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Employees
{
    class UnitConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (((ReportItem)value).type == ServiceReference1.Schedule_Type.holiday)
            {
                return 3;
            }
            if (((ReportItem)value).type == ServiceReference1.Schedule_Type.Vacation)
            {
                return 4;
            }
            if (((ReportItem)value).type == ServiceReference1.Schedule_Type.Weekend)
            {
                return 5;
            }
            if (IsOdd(((ReportItem)value).day))
                {
                    return 2;
                }
                else
                {
                    return 1;
                }
                //if (((ReportItem)value).type == ServiceReference1.Schedule_Type.holiday)
                //{
                //    return 1;
                //}
                //else if (((ReportItem)value).type == ServiceReference1.Schedule_Type.Weekend)
                //{
                //    return 2;
                //}
            //}
        }

        public static bool IsOdd(int value)
        {
            return value % 2 != 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
