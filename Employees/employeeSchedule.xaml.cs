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
using TimeAndAttendanceReports.ServiceReference1;

namespace Employees
{
    /// <summary>
    /// Interaction logic for employeeSchedule.xaml
    /// </summary>
    public partial class employeeSchedule : Window
    {
        public employeeSchedule()
        {
            InitializeComponent();
        }

        private async void empTypeCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Employee_Type status;
            Enum.TryParse<Employee_Type>(empTypeCB.SelectedValue.ToString(), out status);
            try
            {
                if (status == Employee_Type.Developer)
                {
                    Service1Client empService = new Service1Client();
                    emplist.ItemsSource = await empService.getDeveloperEmployeesAsync();
                    empService.Close();
                }
                else if (status == Employee_Type.Technical_Support)
                {
                    Service1Client empService = new Service1Client();
                    emplist.ItemsSource = await empService.getTechnical_SupportEmployeesAsync();
                    empService.Close();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("There is a problem with connection to the server please check it and try again.");
            }
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            empTypeCB.ItemsSource = Enum.GetValues(typeof(Employee_Type));
            empTypeCB.SelectedItem = Employee_Type.Developer;
            var months = System.Globalization.DateTimeFormatInfo.InvariantInfo.MonthNames;
            cbMonths.ItemsSource = months;
            cbMonths.SelectedItem = DateTime.Now.ToString("MMMM");
            int currentYear = DateTime.Now.Year;
            for (int i = currentYear - 5; i <= currentYear; i++)
            {
                cbYears.Items.Add(i);
            }
            cbYears.SelectedItem = currentYear;
            try
            {
                Service1Client empService = new Service1Client();
                emplist.ItemsSource = await empService.getDeveloperEmployeesAsync();
                empService.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("There is a problem with connection to the server please check it and try again.");
            }
        }

        private void emplistS_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            getSchedule();
        }

        private void getSchedule()
        {
            IEmployee selected = (IEmployee)emplist.SelectedItem;
            try
            {
                if (selected != null)
                {
                    Service1Client empService = new Service1Client();
                    ststusDG.ItemsSource = empService.getMonthly_Schedule(selected.Id, (int)cbYears.SelectedValue, (int)cbMonths.SelectedIndex + 1);
                    empService.Close();
                }
            }
            catch (Exception)
            {
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("All selected rows will be deleted ?", "Delete Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    foreach (var item in ststusDG.SelectedItems)
                    {
                        IMonthly_Schedule monthSeched = (IMonthly_Schedule)item;
                        Service1Client empService = new Service1Client();
                        empService.deleteSpecifiedSchedule(monthSeched.Id);
                        empService.Close();
                    }
                    getSchedule();
                }
                catch (Exception)
                {
                }
            }
        }

        private void cbYears_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            getSchedule();
        }

        private void cbMonths_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            getSchedule();
        }
    }
}
