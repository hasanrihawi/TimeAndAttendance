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
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using Telerik.Windows.Controls;

namespace Employees
{
    /// <summary>
    /// Interaction logic for empMonthlyReport.xaml
    /// </summary>
    public partial class empMonthlyReport : Window
    {
        public empMonthlyReport(Guid userID)
        {
            InitializeComponent();
            this.userID = userID;
        }
        static bool[] columnsState = null;
        private Guid userID;

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ReportManager.report = new List<ReportItem>();
            empTypeCB.ItemsSource = Enum.GetValues(typeof(Employee_Type));
            empTypeCB.SelectedItem = Employee_Type.Developer;
            var months = System.Globalization.DateTimeFormatInfo.InvariantInfo.MonthNames;
            dpStart.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dpEnd.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
            try
            {
                Service1Client empService = new Service1Client();
                emplist.ItemsSource = empService.getDeveloperEmployees().OrderBy(c => c.First_Name);
                empService.Close();
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("empMonthlyReport_Window_Loaded", ex);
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
            try
            {
                if ((IEmployee)emplist.SelectedItem != null)
                {
                    busyIND.IsEnabled = true;
                    busyIND.IsBusy = true;
                    BackgroundWorker bw = new BackgroundWorker();
                    // this allows our worker to report progress during work
                    bw.WorkerReportsProgress = true;
                    // what to do in the background thread
                    bw.DoWork += new DoWorkEventHandler(
                    delegate(object o, DoWorkEventArgs args)
                    {
                        IEmployee thEmp = null;
                        DateTime sDate = new DateTime();
                        DateTime eDate = new DateTime();
                        Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            thEmp = (IEmployee)emplist.SelectedItem;
                            sDate = dpStart.SelectedDate.Value;
                            eDate = dpEnd.SelectedDate.Value;
                        }));
                        Thread.Sleep(50);
                        ReportManager.getSelectedEmployeeReport(thEmp, sDate, eDate);
                    });

                    // what to do when progress changed (update the progress bar for example)
                    bw.ProgressChanged += new ProgressChangedEventHandler(
                    delegate(object o, ProgressChangedEventArgs args)
                    {
                    });

