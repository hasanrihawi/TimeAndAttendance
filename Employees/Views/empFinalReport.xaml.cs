using Employees.ServiceReference1;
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
        BitmapImage image = null;
        string name;
        Guid empID;
        public empFinalReport(Guid empID, BitmapImage image, string name)
        {
            this.image = image;
            this.name = name;
            this.empID = empID;
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtName.Text = name;
            imgPic.Source = image;
            txtMandatoryHours.Text = string.Format("{0} Hours {1} minutes", (int)FinalReport.mondatoryHours.TotalHours, FinalReport.mondatoryHours.Minutes);
            txtAttendedHours.Text = string.Format("{0} Hours {1} minutes", (int)FinalReport.attendedHours.TotalHours, FinalReport.attendedHours.Minutes);
            txtDelaySums.Text = string.Format("{0} Hours {1} minutes", (int)FinalReport.totalDelayshours.TotalHours, FinalReport.totalDelayshours.Minutes);
            txtFixedActions.Text = FinalReport.numberOfFiexedRows.ToString();
            txtdeletedActions.Text = FinalReport.numberOfDeletedRows.ToString();
            txtWorkDays.Text = FinalReport.workDays.ToString();
            txtAttendedDays.Text = FinalReport.attendedDays.ToString();
            txtHolidayDays.Text = FinalReport.holidayDays.ToString();
            //txtVacationDays.Text = FinalReport.vacationDays.ToString();
            txtWeekend.Text = FinalReport.weekendDays.ToString();
            //txtLeavesNum.Text = FinalReport.leavesHours.Value.TotalHours.ToString();
            txtOvertimeSums.Text = ToHMString(FinalReport.totalOverTimeshours);
            txtCutSums.Text = ToHMString(FinalReport.totalCuthours);
            txtBalanceTime.Text = ToHMString(FinalReport.Balancehours);
            Service1Client empService = new Service1Client();
            int days = empService.getVacationsThisYear(empID, DateTime.Now.Year);
            int hours = (int)empService.getLeavesThisYear(empID, DateTime.Now.Year).Value.TotalHours;
            int addToDays = hours / 9;
            hours -= addToDays * 9;
            txtVacationDays.Text = days + " Days";
            txtLeavesNum.Text = addToDays + " Days and " + hours + " Hours";
            empService.Close();

        }
        static string ToHMString(TimeSpan timespan)
        {
            if (timespan.Ticks < 0) return "-" + ToHMString(timespan.Negate());

            return timespan.Hours.ToString("#0") + " Hours " + timespan.Minutes.ToString("00") + " minutes ";
        }
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
