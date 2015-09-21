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
    /// Interaction logic for transactionDetailsByDay.xaml
    /// </summary>
    public partial class transactionDetailsByDay : Window
    {
        IEmployee empID;
        ReportItem item;
        //DateTime date;
        bool isedited = false;
        public bool edited
        {
            get { return isedited; }
        }
        public transactionDetailsByDay(Guid userId, IEmployee _emp, ReportItem _item)
        {
            empID = _emp;
            item = _item;
            this.userId = userId;
            //date = new DateTime(_date.Year, _date.Month, _date.Day, 0, 0, 0);
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                transByDay.Title = string.Format("Transactions Details in {0}", item.date.ToLongDateString());
                Service1Client empService = new Service1Client();
                ststusDG.ItemsSource = empService.getAttendance_TransactionByNameDate(empID.Id, item.date);
                empService.Close();
                actiontypeCB.ItemsSource = Enum.GetValues(typeof(Transaction_Type));
                actiontypeCB.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("transactionDetailsByDay_Window_Loaded", ex);     
            }

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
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

        private void addAction_Click(object sender, RoutedEventArgs e)
        {
            try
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
                Transaction_Type actionType = (Transaction_Type)actiontypeCB.SelectedItem;
                DateTime newDate = new DateTime(item.date.Year, item.date.Month, item.date.Day, hour, min, 0);

                Service1Client empService = new Service1Client();

                switch (actionType)
                {
                    case Transaction_Type.Check_In:
                        string message = string.Format("Adding Checked In at {0}", newDate);
                        if (MessageBox.Show(message, "Check In Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                        {
                            empService.doSpecifiedAction(userId,empID.Id, newDate, Transaction_Type.Check_In);
                        }
                        break;
                    case Transaction_Type.Check_Out:
                        message = string.Format("Adding Checked Out at {0}", newDate);
                        if (MessageBox.Show(message, "Check Out Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                        {
                            empService.doSpecifiedAction(userId, empID.Id, newDate, Transaction_Type.Check_Out);
                        }
                        break;
                    case Transaction_Type.Step_In:
                        message = string.Format("Adding Stepped Out at {0}", newDate);
                        if (MessageBox.Show(message, "Step Out Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                        {
                            empService.doSpecifiedAction(userId, empID.Id, newDate, Transaction_Type.Step_In);
                        }
                        break;
                    case Transaction_Type.Step_Out:
                        message = string.Format("Adding Stepped In at {0}", newDate);
                        if (MessageBox.Show(message, "Step In Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                        {
                            empService.doSpecifiedAction(userId, empID.Id, newDate, Transaction_Type.Step_Out);
                        }
                        break;
                    case Transaction_Type.Extend:
                        message = string.Format("Adding Extended In at {0}", newDate);
                        if (MessageBox.Show(message, "Step In Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                        {
                            empService.doSpecifiedAction(userId, empID.Id, newDate, Transaction_Type.Extend);
                        }
                        break;
                    default:
                        break;
                }
                ststusDG.ItemsSource = empService.getAttendance_TransactionByNameDate(empID.Id, item.date);
                isedited = true;
                empService.Close();
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("transactionDetailsByDay_addAction_Click", ex);
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            IAttendance_Transaction itemAttend = (IAttendance_Transaction)ststusDG.SelectedItem;
            try
            {
                if (MessageBox.Show("Selected item will be deleted, Are you sure ?", "Delete Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    Service1Client empService = new Service1Client();
                    empService.deleteSpecifiedAction(itemAttend.Id);
                    ststusDG.ItemsSource = empService.getAttendance_TransactionByNameDate(empID.Id, item.date);
                    empService.Close();
                    isedited = true;
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("transactionDetailsByDay_MenuItem_Click", ex);
            }
        }

        public Guid userId { get; set; }
    }
}
