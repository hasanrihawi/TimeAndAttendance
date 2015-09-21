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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Employees.ServiceReference1;

namespace Employees
{
    /// <summary>
    /// Interaction logic for Schedules2.xaml
    /// </summary>
    public partial class Schedules2 : UserControl
    {
        IEmployee emp;
        int year;
        int month;
        public Schedules2(IEmployee _emp, int _year, int _month)
        {
            InitializeComponent();
            emp = _emp;
            year = _year;
            month = _month;
            this.Loaded += new RoutedEventHandler(Schedules_Loaded);
        }

        private void Schedules_Loaded(object sender, RoutedEventArgs e)
        {
            Service1Client empService = new Service1Client();
            ststusDG.ItemsSource = empService.getMonthly_Schedule(emp.Id,year,month);
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("All selected rows will be deleted ?", "Delete Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    Service1Client empService = new Service1Client();
                    foreach (var item in ststusDG.SelectedItems)
                    {
                        IMonthly_Schedule monthSeched = (IMonthly_Schedule)item;
                        empService.deleteSpecifiedSchedule(monthSeched.Id);
                    }
                    ststusDG.ItemsSource = empService.getMonthly_Schedule(emp.Id, year, month);
                    empService.Close();
                }
                catch (Exception ex)
                {
                    Log.Instance.ErrorException("Schedules2_", ex);               
                }
            }
        }
    }
}
