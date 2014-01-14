using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Employees
{
    /// <summary>
    /// Interaction logic for empFinalReport.xaml
    /// </summary>
    public partial class empFinalReport : Window
    {
        TimeSpan mondatoryHours = new TimeSpan();
        TimeSpan attendedHours = new TimeSpan();
        TimeSpan delayshours = new TimeSpan();
        int numberOfFiexedRows = 0;
        int workDays = 0;
        int attendedDays = 0;
        int holidayDays = 0;
        int vacationDays = 0;
        int weekendDays = 0;
        int leavesNum = 0;
        public empFinalReport(TimeSpan mondatoryHours, TimeSpan attendedHours, TimeSpan delayshours, int numberOfFiexedRows, int workDays,
                                int attendedDays, int holidayDays, int vacationDays, int weekendDays, int leavesNum)
        {
            this.mondatoryHours = mondatoryHours;
            this.attendedHours = attendedHours;
            this.delayshours = delayshours;
            this.numberOfFiexedRows = numberOfFiexedRows;
            this.workDays = workDays;
            this.attendedDays = attendedDays;
            this.holidayDays = holidayDays;
            this.vacationDays = vacationDays;
            this.weekendDays = weekendDays;
            this.leavesNum = leavesNum;
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtMandatoryHours.Text = mondatoryHours.TotalHours.ToString();
            txtAttendedHours.Text = attendedHours.TotalHours.ToString();
            txtDelaySums.Text = delayshours.TotalHours.ToString();
            txtFixedActions.Text = numberOfFiexedRows.ToString();
            txtWorkDays.Text = workDays.ToString();
            txtAttendedDays.Text = attendedDays.ToString();
            txtHolidayDays.Text = holidayDays.ToString();
            txtVacationDays.Text = vacationDays.ToString();
            txtWeekend.Text = weekendDays.ToString();
            txtLeavesNum.Text = leavesNum.ToString();
        }
    }
}
