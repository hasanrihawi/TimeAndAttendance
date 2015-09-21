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
    /// Interaction logic for employeeSchedule.xaml
    /// </summary>
    public partial class employeeSchedule : Window
    {
        public employeeSchedule()
        {
            InitializeComponent();
        }

        private void empTypeCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Employee_Type status;
            Enum.TryParse<Employee_Type>(empTypeCB.SelectedValue.ToString(), out status);
            try
            {
                if (status == Employee_Type.Developer)
                {
                    Service1Client empService = new Service1Client();
                    emplist.ItemsSource = empService.getDeveloperEmployees().OrderBy(c => c.First_Name); 
                    empService.Close();
                }
                else if (status == Employee_Type.Technical_Support)
                {
                    Service1Client empService = new Service1Client();
                    emplist.ItemsSource = empService.getTechnical_SupportEmployees().OrderBy(c => c.First_Name);
                    empService.Close();
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("employeeSchedule_empTypeCB_SelectionChanged", ex);   
                MessageBox.Show("There is a problem with connection to the server please check it and try again.");
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            rbSchedule.IsChecked = true;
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
                emplist.ItemsSource = empService.getDeveloperEmployees().OrderBy(c => c.First_Name); 
                empService.Close();
                emplist.SelectedItem = emplist.Items[0];
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("employeeSchedule_Window_Loaded", ex);   
                MessageBox.Show("There is a problem with connection to the server please check it and try again.");
            }
        }

        private void emplistS_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (rbSchedule.IsChecked == true)
            {
                getSchedule();
            }
            else
            {
                getGrid();
            }
        }

        private void getSchedule()
        {
            IEmployee selected = (IEmployee)emplist.SelectedItem;
            try
            {
                if (selected != null)
                {
                    Service1Client empService = new Service1Client();
                    Schedules ssss = new Schedules(selected, (int)cbYears.SelectedValue, (int)cbMonths.SelectedIndex + 1);
                    ss2.Children.Clear();
                    ss2.Children.Add(ssss);
                    //ststusDG.ItemsSource = empService.getMonthly_Schedule(selected.Id, (int)cbYears.SelectedValue, (int)cbMonths.SelectedIndex + 1);
                    empService.Close();
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("employeeSchedule_getSchedule", ex);   
            }
        }

        private void getGrid()
        {
            IEmployee selected = (IEmployee)emplist.SelectedItem;
            try
            {
                if (selected != null)
                {
                    Service1Client empService = new Service1Client();
                    Schedules2 ssss = new Schedules2(selected, (int)cbYears.SelectedValue, (int)cbMonths.SelectedIndex + 1);
                    ss2.Children.Clear();
                    ss2.Children.Add(ssss);
                    //ststusDG.ItemsSource = empService.getMonthly_Schedule(selected.Id, (int)cbYears.SelectedValue, (int)cbMonths.SelectedIndex + 1);
                    empService.Close();
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("employeeSchedule_getGrid", ex);
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void cbYears_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (rbSchedule.IsChecked == true)
            {
                getSchedule();
            }
            else
            {
                getGrid();
            }
        }

        private void cbMonths_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (rbSchedule.IsChecked == true)
            {
                getSchedule();
            }
            else
            {
                getGrid();
            }
        }

        private void changeView_Click(object sender, RoutedEventArgs e)
        {
            if (rbSchedule.IsChecked == true)
            {
                getSchedule();
            }
            else
            {
                getGrid();
            }
        }
    }
}
