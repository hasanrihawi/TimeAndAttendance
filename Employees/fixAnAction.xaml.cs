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
    /// Interaction logic for fixAnAction.xaml
    /// </summary>
    public partial class fixAnAction : Window
    {
        public fixAnAction()
        {
            InitializeComponent();
        }

        private void btnDoAction_Click(object sender, RoutedEventArgs e)
        {
            int hour = Convert.ToInt32(txtHour.Text);
            int min = Convert.ToInt32(txtMin.Text);
            string txtam = txtAM.Text;
            if (txtam == "PM" && hour < 12)
            {
                hour += 12;
            }
            if (txtam == "AM" && hour == 12)
            {
                hour = 0;
            }
            DateTime day = DateTime.Now;
            if (cbDay.SelectedValue.ToString() == "Yesterday")
            {
                day = day.AddDays(-1);
            }
            DateTime newDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, day.Day, hour, min, 0);

            var button = (Button)sender;
            var x = button.Name;
            Service1Client empService = new Service1Client();

            switch (button.Name)
            {
                case "btnCheckIn":
                    string message = string.Format("You will be Checked In at {0}", newDate);
                    if (MessageBox.Show(message, "Check In Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        empService.doSpecifiedAction(FingerprintCapturer.CurrEmployee.Id, newDate, Transaction_Type.Check_In);
                    }
                    break;
                case "btnCheckOut":
                    message = string.Format("You will be Checked Out at {0}", newDate);
                    if (MessageBox.Show(message, "Check Out Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        empService.doSpecifiedAction(FingerprintCapturer.CurrEmployee.Id, newDate, Transaction_Type.Check_Out);
                    }
                    break;
                case "btnStepOut":
                    message = string.Format("You will be Stepped Out at {0}", newDate);
                    if (MessageBox.Show(message, "Step Out Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        empService.doSpecifiedAction(FingerprintCapturer.CurrEmployee.Id, newDate, Transaction_Type.Step_Out);
                    }
                    break;
                case "btnStepIn":
                    message = string.Format("You will be Stepped In at {0}", newDate);
                    if (MessageBox.Show(message, "Step In Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        empService.doSpecifiedAction(FingerprintCapturer.CurrEmployee.Id, newDate, Transaction_Type.Step_In);
                    }
                    break;
                default:
                    break;
            }
            empService.Close();
            vertify();


            //IAttendance_Transaction dgr = (IAttendance_Transaction)dgActions.SelectedItem;
            ////TimeSpan ts = new TimeSpan(hour, min, 0);
            //DateTime newDate = new DateTime(dgr.Transaction_Date.Year, dgr.Transaction_Date.Month, day.Day, hour, min, 0);
            //Service1Client empService = new Service1Client();
            //empService.fixAttendanceTrans(dgr.Id, newDate);
            //dgActions.ItemsSource = empService.getAtt_TransByTwoDays(FingerprintCapturer.CurrEmployee.Id);
            //empService.Close();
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            vertify();
        }

        private void vertify()
        {
            int chechedIn = 0;
            int chechedOut = 0;
            int countStepIn = 0;
            int countStepOut = 0;
            try
            {
                Service1Client empService = new Service1Client();
                chechedIn = empService.getCheckedIN(FingerprintCapturer.CurrEmployee.Id);
                chechedOut = empService.getCheckedOUT(FingerprintCapturer.CurrEmployee.Id);
                countStepIn = empService.getStepedINCount(FingerprintCapturer.CurrEmployee.Id);
                countStepOut = empService.getStepedOUTCount(FingerprintCapturer.CurrEmployee.Id);
                empService.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("There is a problem in connection to the server...");
            }
            #region logic for check in && check out
            if (chechedIn == chechedOut)
            {
                btnCheckOut.Visibility = Visibility.Hidden;
                btnCheckIn.Visibility = Visibility.Visible;
                //btnCheckOut.Visibility = Visibility.Visible;
            }
            else
            {
                btnCheckIn.Visibility = Visibility.Hidden;
                if (chechedIn > chechedOut)
                {
                    btnCheckIn.Visibility = Visibility.Hidden;
                    btnCheckOut.Visibility = Visibility.Visible;
                }
                else
                {
                    btnCheckIn.Visibility = Visibility.Visible;
                    btnCheckOut.Visibility = Visibility.Hidden;
                }
            }
            #endregion
            #region logic for step in && step out
            if (chechedIn != 0 && chechedOut < chechedIn)
            {
                if (countStepIn == countStepOut)
                {
                    btnStepIn.Visibility = Visibility.Hidden;
                    btnStepOut.Visibility = Visibility.Visible;
                    btnCheckOut.Visibility = Visibility.Visible;
                }
                else
                {
                    btnCheckOut.Visibility = Visibility.Hidden;
                    if (countStepOut > countStepIn)
                    {
                        btnStepOut.Visibility = Visibility.Hidden;
                        btnStepIn.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        btnStepOut.Visibility = Visibility.Visible;
                        btnStepIn.Visibility = Visibility.Hidden;
                    }
                }
            }
            else
            {
                btnStepOut.Visibility = Visibility.Hidden;
                btnStepIn.Visibility = Visibility.Hidden;
            }
            #endregion
        }

    }
}
