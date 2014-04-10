using Employees.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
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
        IEmployee employee;
        public fixAnAction(IEmployee _emp)
        {
            InitializeComponent();
            employee = _emp;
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
            DateTime newDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hour, min, 0);
            if (cbDay.SelectedItem != null)
            {
                if (cbDay.SelectedIndex == 1)
                {
                    newDate = newDate.AddDays(-1);
                }
                #region do specifed action
                var button = (Button)sender;
                var x = button.Name;
                try
                {
                    Service1Client empService = new Service1Client();
                    switch (button.Name)
                    {
                        case "btnCheckIn":
                            string message = string.Format("You will be Checked In at {0}", newDate);
                            if (MessageBox.Show(message, "Check In Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                            {
                                empService.doSpecifiedAction(employee.Id, newDate, Transaction_Type.Check_In);
                                MainWindow.sendEmail(Transaction_Type.Check_In, employee);
                            }
                            break;
                        case "btnCheckOut":
                            message = string.Format("You will be Checked Out at {0}", newDate);
                            if (MessageBox.Show(message, "Check Out Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                            {
                                empService.doSpecifiedAction(employee.Id, newDate, Transaction_Type.Check_Out);
                                MainWindow.sendEmail(Transaction_Type.Check_Out, employee);
                            }
                            break;
                        case "btnStepOut":
                            message = string.Format("You will be Stepped Out at {0}", newDate);
                            if (MessageBox.Show(message, "Step Out Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                            {
                                empService.doSpecifiedAction(employee.Id, newDate, Transaction_Type.Step_Out);
                                MainWindow.sendEmail(Transaction_Type.Step_Out, employee);
                            }
                            break;
                        case "btnStepIn":
                            message = string.Format("You will be Stepped In at {0}", newDate);
                            if (MessageBox.Show(message, "Step In Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                            {
                                empService.doSpecifiedAction(employee.Id, newDate, Transaction_Type.Step_In);
                                MainWindow.sendEmail(Transaction_Type.Step_In, employee);
                            }
                            break;
                        default:
                            break;
                    }
                    empService.Close();
                    vertify();
                }
                catch (Exception ex)
                {
                    Log.Instance.ErrorException("fixAnAction", ex);
                    vertify();
                }
                #endregion
            }
            else
            {
                MessageBox.Show("Please select the day and correct time for your action ...");
            }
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
            IAttendance_Transaction lastAction = null;
            try
            {
                Service1Client empService = new Service1Client();
                lastAction = empService.getLastAction(employee.Id);
                empService.Close();
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("fixAnAction_vertify", ex);
                MessageBox.Show("There is a problem in connection to the server...");
            }
            #region logic for check in && check out && step in && step out
            if (lastAction == null || lastAction.Transaction_Type == Transaction_Type.Check_Out)
            {
                btnCheckIn.Visibility = Visibility.Visible;
                btnCheckOut.Visibility = Visibility.Hidden;
                btnStepOut.Visibility = Visibility.Hidden;
                btnStepIn.Visibility = Visibility.Hidden;
            }
            else if (lastAction.Transaction_Type == Transaction_Type.Check_In)
            {
                btnCheckIn.Visibility = Visibility.Hidden;
                btnCheckOut.Visibility = Visibility.Visible;
                btnStepOut.Visibility = Visibility.Visible;
                btnStepIn.Visibility = Visibility.Hidden;
            }
            else if (lastAction.Transaction_Type == Transaction_Type.Step_Out)
            {
                btnCheckIn.Visibility = Visibility.Hidden;
                btnCheckOut.Visibility = Visibility.Hidden;
                btnStepOut.Visibility = Visibility.Hidden;
                btnStepIn.Visibility = Visibility.Visible;
            }
            else if (lastAction.Transaction_Type == Transaction_Type.Step_In)
            {
                btnCheckIn.Visibility = Visibility.Hidden;
                btnCheckOut.Visibility = Visibility.Visible;
                btnStepOut.Visibility = Visibility.Visible;
                btnStepIn.Visibility = Visibility.Hidden;
            }
            #endregion
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

    }
}
