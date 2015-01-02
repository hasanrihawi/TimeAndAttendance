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
using System.IO;
using Employees.ServiceReference1;

namespace Employees
{
    /// <summary>
    /// Interaction logic for Vacations.xaml
    /// </summary>
    public partial class Vacations : Window
    {
        IEmployee employee;
        public Vacations(IEmployee emp)
        {
            employee = emp;
            InitializeComponent();
        }

        private void handelCheckingEvent(object sender, RoutedEventArgs e)
        {
            if (rbFullDay.IsChecked == true)
            {
                rpEndDate.Visibility = Visibility.Hidden;
                gbTimes.Visibility = Visibility.Hidden;
            }
            else if (rbMultiplt.IsChecked == true)
            {
                rpEndDate.Visibility = Visibility.Visible;
                gbTimes.Visibility = Visibility.Hidden;
            }
            else if (rbPartialDay.IsChecked == true)
            {
                rpEndDate.Visibility = Visibility.Hidden;
                gbTimes.Visibility = Visibility.Visible;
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

        private void btnIncH_ClickE(object sender, RoutedEventArgs e)
        {
            TextBox element = (TextBox)this.Descendents().OfType<FrameworkElement>().FirstOrDefault(fe => fe.Name == "txtHourE");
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

        private void btnDecH_ClickE(object sender, RoutedEventArgs e)
        {
            TextBox element = (TextBox)this.Descendents().OfType<FrameworkElement>().FirstOrDefault(fe => fe.Name == "txtHourE");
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

        private void btnIncM_ClickE(object sender, RoutedEventArgs e)
        {
            TextBox element = (TextBox)this.Descendents().OfType<FrameworkElement>().FirstOrDefault(fe => fe.Name == "txtMinE");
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

        private void btnDecM_ClickE(object sender, RoutedEventArgs e)
        {
            TextBox element = (TextBox)this.Descendents().OfType<FrameworkElement>().FirstOrDefault(fe => fe.Name == "txtMinE");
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

        private void btnAM_ClickE(object sender, RoutedEventArgs e)
        {
            TextBox element = (TextBox)this.Descendents().OfType<FrameworkElement>().FirstOrDefault(fe => fe.Name == "txtAME");
            if (element.Text == "AM")
            {
                element.Text = "PM";
            }
            else
            {
                element.Text = "AM";
            }
        }

        private void btnPM_ClickE(object sender, RoutedEventArgs e)
        {
            TextBox element = (TextBox)this.Descendents().OfType<FrameworkElement>().FirstOrDefault(fe => fe.Name == "txtAME");
            if (element.Text == "AM")
            {
                element.Text = "PM";
            }
            else
            {
                element.Text = "AM";
            }
        }

        public BitmapImage getImageFromBytearray(byte[] imageData)
        {
            if (imageData == null)
                return null;
            MemoryStream strm = new MemoryStream();
            strm.Write(imageData, 0, imageData.Length);
            strm.Position = 0;
            System.Drawing.Image img = System.Drawing.Image.FromStream(strm);

            BitmapImage bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            MemoryStream memoryStream = new MemoryStream();
            img.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Bmp);
            memoryStream.Seek(0, SeekOrigin.Begin);
            bitmapImage.StreamSource = memoryStream;
            bitmapImage.EndInit();
            return bitmapImage;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            rbFullDay.IsChecked = true;
            empPic.Source = getImageFromBytearray(employee.Image);
            txtName.Text = string.Format("{0} {1}", employee.First_Name, employee.Last_Name);
            try
            {
                Vertify();
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("Vacations_Window_Loaded", ex);
                MessageBox.Show("There is a problem with connection to the server please check it and try again.");
            }
        }

        private void Vertify()
        {
            Service1Client empService = new Service1Client();
            int days = empService.getVacationsThisYear(employee.Id, DateTime.Now.Year);
            int hours = (int)empService.getLeavesThisYear(employee.Id, DateTime.Now.Year).Value.TotalHours;
            int addToDays = hours / 9;
            hours -= addToDays * 9;
            txtVacations.Text = days + " Days";
            txtLeaves.Text = addToDays + " Days and " + hours + " Hours";
            empService.Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnaddAttend_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Service1Client empService = new Service1Client();
                #region start hour
                int hour = Convert.ToInt32(txtHour.Text);
                //int min = Convert.ToInt32(txtMin.Text);
                string txtam = txtAM.Text;
                if (txtam == "PM" && hour < 12)
                {
                    hour += 12;
                }
                if (txtam == "AM" && hour == 12)
                {
                    hour = 0;
                }
                #endregion
                #region end hour
                int hourE = Convert.ToInt32(txtHourE.Text);
                //int minE = Convert.ToInt32(txtMinE.Text);
                string txtamE = txtAME.Text;
                if (txtamE == "PM" && hourE < 12)
                {
                    hourE += 12;
                }
                if (txtamE == "AM" && hourE == 12)
                {
                    hourE = 0;
                }
                #endregion
                if (rbFullDay.IsChecked == true)
                {
                    empService.newAttend(employee.Id, dpStart.SelectedDate.Value.Date, dpStart.SelectedDate.Value.Date, 0, 24, Schedule_Type.Vacation, txtRemarks.Text);
                }
                else if (rbMultiplt.IsChecked == true)
                {
                    empService.newAttend(employee.Id, dpStart.SelectedDate.Value.Date, dpEnd.SelectedDate.Value.Date, 0, 24, Schedule_Type.Vacation, txtRemarks.Text);
                }
                else if (rbPartialDay.IsChecked == true)
                {
                    empService.newAttend(employee.Id, dpStart.SelectedDate.Value, dpStart.SelectedDate.Value, hour, hourE, Schedule_Type.leave, txtRemarks.Text);
                }
                empService.Close();
                Vertify();
                MessageBox.Show("saved");
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("Vacations_btnaddAttend_Click", ex);
                MessageBox.Show("There is a problem with connection to the server please check it and try again.");
            }
        }

    }
}
