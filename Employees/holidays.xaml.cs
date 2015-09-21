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
using Employees.ServiceReference1;

namespace Employees
{
    /// <summary>
    /// Interaction logic for holidays.xaml
    /// </summary>
    public partial class holidays : Window
    {
        public holidays()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Service1Client empService = new Service1Client();
                dgHolidays.ItemsSource = empService.getHolidays();
                empService.Close();
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("holidays", ex);  
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dpHoliday.SelectedDate != null)
                {
                    Service1Client empService = new Service1Client();
                    empService.addHoliday(dpHoliday.SelectedDate.Value, txtDesc.Text);
                    dgHolidays.ItemsSource = empService.getHolidays();
                    empService.Close();
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("holidays", ex);
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MessageBox.Show("All selected rows will be deleted ?", "Delete Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    Service1Client empService = new Service1Client();
                    foreach (var item in dgHolidays.SelectedItems)
                    {
                        IHolidays holid = (IHolidays)item;
                        empService.deleteHoliday(holid.Id);
                    }
                    dgHolidays.ItemsSource = empService.getHolidays();
                    empService.Close();
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("holidays", ex);
            }
        }
    }
}
