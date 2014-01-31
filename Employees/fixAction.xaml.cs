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
    /// Interaction logic for fixAction.xaml
    /// </summary>
    public partial class fixAction : Window
    {
        public fixAction()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Service1Client empService = new Service1Client();
                dgActions.ItemsSource = empService.getAtt_TransByTwoDays(FingerprintCapturer.CurrEmployee.Id);
                empService.Close();
            }
            catch (Exception)
            {
            }
        }

        private childItem FindVisualChild<childItem>(DependencyObject obj) where childItem : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                if (child != null && child is childItem)
                    return (childItem)child;
                else
                {
                    childItem childOfChild = FindVisualChild<childItem>(child);
                    if (childOfChild != null)
                        return childOfChild;
                }
            }
            return null;
        }

        private void dgActions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //ComboBox element = (ComboBox)this.Descendents().OfType<FrameworkElement>().FirstOrDefault(fe => fe.Name == "cbDay");
            //if (element!= null)
            //{
            //    element.Items.Add("Today");
            //    element.Items.Add("Yesterday");
            //    //element.Items.Add(DateTime.Now.Date);
            //    //element.Items.Add(DateTime.Now.AddDays(-1).Date);
            //    element.SelectedIndex = 0;
            //    //target.IsChecked = true;
            //}

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            dgActions.UnselectAll();
        }

        private void btnIncH_Click(object sender, RoutedEventArgs e)
        {
            TextBox element = (TextBox)this.Descendents().OfType<FrameworkElement>().FirstOrDefault(fe => fe.Name == "txtHour");
            int val = Convert.ToInt32(element.Text);
            if (val < 12)
            {
                element.Text = (val + 1).ToString();
            }
            else
            {
                element.Text = "1";
            }
        }

        private void btnDecH_Click(object sender, RoutedEventArgs e)
        {
            TextBox element = (TextBox)this.Descendents().OfType<FrameworkElement>().FirstOrDefault(fe => fe.Name == "txtHour");
            int val = Convert.ToInt32(element.Text);
            if (val > 1)
            {
                element.Text = (val - 1).ToString();
            }
            else
            {
                element.Text = "12";
            }
        }

        private void btnIncM_Click(object sender, RoutedEventArgs e)
        {
            TextBox element = (TextBox)this.Descendents().OfType<FrameworkElement>().FirstOrDefault(fe => fe.Name == "txtMin");
            int val = Convert.ToInt32(element.Text);
            if (val < 59)
            {
                element.Text = (val + 1).ToString();
            }
            else
            {
                element.Text = "00";
            }
        }

        private void btnDecM_Click(object sender, RoutedEventArgs e)
        {
            TextBox element = (TextBox)this.Descendents().OfType<FrameworkElement>().FirstOrDefault(fe => fe.Name == "txtMin");
            int val = Convert.ToInt32(element.Text);
            if (val - 1 == 0)
            {
                element.Text = "00";
            }
            else if (val > 0)
            {
                element.Text = (val - 1).ToString();
            }
            else
            {
                element.Text = "59";
            }
        }

        private void btnAM_Click(object sender, RoutedEventArgs e)
        {
            TextBox element = (TextBox)this.Descendents().OfType<FrameworkElement>().FirstOrDefault(fe => fe.Name == "txtAM");
            if (element.Text == "AM")
            {
                element.Text = "PM";
            }
            else
            {
                element.Text = "AM";
            }
        }

        private void btnPM_Click(object sender, RoutedEventArgs e)
        {
            TextBox element = (TextBox)this.Descendents().OfType<FrameworkElement>().FirstOrDefault(fe => fe.Name == "txtAM");
            if (element.Text == "AM")
            {
                element.Text = "PM";
            }
            else
            {
                element.Text = "AM";
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            int hour = Convert.ToInt32(((TextBox)this.Descendents().OfType<FrameworkElement>().FirstOrDefault(fe => fe.Name == "txtHour")).Text);
            int min = Convert.ToInt32(((TextBox)this.Descendents().OfType<FrameworkElement>().FirstOrDefault(fe => fe.Name == "txtMin")).Text);
            string txtam = ((TextBox)this.Descendents().OfType<FrameworkElement>().FirstOrDefault(fe => fe.Name == "txtAM")).Text;
            if (txtam == "PM" && hour < 12)
            {
                hour += 12;
            }
            if (txtam == "AM" && hour == 12)
            {
                hour = 0;
            }
            ComboBox cb = (ComboBox)this.Descendents().OfType<FrameworkElement>().FirstOrDefault(fe => fe.Name == "cbDay");
            DateTime day = DateTime.Now;
            if (cb.SelectedValue.ToString() == "Yesterday")
            {
                day = day.AddDays(-1);
            }
            IAttendance_Transaction dgr = (IAttendance_Transaction)dgActions.SelectedItem;
            //TimeSpan ts = new TimeSpan(hour, min, 0);
            DateTime newDate = new DateTime(dgr.Transaction_Date.Year, dgr.Transaction_Date.Month, day.Day, hour, min, 0);
            try
            {
                //Service1Client empService = new Service1Client();
                //empService.fixAttendanceTrans(dgr.Id, newDate);
                //dgActions.ItemsSource = empService.getAtt_TransByTwoDays(FingerprintCapturer.CurrEmployee.Id);
                //empService.Close();
            }
            catch (Exception)
            {
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

    }
}
