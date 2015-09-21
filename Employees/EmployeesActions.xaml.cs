using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using Employees.ServiceReference1;

namespace Employees
{
    /// <summary>
    /// Interaction logic for EmployeesActions.xaml
    /// </summary>
    public partial class EmployeesActions : Window
    {
        IEmployee loggedEmployee;
        public EmployeesActions(IEmployee _loggedEmployee)
        {
            loggedEmployee = _loggedEmployee;
            this.userId = userId;
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            getEmployeesAsync();
        }

        private async void getEmployeesAsync()
        {
            try
            {
                Service1Client empService = new Service1Client();
                var templist = empService.getEmployees();
                List<IEmployee> empList = new List<IEmployee>();
                templist=await empService.getDeveloperEmployeesAsync();
                empList.AddRange(templist);
                templist = await empService.getTechnical_SupportEmployeesAsync();
                empList.AddRange(templist);
                templist = null;
                employeeLB.ItemsSource = empList;
                empService.Close();
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("EmployeesActions", ex);   
                MessageBox.Show("There is a problem with connection to the server please please check it and try again.");
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            //IEmployee ss = (IEmployee)employeeLB.SelectedItem;
            //fixAnAction fa = new fixAnAction(ss);
            //fa.ShowDialog();
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            IEmployee ss = (IEmployee)employeeLB.SelectedItem;
            Service1Client empService = new Service1Client();
            ss = empService.getEmployee(ss.Id);
            empService.Close();
            employeeDetails emd = new employeeDetails(loggedEmployee,ss);
            emd.ShowDialog();
            getEmployeesAsync();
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
            empMonthlyReport empR = new empMonthlyReport(loggedEmployee.Id);
            empR.ShowDialog();
        }

        private void MenuItem_Click_3(object sender, RoutedEventArgs e)
        {
            IEmployee ss = (IEmployee)employeeLB.SelectedItem;
            Vacations va = new Vacations(ss);
            va.ShowDialog();
        }

        public Guid userId { get; set; }

        private void MenuItem_Click_4(object sender, RoutedEventArgs e)
        {
            try
            {
                if (System.Windows.MessageBox.
                    Show("This Employee will be deleted, Are you sure ?", "Delete Action", System.Windows.MessageBoxButton.YesNo)
                    == System.Windows.MessageBoxResult.Yes)
                {
                    Log.Instance.Info("Delete Action ...");
                    Service1Client empservice = new Service1Client();
                    IEmployee ss = (IEmployee)employeeLB.SelectedItem;
                    empservice.HideEmployee(ss.Id);
                    empservice.Close();
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("Delete Action", ex);
            }
        }
    }
}
