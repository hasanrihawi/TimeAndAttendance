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
    /// Interaction logic for EmployeesActions.xaml
    /// </summary>
    public partial class EmployeesActions : Window
    {
        public EmployeesActions()
        {
            InitializeComponent();
        }
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await getEmployeesAsync();
        }

        private async Task getEmployeesAsync()
        {
            try
            {
                Service1Client empService = new Service1Client();
                employeeLB.ItemsSource = await empService.getEmployeesAsync();
                empService.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("There is a problem with connection to the server please please check it and try again.");
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            //fix action
            fixAnAction fa = new fixAnAction();
            fa.ShowDialog();
        }

        private async void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            IEmployee ss = (IEmployee)employeeLB.SelectedItem;
            employeeDetails emd = new employeeDetails(ss.Id);
            emd.ShowDialog();
            await getEmployeesAsync();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void MenuItem_Clicck_1(object sender, RoutedEventArgs e)
        {
            attendance at = new attendance();
            at.ShowDialog();
        }

        private void MenuItem_Click_6(object sender, RoutedEventArgs e)
        {
            employeeSchedule empsschedule = new employeeSchedule();
            empsschedule.ShowDialog();
        }

        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            empMonthlyReport empR = new empMonthlyReport();
            empR.ShowDialog();
        }

        private void MenuItem_Click_3(object sender, RoutedEventArgs e)
        {
            IEmployee ss = (IEmployee)employeeLB.SelectedItem;
            Vacations va = new Vacations(ss);
            va.ShowDialog();
        }
    }
}