                    // what to do when worker completes its task (notify the user)
                    bw.RunWorkerCompleted += new RunWorkerCompletedEventHandler(
                    delegate(object o, RunWorkerCompletedEventArgs args)
                    {
                        busyIND.IsBusy = false;
                        ststusDG.ItemsSource = ReportManager.report;
                    });
                    bw.RunWorkerAsync();
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("empMonthlyReport_emplistS_SelectionChanged", ex);
            }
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
                Log.Instance.ErrorException("empMonthlyReport_empTypeCB_SelectionChanged", ex);
                MessageBox.Show("There is a problem with connection to the server please check it and try again.");
            }
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                busyIND.IsBusy = true;
                StringBuilder message = ReportManager.htmlMessageBody((IEmployee)emplist.SelectedItem, dpStart.SelectedDate.Value, dpEnd.SelectedDate.Value);
                System.Net.NetworkCredential SMTPUserInfo = new System.Net.NetworkCredential("REDACTED", GetPassword());
                //string message = string.Format("{0} {1} had {2} at {3}", employee.First_Name.ToUpper(), employee.Last_Name.ToUpper(), type.ToString(), DateTime.Now);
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
                busyIND.IsBusy = false;
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("empMonthlyReport_Button_Click", ex);
                Mouse.OverrideCursor = null;
            }
        }

        private void ststusDG_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                ReportItem item = (ReportItem)ststusDG.SelectedItem;
                //DateTime detailTime = new DateTime(item..Year, DateTime.Now.Month, item.day);
                IEmployee selected = (IEmployee)emplist.SelectedItem;
                transactionDetailsByDay tdbd = new transactionDetailsByDay(userID, selected, item);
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
            catch (Exception ex)
            {
                Log.Instance.ErrorException("ststusDG_MouseDoubleClick", ex);
            }
        }

        public BitmapImage getImageFromBytearray(byte[] imageData)
        {
            try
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
            catch (Exception ex)
            {
                Log.Instance.ErrorException("getImageFromBytearray", ex);
                return null;
            }
        }

        private void btnFinalReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                IEmployee selected = (IEmployee)emplist.SelectedItem;
                if (selected != null)
                {
                    ReportManager.getFinalReport(selected, dpStart.SelectedDate.Value, dpEnd.SelectedDate.Value);
                    empFinalReport empFReport = new empFinalReport(selected.Id, getImageFromBytearray(selected.Image), string.Format("{0} {1}", selected.First_Name, selected.Last_Name));
                    empFReport.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("btnFinalReport_Click", ex);
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            IEmployee emp = (IEmployee)emplist.SelectedItem;
            if (emp != null)
            {
                SaveReport(emp, ReportManager.htmlMessageBody(emp, dpStart.SelectedDate.Value, dpEnd.SelectedDate.Value), dpEnd.SelectedDate.Value);
            }
        }

        private string SaveReport(IEmployee emp, StringBuilder report, DateTime dateofReport)
        {
            try
            {
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                saveFileDialog1.Filter = "html file|*.html";
                saveFileDialog1.Title = "Save an html File";
                saveFileDialog1.FileName = string.Format("{0} {1} {2}.html", emp.First_Name, emp.Last_Name, dateofReport.ToLongDateString());
                // If the file name is not an empty string open it for saving.
                if (saveFileDialog1.FileName != "" && saveFileDialog1.ShowDialog().Value)
                {
                    System.IO.File.WriteAllText(saveFileDialog1.FileName, report.ToString());
                    System.Diagnostics.Process.Start(saveFileDialog1.FileName);
                }
                return saveFileDialog1.FileName;
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("empMonthlyReport_Button_Click", ex);
                return null;
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            IEmployee emp = (IEmployee)emplist.SelectedItem;
            if (emp != null)
            {
                SaveReport(emp, ReportManager.finalReportAsHTML(emp, dpStart.SelectedDate.Value, dpEnd.SelectedDate.Value), dpStart.SelectedDate.Value);
            }
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            try
            {
                IEmployee emp = (IEmployee)emplist.SelectedItem;
                if (emp != null)
                {
                    string fileName = string.Format("{0} {1}.html", emp.First_Name, emp.Last_Name);
                    System.IO.File.WriteAllText(fileName, ReportManager.finalReportAsHTML((IEmployee)emplist.SelectedItem, dpStart.SelectedDate.Value, dpEnd.SelectedDate.Value).ToString());
                    System.Diagnostics.Process.Start(fileName);
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("empMonthlyReport_openSavedReport", ex);
            }
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            try
            {
                List<string> columnsName = new List<string>();
                if (columnsState == null)
                {
                    columnsState = new bool[ststusDG.Columns.Count];
                    int counter = 0;
                    foreach (var item in ststusDG.Columns)
                    {
                        columnsState[counter] = true;
                        counter++;
                    }
                }
                int i = 0;
                foreach (var item in ststusDG.Columns)
                {
                    columnsName.Add(item.Header.ToString());
                    //columnsState[i] = true;
                    i++;
                }
                columnsSelect cs = new columnsSelect(columnsName.ToArray(), columnsState);
                Point relativePoint = btnColumns.TransformToAncestor(empMonthlyWindow)
                              .Transform(new Point(0, 0));

                cs.Left = relativePoint.X + 15;
                cs.Top = relativePoint.Y + 15;
                if (cs.ShowDialog() == true)
                {
                    columnsState = cs.columnsState;
                    for (int k = 0; k < columnsState.Count(); k++)
                    {
                        ststusDG.Columns[k].IsVisible = columnsState[k] == true ? true : false;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("empMonthlyReport_columnSelect", ex);
            }
        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            try
            {
                DateTime date = dpStart.SelectedDate.Value;
                date = date.AddMonths(-1);
                dpStart.SelectedDate = new DateTime(date.Year, date.Month, 1);
                dpEnd.SelectedDate = new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));
                if ((IEmployee)emplist.SelectedItem != null)
                {
                    busyIND.IsEnabled = true;
                    busyIND.IsBusy = true;
                    BackgroundWorker bw = new BackgroundWorker();
                    // this allows our worker to report progress during work
                    bw.WorkerReportsProgress = true;
                    // what to do in the background thread
                    bw.DoWork += new DoWorkEventHandler(
                    delegate(object o, DoWorkEventArgs args)
                    {
                        IEmployee thEmp = null;
                        DateTime sDate = new DateTime();
                        DateTime eDate = new DateTime();
                        Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            thEmp = (IEmployee)emplist.SelectedItem;
                            sDate = dpStart.SelectedDate.Value;
                            eDate = dpEnd.SelectedDate.Value;
                        }));
                        Thread.Sleep(50);
                        ReportManager.getSelectedEmployeeReport(thEmp, sDate, eDate);
                    });

                    // what to do when worker completes its task (notify the user)
                    bw.RunWorkerCompleted += new RunWorkerCompletedEventHandler(
                    delegate(object o, RunWorkerCompletedEventArgs args)
                    {
                        busyIND.IsBusy = false;
                        ststusDG.ItemsSource = ReportManager.report;
                    });

                    bw.RunWorkerAsync();
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("empMonthlyReport_getSelectedEmployeeReport", ex);
            }
        }

        private void Button_Click_7(object sender, RoutedEventArgs e)
        {
            try
            {
                DateTime date = dpStart.SelectedDate.Value;
                date = date.AddMonths(1);
                dpStart.SelectedDate = new DateTime(date.Year, date.Month, 1);
                dpEnd.SelectedDate = new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));
                busyIND.IsEnabled = true;
                if ((IEmployee)emplist.SelectedItem != null)
                {
                    busyIND.IsBusy = true;
                    BackgroundWorker bw = new BackgroundWorker();
                    // this allows our worker to report progress during work
                    bw.WorkerReportsProgress = true;
                    // what to do in the background thread
                    bw.DoWork += new DoWorkEventHandler(
                    delegate(object o, DoWorkEventArgs args)
                    {
                        IEmployee thEmp = null;
                        DateTime sDate = new DateTime();
                        DateTime eDate = new DateTime();
                        Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            thEmp = (IEmployee)emplist.SelectedItem;
                            sDate = dpStart.SelectedDate.Value;
                            eDate = dpEnd.SelectedDate.Value;
                        }));
                        Thread.Sleep(50);
                        ReportManager.getSelectedEmployeeReport(thEmp, sDate, eDate);
                    });

                    // what to do when progress changed (update the progress bar for example)
                    bw.ProgressChanged += new ProgressChangedEventHandler(
                    delegate(object o, ProgressChangedEventArgs args)
                    {
                    });

                    // what to do when worker completes its task (notify the user)
                    bw.RunWorkerCompleted += new RunWorkerCompletedEventHandler(
                    delegate(object o, RunWorkerCompletedEventArgs args)
                    {
                        busyIND.IsBusy = false;
                        ststusDG.ItemsSource = ReportManager.report;
                    });

                    bw.RunWorkerAsync();
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("empMonthlyReport_Getreport", ex);
            }
        }
    }
}
