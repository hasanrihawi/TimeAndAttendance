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
        TimeSpan? leavesNum = new TimeSpan();
        BitmapImage image = null;
        string name;
        public empFinalReport(BitmapImage image,string name,TimeSpan mondatoryHours, TimeSpan attendedHours, TimeSpan delayshours, int numberOfFiexedRows, int workDays,
                                int attendedDays, int holidayDays, int vacationDays, int weekendDays, TimeSpan? leavesNum)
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
            this.image = image;
            this.name = name;
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtName.Text = name;
            imgPic.Source = image;
            txtMandatoryHours.Text = string.Format("{0} Hours {1} minutes", mondatoryHours.TotalHours.ToString("0"), mondatoryHours.Minutes);
            txtAttendedHours.Text = string.Format("{0} Hours {1} minutes", attendedHours.TotalHours.ToString("0"), attendedHours.Minutes);
            txtDelaySums.Text = string.Format("{0} Hours {1} minutes", delayshours.TotalHours.ToString("0"), delayshours.Minutes);
            txtFixedActions.Text = numberOfFiexedRows.ToString();
            txtWorkDays.Text = workDays.ToString();
            txtAttendedDays.Text = attendedDays.ToString();
            txtHolidayDays.Text = holidayDays.ToString();
            txtVacationDays.Text = vacationDays.ToString();
            txtWeekend.Text = weekendDays.ToString();
            txtLeavesNum.Text = leavesNum.Value.ToString(@"hh\:mm");
        }
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
