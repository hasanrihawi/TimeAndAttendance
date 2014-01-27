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

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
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
                FingerprintCapturer.getSelectedEmployeeReport((IEmployee)emplist.SelectedItem, (int)cbYears.SelectedValue, (int)cbMonths.SelectedIndex + 1);
                Mouse.OverrideCursor = null;
            }
            ststusDG.ItemsSource = FingerprintCapturer.report;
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
                //else
                //{
                //    Service1Client empService = new Service1Client();
                //    emplist.ItemsSource = await empService.getEmployeesAsync();
                //    empService.Close();
                //}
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
                StringBuilder message = FingerprintCapturer.htmlMessageBody((IEmployee)emplist.SelectedItem);
                System.Net.NetworkCredential SMTPUserInfo = new System.Net.NetworkCredential("REDACTED", GetPassword());
                //string message = string.Format("{0} {1} had {2} at {3}", FingerprintCapturer.CurrEmployee.First_Name.ToUpper(), FingerprintCapturer.CurrEmployee.Last_Name.ToUpper(), type.ToString(), DateTime.Now);
                MailMessage mail = new MailMessage("REDACTED", ((IEmployee)emplist.SelectedItem).Email, "Monthly Report", "your monthly report is in Attachments");
                //NetworkCredential auth = new NetworkCredential("REDACTED",secur
                SmtpClient client = new SmtpClient("mail.messagingengine.com", 587);

                string fileName = string.Format("{0} {1}.html", ((IEmployee)emplist.SelectedItem).First_Name, ((IEmployee)emplist.SelectedItem).Last_Name);
                System.IO.File.WriteAllText(fileName, FingerprintCapturer.htmlMessageBody((IEmployee)emplist.SelectedItem).ToString());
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
                    FingerprintCapturer.getSelectedEmployeeReport((IEmployee)emplist.SelectedItem, (int)cbYears.SelectedValue, (int)cbMonths.SelectedIndex + 1);
                    Mouse.OverrideCursor = null;
                }
                ststusDG.ItemsSource = FingerprintCapturer.report;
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
                FingerprintCapturer.getFinalReport(selected);
                empFinalReport empFReport = new empFinalReport(getImageFromBytearray(selected.Image), string.Format("{0} {1}", selected.First_Name, selected.Last_Name), FingerprintCapturer.mondatoryHours, FingerprintCapturer.attendedHours, FingerprintCapturer.delayshours, FingerprintCapturer.numberOfFiexedRows, FingerprintCapturer.workDays, FingerprintCapturer.attendedDays, FingerprintCapturer.holidayDays, FingerprintCapturer.vacationDays, FingerprintCapturer.weekendDays, FingerprintCapturer.leavesHours);
                empFReport.ShowDialog();
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            IEmployee emp = (IEmployee)emplist.SelectedItem;
            if (emp != null)
            {
                SaveReport(emp, FingerprintCapturer.htmlMessageBody(emp));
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

        private void cbYears_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if ((IEmployee)emplist.SelectedItem != null)
            {
                Mouse.OverrideCursor = Cursors.Wait;
                FingerprintCapturer.getSelectedEmployeeReport((IEmployee)emplist.SelectedItem, (int)cbYears.SelectedValue, (int)cbMonths.SelectedIndex + 1);
                Mouse.OverrideCursor = null;
            }
            ststusDG.ItemsSource = FingerprintCapturer.report;
        }

        private void cbMonths_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if ((IEmployee)emplist.SelectedItem != null)
            {
                Mouse.OverrideCursor = Cursors.Wait;
                FingerprintCapturer.getSelectedEmployeeReport((IEmployee)emplist.SelectedItem, (int)cbYears.SelectedValue, (int)cbMonths.SelectedIndex + 1);
                Mouse.OverrideCursor = null;
            }
            ststusDG.ItemsSource = FingerprintCapturer.report;
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            IEmployee emp = (IEmployee)emplist.SelectedItem;
            if (emp != null)
            {
                SaveReport(emp, FingerprintCapturer.finalReportAsHTML(emp));
            }
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            IEmployee emp = (IEmployee)emplist.SelectedItem;
            if (emp != null)
            {
                string fileName = string.Format("{0} {1}.html", FingerprintCapturer.CurrEmployee.First_Name, FingerprintCapturer.CurrEmployee.Last_Name);
                System.IO.File.WriteAllText(fileName, FingerprintCapturer.finalReportAsHTML((IEmployee)emplist.SelectedItem).ToString());
                System.Diagnostics.Process.Start(fileName);
            }
        }
    }

    public class ReportItem
    {
        public ReportItem(int day, string dayAsString, Schedule_Type type, Nullable<DateTime> start_time, Nullable<DateTime> end_time, Nullable<DateTime> actual_attend,
            Nullable<DateTime> actual_leave, TransactionsResult transResult, Nullable<TimeSpan> Delay, Nullable<TimeSpan> mondatory_hours,
            Nullable<TimeSpan> attendance_hours, IsExtended extended, Nullable<TimeSpan> break_hours, Nullable<TimeSpan> leave_hours)
        {
            this.day = day;
            this.dayAsString = dayAsString;
            this.type = type;
            this.start_time = start_time;
            this.end_time = end_time;
            this.actual_attend = actual_attend;
            this.actual_leave = actual_leave;
            this.transResult = transResult;
            this.Delay = Delay;
            this.mondatory_hours = mondatory_hours;
            this.attendance_hours = attendance_hours;
            this.extended = extended;
            this.break_hours = break_hours;
            this.leave_hours = leave_hours;
        }
        public int day { get; set; }
        public string dayAsString { get; set; }
        public Schedule_Type type { get; set; }
        public Nullable<DateTime> start_time { get; set; }
        public Nullable<DateTime> end_time { get; set; }
        public Nullable<DateTime> actual_attend { get; set; }
        public Nullable<DateTime> actual_leave { get; set; }
        public TransactionsResult transResult { get; set; }
        public Nullable<TimeSpan> Delay { get; set; }
        public Nullable<TimeSpan> mondatory_hours { get; set; }
        public Nullable<TimeSpan> attendance_hours { get; set; }
        public IsExtended extended { get; set; }
        public Nullable<TimeSpan> break_hours { get; set; }
        public Nullable<TimeSpan> leave_hours { get; set; }
    }

    public enum IsExtended : int
    {
        No = 1,
        Yes = 2
    }

    public enum TransactionsResult : int
    {
        Ok = 1,
        Incomplete = 2,
        ActionsError = 3,
        TimeError = 4
    }

}
