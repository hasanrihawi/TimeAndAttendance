using Employees.ServiceReference1;
using Microsoft.Win32;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Security;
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
    /// Interaction logic for empMonthlyReport.xaml
    /// </summary>
    public partial class empMonthlyReport : Window
    {
        public empMonthlyReport()
        {
            InitializeComponent();
        }
        static bool isFullColumns = true;
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            empTypeCB.ItemsSource = Enum.GetValues(typeof(Employee_Type));
            empTypeCB.SelectedItem = Employee_Type.Developer;
            var months = System.Globalization.DateTimeFormatInfo.InvariantInfo.MonthNames;
            dpStart.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dpEnd.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year,DateTime.Now.Month));
            try
            {
                Service1Client empService = new Service1Client();
                emplist.ItemsSource = await empService.getDeveloperEmployeesAsync();
                empService.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("There is a problem with connection to the server please check it and try again.");
            }
        }

        public static SecureString GetPassword(string clearPass = "REDACTED")
        {
            SecureString pass = new SecureString();
            for (int i = 0; i < clearPass.Length; i += 2)
            {
                pass.AppendChar(clearPass[i]);
            }
            return pass;
        }

        private void emplistS_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if ((IEmployee)emplist.SelectedItem != null)
            {
                Mouse.OverrideCursor = Cursors.Wait;
                ReportManager.getSelectedEmployeeReport((IEmployee)emplist.SelectedItem, dpStart.SelectedDate.Value, dpEnd.SelectedDate.Value);
                Mouse.OverrideCursor = null;
            }
            ststusDG.ItemsSource = ReportManager.report;
        }

        private async void empTypeCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Employee_Type status;
            Enum.TryParse<Employee_Type>(empTypeCB.SelectedValue.ToString(), out status);
            try
            {
                if (status == Employee_Type.Developer)
                {
                    Service1Client empService = new Service1Client();
                    emplist.ItemsSource = await empService.getDeveloperEmployeesAsync();
                    empService.Close();
                }
                else if (status == Employee_Type.Technical_Support)
                {
                    Service1Client empService = new Service1Client();
                    emplist.ItemsSource = await empService.getTechnical_SupportEmployeesAsync();
                    empService.Close();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("There is a problem with connection to the server please check it and try again.");
            }
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Mouse.OverrideCursor = Cursors.Wait;
                StringBuilder message = ReportManager.htmlMessageBody((IEmployee)emplist.SelectedItem, dpStart.SelectedDate.Value, dpEnd.SelectedDate.Value);
                System.Net.NetworkCredential SMTPUserInfo = new System.Net.NetworkCredential("REDACTED", GetPassword());
                //string message = string.Format("{0} {1} had {2} at {3}", FingerprintCapturer.CurrEmployee.First_Name.ToUpper(), FingerprintCapturer.CurrEmployee.Last_Name.ToUpper(), type.ToString(), DateTime.Now);
                MailMessage mail = new MailMessage("REDACTED", ((IEmployee)emplist.SelectedItem).Email, "Monthly Report", "your monthly report is in Attachments");
                //NetworkCredential auth = new NetworkCredential("REDACTED",secur
                SmtpClient client = new SmtpClient("mail.messagingengine.com", 587);
                string fileName = string.Format("{0} {1}.html", ((IEmployee)emplist.SelectedItem).First_Name, ((IEmployee)emplist.SelectedItem).Last_Name);
                System.IO.File.WriteAllText(fileName, message.ToString());
                mail.Attachments.Add(new Attachment(fileName));

                client.EnableSsl = true;
                mail.IsBodyHtml = true;
                client.Credentials = SMTPUserInfo;
                await client.SendMailAsync(mail);
                Mouse.OverrideCursor = null;
                MessageBox.Show("Email Sent");
            }
            catch (Exception)
            {
                Mouse.OverrideCursor = null;
            }
        }

        private void ststusDG_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ReportItem item = (ReportItem)ststusDG.SelectedItem;
            DateTime detailTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, item.day);
            IEmployee selected = (IEmployee)emplist.SelectedItem;
            transactionDetailsByDay tdbd = new transactionDetailsByDay(selected.Id, detailTime);
            tdbd.ShowDialog();
            if (tdbd.edited == true)
            {
                if ((IEmployee)emplist.SelectedItem != null)
                {
                    Mouse.OverrideCursor = Cursors.Wait;
                    ReportManager.getSelectedEmployeeReport((IEmployee)emplist.SelectedItem, dpStart.SelectedDate.Value, dpEnd.SelectedDate.Value);
                    Mouse.OverrideCursor = null;
                }
                ststusDG.ItemsSource = ReportManager.report;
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

        private void btnFinalReport_Click(object sender, RoutedEventArgs e)
        {
            IEmployee selected = (IEmployee)emplist.SelectedItem;
            if (selected != null)
            {
                ReportManager.getFinalReport(selected, dpStart.SelectedDate.Value, dpEnd.SelectedDate.Value);
                empFinalReport empFReport = new empFinalReport(getImageFromBytearray(selected.Image), string.Format("{0} {1}", selected.First_Name, selected.Last_Name));
                empFReport.ShowDialog();
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            IEmployee emp = (IEmployee)emplist.SelectedItem;
            if (emp != null)
            {
                SaveReport(emp, ReportManager.htmlMessageBody(emp, dpStart.SelectedDate.Value, dpEnd.SelectedDate.Value));
            }
        }

        private string SaveReport(IEmployee emp, StringBuilder report)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "html file|*.html";
            saveFileDialog1.Title = "Save an html File";
            saveFileDialog1.FileName = string.Format("{0} {1} {2}.html", emp.First_Name, emp.Last_Name, DateTime.Now.ToLongDateString());
            // If the file name is not an empty string open it for saving.
            if (saveFileDialog1.FileName != "" && saveFileDialog1.ShowDialog().Value)
            {
                System.IO.File.WriteAllText(saveFileDialog1.FileName, report.ToString());
                System.Diagnostics.Process.Start(saveFileDialog1.FileName);     
            }
            return saveFileDialog1.FileName;
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            IEmployee emp = (IEmployee)emplist.SelectedItem;
            if (emp != null)
            {
                SaveReport(emp, ReportManager.finalReportAsHTML(emp, dpStart.SelectedDate.Value, dpEnd.SelectedDate.Value));
            }
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            IEmployee emp = (IEmployee)emplist.SelectedItem;
            if (emp != null)
            {
                string fileName = string.Format("{0} {1}.html", FingerprintCapturer.CurrEmployee.First_Name, FingerprintCapturer.CurrEmployee.Last_Name);
                System.IO.File.WriteAllText(fileName, ReportManager.finalReportAsHTML((IEmployee)emplist.SelectedItem, dpStart.SelectedDate.Value, dpEnd.SelectedDate.Value).ToString());
                System.Diagnostics.Process.Start(fileName);
            }
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            if (isFullColumns)
            {
                ststusDG.Columns[2].Visibility = Visibility.Hidden;
                ststusDG.Columns[4].Visibility = Visibility.Hidden;
                ststusDG.Columns[6].Visibility = Visibility.Hidden;
                ststusDG.Columns[7].Visibility = Visibility.Hidden;
                ststusDG.Columns[8].Visibility = Visibility.Hidden;
                ststusDG.Columns[10].Visibility = Visibility.Hidden;
                ststusDG.Columns[14].Visibility = Visibility.Hidden;
                isFullColumns = false;
                btnColumns.Background = Brushes.Chartreuse;
            }
            else
            {
                ststusDG.Columns[2].Visibility = Visibility.Visible;
                ststusDG.Columns[4].Visibility = Visibility.Visible;
                ststusDG.Columns[6].Visibility = Visibility.Visible;
                ststusDG.Columns[7].Visibility = Visibility.Visible;
                ststusDG.Columns[8].Visibility = Visibility.Visible;
                ststusDG.Columns[10].Visibility = Visibility.Visible;
                ststusDG.Columns[14].Visibility = Visibility.Visible;
                isFullColumns = true;
                btnColumns.Background = Brushes.White;
            }
            //
        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            DateTime date = dpStart.SelectedDate.Value;
            date= date.AddMonths(-1);
            dpStart.SelectedDate = new DateTime(date.Year, date.Month, 1);
            dpEnd.SelectedDate = new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));
            if ((IEmployee)emplist.SelectedItem != null)
            {
                Mouse.OverrideCursor = Cursors.Wait;
                ReportManager.getSelectedEmployeeReport((IEmployee)emplist.SelectedItem, dpStart.SelectedDate.Value, dpEnd.SelectedDate.Value);
                Mouse.OverrideCursor = null;
            }
            ststusDG.ItemsSource = ReportManager.report;
        }

        private void Button_Click_7(object sender, RoutedEventArgs e)
        {
            DateTime date = dpStart.SelectedDate.Value;
            date=date.AddMonths(1);
            dpStart.SelectedDate = new DateTime(date.Year, date.Month, 1);
            dpEnd.SelectedDate = new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));
            if ((IEmployee)emplist.SelectedItem != null)
            {
                Mouse.OverrideCursor = Cursors.Wait;
                ReportManager.getSelectedEmployeeReport((IEmployee)emplist.SelectedItem, dpStart.SelectedDate.Value, dpEnd.SelectedDate.Value);
                Mouse.OverrideCursor = null;
            }
            ststusDG.ItemsSource = ReportManager.report;
        }
    }
}
