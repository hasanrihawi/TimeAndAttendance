using Employees.ServiceReference1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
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
using WpfAnimatedGif;

namespace Employees
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        TimeSpan workedHours = new TimeSpan();
        TimeSpan breakHours = new TimeSpan();
        List<ReportItem> report = new List<ReportItem>();
        System.Windows.Threading.DispatcherTimer dispatcherTimer = new System.Windows.Threading.DispatcherTimer();
        #region final report items
        TimeSpan mondatoryHours = new TimeSpan();
        TimeSpan attendedHours = new TimeSpan();
        TimeSpan delayshours = new TimeSpan();
        int numberOfFiexedRows = 0;
        int workDays = 0;
        int attendedDays = 0;
        int holidayDays = 0;
        int vacationDays = 0;
        int weekendDays = 0;
        TimeSpan? leavesNum = new TimeSpan();
        #endregion
        private void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            // code goes here
            btnClose.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            dispatcherTimer.Stop();
        }

        private DPFP.Capture.Capture Capturer;

        void Instance_FingerprintScanned(object sender, FingerSannedEventArgs e)
        {
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    var controller = ImageBehavior.GetAnimationController(fingurePrint);
                    controller.Play();
                }
                catch (Exception)
                {
                    tryVertify();
                }
            }));
        }

        private void tryVertify()
        {
            try
            {
                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    startTimer(60);
                    BitmapSource ss = FingerprintCapturer.Process();
                    if (FingerprintCapturer.Vertified)
                    {
                        Vertify();
                    }
                    else if (FingerprintCapturer.ConnectionError == true)
                    {
                        MessageBox.Show("There is a problem with connection to the server please check it and try again.");
                    }
                    else
                    {
                        Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            mainLabel.Text = string.Format("Please Try Again ...");
                            var uri = new Uri("pack://application:,,,/images/finger_reader.gif");
                            var bitmap = new BitmapImage(uri);
                            ImageBehavior.SetAnimatedSource(fingurePrint, bitmap);
                            UnVertify();
                        }));
                    }
                    //Check if this fingerpring is not existed in the db
                }));
            }
            catch (Exception)
            {
            }
        }

        private void AnimationCompleted(object sender, RoutedEventArgs e)
        {
            tryVertify();
        }

        private void Vertify()
        {
            ClaculateWorkHours();
            #region get last action

            IAttendance_Transaction lastAction = null;
            try
            {
                Service1Client empService = new Service1Client();
                lastAction = empService.getLastAction(FingerprintCapturer.CurrEmployee.Id);
                empService.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("There is a problem in connection to the server...");
            }
            #endregion
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                #region UI actions and setting work and break hours
                DockPanel.SetDock(spScanFingre, Dock.Left);
                spActions.Visibility = Visibility.Visible;
                infoSP.Visibility = Visibility.Visible;
                mainLabel.Text = string.Format("{0} {1}", FingerprintCapturer.CurrEmployee.First_Name, FingerprintCapturer.CurrEmployee.Last_Name);
                txtWorkH.Text = string.Format("{0} Hours {1} Minutes {2} Seconds", workedHours.Hours, workedHours.Minutes, workedHours.Seconds);
                txtBreakH.Text = string.Format("{0} Hours {1} Minutes {2} Seconds", breakHours.Hours, breakHours.Minutes, breakHours.Seconds);
                #endregion
                try
                {
                    #region get Today transactions
                    Service1Client empService = new Service1Client();
                    ststusDG.ItemsSource = empService.getAttendance_TransactionByNameDate(FingerprintCapturer.CurrEmployee.Id, DateTime.Now);
                    empService.Close();
                    #endregion
                    #region set the user image
                    if (FingerprintCapturer.CurrEmployee.Image != null)
                    {
                        ImageBehavior.SetAnimatedSource(fingurePrint, getImageFromBytearray(FingerprintCapturer.CurrEmployee.Image));
                    }
                    else
                    {
                        var uri = new Uri("pack://application:,,,/images/unknown-person.jpg");
                        var bitmap = new BitmapImage(uri);
                        ImageBehavior.SetAnimatedSource(fingurePrint, bitmap);
                    }
                    #endregion
                    #region set the admin button visibility
                    if (FingerprintCapturer.CurrEmployee.Is_Admin == true)
                    {
                        adminMI.IsEnabled = true;
                        btnEmps.IsEnabled = true;
                    }
                    else
                    {

                        adminMI.IsEnabled = false;
                        btnEmps.IsEnabled = true;
                    }
                    #endregion
                    #region logic for check in && check out && step in && step out && extend
                    empService = new Service1Client();
                    if (empService.getExtendOrNot(FingerprintCapturer.CurrEmployee.Id, DateTime.Now))
                    {
                        btnExtend.Visibility = Visibility.Hidden;
                    }
                    else
                    {
                        btnExtend.Visibility = Visibility.Visible;
                    }
                    empService.Close();
                    if (lastAction == null || lastAction.Transaction_Type == Transaction_Type.Check_Out)
                    {
                        btnCheckIn.Visibility = Visibility.Visible;
                        btnCheckOut.Visibility = Visibility.Hidden;
                        btnStepOut.Visibility = Visibility.Hidden;
                        btnStepIn.Visibility = Visibility.Hidden;
                        btnExtend.Visibility = Visibility.Hidden;
                    }
                    else if (lastAction.Transaction_Type == Transaction_Type.Check_In)
                    {
                        btnCheckIn.Visibility = Visibility.Hidden;
                        btnCheckOut.Visibility = Visibility.Visible;
                        btnStepOut.Visibility = Visibility.Visible;
                        btnStepIn.Visibility = Visibility.Hidden;
                        btnExtend.Visibility = Visibility.Visible;
                    }
                    else if (lastAction.Transaction_Type == Transaction_Type.Step_Out)
                    {
                        btnCheckIn.Visibility = Visibility.Hidden;
                        btnCheckOut.Visibility = Visibility.Hidden;
                        btnStepOut.Visibility = Visibility.Hidden;
                        btnStepIn.Visibility = Visibility.Visible;
                        btnExtend.Visibility = Visibility.Visible;
                    }
                    else if (lastAction.Transaction_Type == Transaction_Type.Step_In)
                    {
                        btnCheckIn.Visibility = Visibility.Hidden;
                        btnCheckOut.Visibility = Visibility.Visible;
                        btnStepOut.Visibility = Visibility.Visible;
                        btnStepIn.Visibility = Visibility.Hidden;
                        btnExtend.Visibility = Visibility.Visible;
                    }
                    #endregion
                }
                catch (Exception)
                {
                }
            }));
        }

        private void ClaculateWorkHours()
        {
            try
            {
                #region defintions
                workedHours = new TimeSpan();
                breakHours = new TimeSpan();
                IAttendance_Transaction checkedIn;
                IAttendance_Transaction checkedOut;
                IAttendance_Transaction stepIn = new IAttendance_Transaction();
                IAttendance_Transaction stepOut = new IAttendance_Transaction();
                IAttendance_Transaction lastItem = new IAttendance_Transaction();
                #endregion
                #region get the first checkIn today

                Service1Client empService = new Service1Client();
                List<IAttendance_Transaction> trans = empService.getAttendance_TransactionByNameDate(FingerprintCapturer.CurrEmployee.Id, DateTime.Now).ToList();
                empService.Close();
                List<IAttendance_Transaction> temp = trans.Where(s => s.Transaction_Type == Transaction_Type.Check_In).ToList();
                temp.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                checkedIn = temp.FirstOrDefault();
                lastItem = checkedIn;

                #endregion
                if (checkedIn != null)
                {
                    #region get all trans after first chech in and sort thenm

                    List<IAttendance_Transaction> nowtrans = trans.Where(s => s.Transaction_Date > checkedIn.Transaction_Date).ToList();
                    nowtrans.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));

                    #endregion
                    #region handle all today actions

                    foreach (var item in nowtrans)
                    {
                        if (item.Transaction_Type == Transaction_Type.Step_Out)
                        {
                            stepOut = item;
                            workedHours += stepOut.Transaction_Date - lastItem.Transaction_Date;
                            lastItem = item;
                        }
                        else if (item.Transaction_Type == Transaction_Type.Step_In)
                        {
                            stepIn = item;
                            breakHours += stepIn.Transaction_Date - lastItem.Transaction_Date;
                            lastItem = item;
                        }
                        else if (item.Transaction_Type == Transaction_Type.Check_Out)
                        {
                            checkedOut = item;
                            workedHours += checkedOut.Transaction_Date - lastItem.Transaction_Date;
                            lastItem = item;
                        }
                        else if (item.Transaction_Type == Transaction_Type.Check_In)
                        {
                            checkedIn = item;
                            //breakHours += checkedIn.Transaction_Date - lastItem.Transaction_Date;
                            lastItem = item;
                        }
                    }

                    #endregion
                    #region continue calculating time for both work and break hours untill check out
                    if (lastItem != null && (lastItem.Transaction_Type != Transaction_Type.Check_Out))
                    {
                        if (lastItem.Transaction_Type == Transaction_Type.Step_In || lastItem.Transaction_Type == Transaction_Type.Check_In)
                        {
                            workedHours += DateTime.Now - lastItem.Transaction_Date;
                        }
                        else if (lastItem.Transaction_Type == Transaction_Type.Step_Out)
                        {
                            breakHours += DateTime.Now - lastItem.Transaction_Date;
                        }
                    }
                    #endregion
                }
                else
                {
                    #region get the work and break hours for yesturday
                    DateTime date = DateTime.Now.AddDays(-1);
                    int currYear = date.Year;
                    int currMonth = date.Month;
                    int day = date.Day;
                    #region calculate Work and Break Hours
                    #region defintions
                    workedHours = new TimeSpan();
                    breakHours = new TimeSpan();
                    checkedIn = new IAttendance_Transaction();
                    checkedOut = new IAttendance_Transaction();
                    stepIn = new IAttendance_Transaction();
                    stepOut = new IAttendance_Transaction();
                    lastItem = new IAttendance_Transaction();
                    TransactionsResult transResult = TransactionsResult.Ok;

                    #endregion
                    #region get the first checkIn today

                    empService = new Service1Client();
                    trans = empService.getAttendTransByIDDate(FingerprintCapturer.CurrEmployee.Id, currYear, currMonth, day).ToList();
                    trans.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                    temp = trans.Where(s => s.Transaction_Type == Transaction_Type.Check_In).ToList();
                    temp.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                    checkedIn = temp.FirstOrDefault();
                    lastItem = checkedIn;

                    #endregion
                    if (checkedIn != null)
                    {
                        #region get all trans after first check in and sort them and if today transactions not completed, trying to complete it from next days actions
                        if (trans.LastOrDefault().Transaction_Type != Transaction_Type.Check_Out)
                        {
                            DateTime nextDate = new DateTime(currYear, currMonth, day);
                            nextDate = nextDate.AddDays(1);
                            List<IAttendance_Transaction> nextDayTrans = empService.getAttendTransByIDDate(FingerprintCapturer.CurrEmployee.Id, currYear, currMonth, nextDate.Day).ToList();
                            nextDayTrans.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                            foreach (var item in nextDayTrans)
                            {
                                if (trans.LastOrDefault().Transaction_Type == Transaction_Type.Step_Out)
                                {
                                    if (item.Transaction_Type == Transaction_Type.Step_In)
                                    {
                                        trans.Add(item);
                                    }
                                }
                                else if (trans.LastOrDefault().Transaction_Type == Transaction_Type.Step_In)
                                {
                                    if (item.Transaction_Type == Transaction_Type.Step_Out || item.Transaction_Type == Transaction_Type.Check_Out)
                                    {
                                        trans.Add(item);
                                    }
                                }
                                else if (trans.LastOrDefault().Transaction_Type == Transaction_Type.Check_In)
                                {
                                    if (item.Transaction_Type == Transaction_Type.Step_Out || item.Transaction_Type == Transaction_Type.Check_Out)
                                    {
                                        trans.Add(item);
                                    }
                                }
                                else if (trans.LastOrDefault().Transaction_Type == Transaction_Type.Check_Out)
                                {
                                    break;
                                }
                            }
                        }
                        #endregion
                        #region handle all today actions
                        List<IAttendance_Transaction> nowtrans = trans.Where(s => s.Transaction_Date > checkedIn.Transaction_Date).ToList();
                        nowtrans.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                        foreach (var item in nowtrans)
                        {
                            #region after check in we accept Step_Out,Check_Out

                            if (lastItem.Transaction_Type == Transaction_Type.Check_In)
                            {
                                if (item.Transaction_Type == Transaction_Type.Step_Out)
                                {
                                    stepOut = item;
                                    workedHours += stepOut.Transaction_Date - lastItem.Transaction_Date;
                                    lastItem = item;
                                }
                                else if (item.Transaction_Type == Transaction_Type.Check_Out)
                                {
                                    checkedOut = item;
                                    workedHours += checkedOut.Transaction_Date - lastItem.Transaction_Date;
                                    lastItem = item;
                                }
                                else
                                {
                                    transResult = TransactionsResult.ActionsError;
                                }
                            }
                            #endregion
                            #region after step out we accept Step_In

                            else if (lastItem.Transaction_Type == Transaction_Type.Step_Out)
                            {
                                if (item.Transaction_Type == Transaction_Type.Step_In)
                                {
                                    stepIn = item;
                                    breakHours += stepIn.Transaction_Date - lastItem.Transaction_Date;
                                    lastItem = item;
                                }
                                else
                                {
                                    transResult = TransactionsResult.ActionsError;
                                }
                            }
                            #endregion
                            #region after step in we accept Step_Out,Check_Out

                            else if (lastItem.Transaction_Type == Transaction_Type.Step_In)
                            {
                                if (item.Transaction_Type == Transaction_Type.Step_Out)
                                {
                                    stepOut = item;
                                    workedHours += stepOut.Transaction_Date - lastItem.Transaction_Date;
                                    lastItem = item;
                                }
                                else if (item.Transaction_Type == Transaction_Type.Check_Out)
                                {
                                    checkedOut = item;
                                    workedHours += checkedOut.Transaction_Date - lastItem.Transaction_Date;
                                    lastItem = item;
                                }
                                else
                                {
                                    transResult = TransactionsResult.ActionsError;
                                }
                            }
                            #endregion
                            #region after Check out we accept Check_In

                            else if (lastItem.Transaction_Type == Transaction_Type.Check_Out)
                            {
                                if (item.Transaction_Type == Transaction_Type.Check_In)
                                {
                                    checkedIn = item;
                                    lastItem = item;
                                }
                                else
                                {
                                    transResult = TransactionsResult.ActionsError;
                                }
                            }
                            #endregion
                        }
                        #endregion
                        #region decide the final state for this day

                        if (lastItem != null && (lastItem.Transaction_Type != Transaction_Type.Check_Out) && transResult != TransactionsResult.ActionsError)
                        {
                            transResult = TransactionsResult.Incomplete;
                        }
                        #endregion
                    }
                    empService.Close();
                    #endregion
                    #endregion
                }
            }
            catch (Exception)
            {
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
            catch (Exception)
            {
                return null;
            }
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                menuMain.Visibility = Visibility.Hidden;
                Capturer = new DPFP.Capture.Capture();				// Create a capture operation.
                //adminMI.IsEnabled = false;
                if (null != Capturer)
                {
                    Capturer.EventHandler = FingerprintCapturer.Instance;
                }
                FingerprintCapturer.Instance.FingerprintScanned += new EventHandler<FingerSannedEventArgs>(Instance_FingerprintScanned);
                UnVertify();
                Service1Client empService = new Service1Client();
                await empService.getEmployeesAsync();
                empService.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("There is a problem with connection to the server please check it and try again.");
            }
        }

        private void UnVertify()
        {
            infoSP.Visibility = Visibility.Hidden;
            spActions.Visibility = Visibility.Hidden;
            //spProfile.Visibility = Visibility.Hidden;
            DockPanel.SetDock(spScanFingre, Dock.Top);
            adminMI.IsEnabled = false;
            btnEmps.IsEnabled = false;
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                dispatcherTimer.Stop();
                NewEmployee ne = new NewEmployee();
                ne.ShowDialog();
                startTimer(60);
            }
            catch (Exception)
            {
            }
        }

        private void btnCheckIn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Service1Client empService = new Service1Client();
                empService.checkIn(FingerprintCapturer.CurrEmployee.Id);
                Vertify();
                empService.Close();
                //startTimer(1);
                btnClose.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                sendEmail(Transaction_Type.Check_In);
            }
            catch (Exception)
            {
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

        private void startTimer(int sec)
        {
            try
            {
                dispatcherTimer.Tick += new EventHandler(dispatcherTimer_Tick);
                dispatcherTimer.Interval = new TimeSpan(0, 0, sec);
                dispatcherTimer.Start();
            }
            catch (Exception)
            {
            }
        }

        private void btnCheckOut_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Service1Client empService = new Service1Client();
                empService.checkOut(FingerprintCapturer.CurrEmployee.Id);
                Vertify();
                empService.Close();
                //startTimer(1);
                btnClose.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                sendEmail(Transaction_Type.Check_Out);
            }
            catch (Exception)
            {
            }
        }

        private void btnStepOut_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Service1Client empService = new Service1Client();
                empService.stepOut(FingerprintCapturer.CurrEmployee.Id);
                Vertify();
                empService.Close();
                //startTimer(1);
                btnClose.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                sendEmail(Transaction_Type.Step_Out);
            }
            catch (Exception)
            {
            }
        }

        private void btnStepIn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Service1Client empService = new Service1Client();
                empService.stepIn(FingerprintCapturer.CurrEmployee.Id);
                Vertify();
                empService.Close();
                //startTimer(1);
                btnClose.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                sendEmail(Transaction_Type.Step_In);
            }
            catch (Exception)
            {
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    mainLabel.Text = string.Format("Please Scan your fingure ...");
                    var uri = new Uri("pack://application:,,,/images/finger_reader.gif");
                    var bitmap = new BitmapImage(uri);
                    ImageBehavior.SetAnimatedSource(fingurePrint, bitmap);
                    UnVertify();
                }));
            }
            catch (Exception)
            {
            }
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                dispatcherTimer.Stop();
                attendance at = new attendance();
                at.ShowDialog();
                startTimer(60);
            }
            catch (Exception)
            {
            }
        }

        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            try
            {
                dispatcherTimer.Stop();
                EmployeesActions emps = new EmployeesActions();
                emps.ShowDialog();
                startTimer(60);
                Vertify();
            }
            catch (Exception)
            {
            }
        }

        private void MenuItem_Click_3(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void MenuItem_Click_4(object sender, RoutedEventArgs e)
        {
            try
            {
                dispatcherTimer.Stop();
                fixAnAction fa = new fixAnAction();
                fa.ShowDialog();
                Vertify();
                startTimer(60);
            }
            catch (Exception)
            {
            }
        }

        private void btnExtend_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Service1Client empService = new Service1Client();
                empService.doSpecifiedAction(FingerprintCapturer.CurrEmployee.Id, DateTime.Now, Transaction_Type.Extend);
                Vertify();
                empService.Close();
                btnClose.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                sendEmail(Transaction_Type.Extend);
            }
            catch (Exception)
            {
            }
        }

        private StringBuilder htmlMessageBody()
        {
            StringBuilder strB = new StringBuilder();
            //create html & table
            strB.AppendLine("<html><body><center><" +
                            "table border='0' align='center' cellpadding='5' cellspacing='0' style='border-collapse:collapse;background-color:#44557E;border:5px solid #5A698D;color:black;font-family:arial,helvetica,sans-serif;text-align:center;'>");
            strB.AppendLine("<tbody>");
            strB.AppendLine("<tr>");
            strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + DateTime.Now.ToLongDateString() + "</td>");
            strB.AppendLine("</tr>");

            //cteate table header
            strB.AppendLine("<tr>");
            strB.AppendLine("<td width='25%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Work Period" + "</td>");
            strB.AppendLine("<td width='25%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + workedHours.ToString(@"hh\:mm") + "</td>");
            strB.AppendLine("</tr>");

            strB.AppendLine("<tr>");
            strB.AppendLine("<td width='25%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Break Period" + "</td>");
            strB.AppendLine("<td width='25%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + breakHours.ToString(@"hh\:mm") + "</td>");
            strB.AppendLine("</tr>");

            strB.AppendLine("<tr>");
            strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + "Detials" + "</td>");
            strB.AppendLine("</tr>");
            try
            {
                #region get Today transactions

                Service1Client empService = new Service1Client();
                List<IAttendance_Transaction> actions = empService.getAttendance_TransactionByNameDate(FingerprintCapturer.CurrEmployee.Id, DateTime.Now).ToList();
                empService.Close();
                #endregion
                //create table body
                strB.AppendLine("<tr>");
                //var rows = GetDataGridRows(dg);
                foreach (var item in actions)
                {
                    strB.AppendLine("<tr>");
                    strB.AppendLine("<td style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + item.Transaction_Type + "</td>");
                    strB.AppendLine("<td width='25%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + item.Transaction_Date.ToString("hh:mm tt") + "</td>");
                    strB.AppendLine("</tr>");
                }
            }
            catch (Exception)
            {
            }
            strB.AppendLine("</tbody>");
            ////table footer & end of html file
            strB.AppendLine("</table></center></body></html>");
            return strB;
        }

        private async void sendEmail(Transaction_Type type)
        {
            try
            {
                StringBuilder message = htmlMessageBody();
                System.Net.NetworkCredential SMTPUserInfo = new System.Net.NetworkCredential("REDACTED", GetPassword());
                //string message = string.Format("{0} {1} had {2} at {3}", FingerprintCapturer.CurrEmployee.First_Name.ToUpper(), FingerprintCapturer.CurrEmployee.Last_Name.ToUpper(),type.ToString(), DateTime.Now);
                MailMessage mail = new MailMessage("REDACTED", FingerprintCapturer.CurrEmployee.Email, type.ToString(), message.ToString());
                //NetworkCredential auth = new NetworkCredential("REDACTED",secur
                SmtpClient client = new SmtpClient("mail.messagingengine.com", 587);
                client.EnableSsl = true;
                mail.IsBodyHtml = true;
                client.Credentials = SMTPUserInfo;
                await client.SendMailAsync(mail);
            }
            catch (Exception)
            {
            }
        }

        private void MenuItem_Click_5(object sender, RoutedEventArgs e)
        {
            employeeDetails emd = new employeeDetails(FingerprintCapturer.CurrEmployee);
            emd.ShowDialog();
            Vertify();
        }

        private void MenuItem_Click_6(object sender, RoutedEventArgs e)
        {
            employeeSchedule empsschedule = new employeeSchedule();
            empsschedule.ShowDialog();
        }

        private void MenuItem_Click_7(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MessageBox.Show("The Last action that you did will be deleted, Are you sure ?", "Undo Last Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    Service1Client empservice = new Service1Client();
                    empservice.deleteLastAction(FingerprintCapturer.CurrEmployee.Id);
                    empservice.Close();
                    Vertify();
                }
            }
            catch (Exception)
            {
            }
        }

        private void MenuItem_Click_8(object sender, RoutedEventArgs e)
        {
            empMonthlyReport empReport = new empMonthlyReport();
            empReport.ShowDialog();
        }

        private void getSelectedEmployeeReport()
        {
            try
            {
                Mouse.OverrideCursor = Cursors.Wait;
                int currYear = DateTime.Now.Year;
                int currMonth = DateTime.Now.Month;
                report = new List<ReportItem>();
                IEmployee selected = FingerprintCapturer.CurrEmployee;
                int daysInSelectedMonth = DateTime.DaysInMonth(currYear, currMonth);
                if (selected != null)
                {
                    for (int i = 0; i < daysInSelectedMonth; i++)
                    {
                        #region new report item
                        int day;
                        string dayAsString;
                        Schedule_Type type = Schedule_Type.holiday;
                        Nullable<DateTime> start_time = null;
                        Nullable<DateTime> end_time = null;
                        Nullable<DateTime> actual_attend;
                        Nullable<DateTime> actual_leave;
                        Nullable<TimeSpan> mondatory_hours = null;
                        Nullable<TimeSpan> attendance_hours;
                        Nullable<TimeSpan> delay = null;
                        IsExtended extended = IsExtended.No;
                        Nullable<TimeSpan> break_hours;
                        Nullable<TimeSpan> leave_hours = null;
                        TransactionsResult transResult = TransactionsResult.Ok;
                        #endregion
                        day = i + 1;
                        DateTime dt = new DateTime(currYear, currMonth, day);
                        dayAsString = string.Format("{0}/{1}", day, dt.DayOfWeek.ToString());
                        #region calculate Work and Break Hours
                        #region defintions
                        TimeSpan workedHours = new TimeSpan();
                        TimeSpan breakHours = new TimeSpan();
                        IAttendance_Transaction checkedIn;
                        IAttendance_Transaction checkedOut;
                        IAttendance_Transaction stepIn = new IAttendance_Transaction();
                        IAttendance_Transaction stepOut = new IAttendance_Transaction();
                        IAttendance_Transaction lastItem = new IAttendance_Transaction();

                        #endregion
                        #region get the first checkIn today

                        Service1Client empService = new Service1Client();
                        List<IAttendance_Transaction> trans = empService.getAttendTransByIDDate(selected.Id, currYear, currMonth, i + 1).ToList();
                        trans.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                        List<IAttendance_Transaction> temp = trans.Where(s => s.Transaction_Type == Transaction_Type.Check_In).ToList();
                        temp.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                        checkedIn = temp.FirstOrDefault();
                        lastItem = checkedIn;

                        #endregion
                        if (checkedIn != null)
                        {
                            actual_attend = checkedIn.Transaction_Date;
                            #region get all trans after first check in and sort them and if today transactions not completed, trying to complete it from next days actions
                            if (trans.LastOrDefault().Transaction_Type != Transaction_Type.Check_Out)
                            {
                                DateTime nextDate = new DateTime(currYear, currMonth, i + 1);
                                nextDate = nextDate.AddDays(1);
                                List<IAttendance_Transaction> nextDayTrans = empService.getAttendTransByIDDate(selected.Id, currYear, currMonth, nextDate.Day).ToList();
                                nextDayTrans.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                                foreach (var item in nextDayTrans)
                                {
                                    if (trans.LastOrDefault().Transaction_Type == Transaction_Type.Step_Out)
                                    {
                                        if (item.Transaction_Type == Transaction_Type.Step_In)
                                        {
                                            trans.Add(item);
                                        }
                                        else
                                        {
                                            break;
                                        }
                                    }
                                    else if (trans.LastOrDefault().Transaction_Type == Transaction_Type.Step_In)
                                    {
                                        if (item.Transaction_Type == Transaction_Type.Step_Out || item.Transaction_Type == Transaction_Type.Check_Out)
                                        {
                                            trans.Add(item);
                                        }
                                        else
                                        {
                                            break;
                                        }
                                    }
                                    else if (trans.LastOrDefault().Transaction_Type == Transaction_Type.Check_In)
                                    {
                                        if (item.Transaction_Type == Transaction_Type.Step_Out || item.Transaction_Type == Transaction_Type.Check_Out)
                                        {
                                            trans.Add(item);
                                        }
                                        else
                                        {
                                            break;
                                        }
                                    }
                                    else if (trans.LastOrDefault().Transaction_Type == Transaction_Type.Check_Out)
                                    {
                                        break;
                                    }
                                }
                            }
                            empService.Close();
                            #endregion
                            #region handle all today actions
                            List<IAttendance_Transaction> nowtrans = trans.Where(s => s.Transaction_Date > checkedIn.Transaction_Date).ToList();
                            nowtrans.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                            foreach (var item in nowtrans)
                            {
                                #region after check in we accept Step_Out,Check_Out
                                if (lastItem.Transaction_Type == Transaction_Type.Check_In)
                                {
                                    if (item.Transaction_Type == Transaction_Type.Step_Out)
                                    {
                                        stepOut = item;
                                        workedHours += stepOut.Transaction_Date - lastItem.Transaction_Date;
                                        lastItem = item;
                                    }
                                    else if (item.Transaction_Type == Transaction_Type.Check_Out)
                                    {
                                        checkedOut = item;
                                        workedHours += checkedOut.Transaction_Date - lastItem.Transaction_Date;
                                        lastItem = item;
                                    }
                                    else
                                    {
                                        transResult = TransactionsResult.ActionsError;
                                    }
                                }
                                #endregion
                                #region after step out we accept Step_In

                                else if (lastItem.Transaction_Type == Transaction_Type.Step_Out)
                                {
                                    if (item.Transaction_Type == Transaction_Type.Step_In)
                                    {
                                        stepIn = item;
                                        breakHours += stepIn.Transaction_Date - lastItem.Transaction_Date;
                                        lastItem = item;
                                    }
                                    else
                                    {
                                        transResult = TransactionsResult.ActionsError;
                                    }
                                }
                                #endregion
                                #region after step in we accept Step_Out,Check_Out

                                else if (lastItem.Transaction_Type == Transaction_Type.Step_In)
                                {
                                    if (item.Transaction_Type == Transaction_Type.Step_Out)
                                    {
                                        stepOut = item;
                                        workedHours += stepOut.Transaction_Date - lastItem.Transaction_Date;
                                        lastItem = item;
                                    }
                                    else if (item.Transaction_Type == Transaction_Type.Check_Out)
                                    {
                                        checkedOut = item;
                                        workedHours += checkedOut.Transaction_Date - lastItem.Transaction_Date;
                                        lastItem = item;
                                    }
                                    else
                                    {
                                        transResult = TransactionsResult.ActionsError;
                                    }
                                }
                                #endregion
                                #region after Check out we accept Check_In

                                else if (lastItem.Transaction_Type == Transaction_Type.Check_Out)
                                {
                                    if (item.Transaction_Type == Transaction_Type.Check_In)
                                    {
                                        checkedIn = item;
                                        lastItem = item;
                                    }
                                    else
                                    {
                                        transResult = TransactionsResult.ActionsError;
                                    }
                                }
                                #endregion
                            }
                            #region decide the final state for this day

                            if (lastItem != null && (lastItem.Transaction_Type != Transaction_Type.Check_Out) && transResult != TransactionsResult.ActionsError)
                            {
                                transResult = TransactionsResult.Incomplete;
                            }

                            #endregion
                            if (lastItem != null && (lastItem.Transaction_Type == Transaction_Type.Check_Out))
                            {
                                actual_leave = lastItem.Transaction_Date;
                            }
                            else
                            {
                                actual_leave = null;
                            }
                            attendance_hours = workedHours;
                            break_hours = breakHours;
                            #endregion
                        }
                        else
                        {
                            actual_attend = null;
                            actual_leave = null;
                            attendance_hours = null;
                            break_hours = null;
                        }

                        #endregion
                        #region calculate Schedule time on that day

                        empService = new Service1Client();
                        List<IMonthly_Schedule> schedulesByDay = empService.getDaySechedByIDDate(selected.Id, currYear, currMonth, i + 1).ToList();
                        IMonthly_Schedule todayType;
                        #endregion
                        #region get the day type with make priority with holiday has the max priority and so can overriten any other types
                        bool holid = empService.isDayHoliday(currMonth, i + 1);
                        IMonthly_Schedule holiday = null;
                        if (holid == true)
                        {
                            holiday = new IMonthly_Schedule();
                            holiday.Start_Date = new DateTime(currYear, currMonth, i + 1);
                            holiday.End_Date = new DateTime(currYear, currMonth, i + 1);
                        }
                        //= schedulesByDay.Where(c => c.Type == Schedule_Type.holiday).ToList().LastOrDefault();
                        IMonthly_Schedule weekend = schedulesByDay.Where(c => c.Type == Schedule_Type.Weekend).ToList().LastOrDefault();
                        IMonthly_Schedule vacation = schedulesByDay.Where(c => c.Type == Schedule_Type.Vacation).ToList().LastOrDefault();
                        IMonthly_Schedule leave = schedulesByDay.Where(c => c.Type == Schedule_Type.leave).ToList().LastOrDefault();
                        IMonthly_Schedule attendance = schedulesByDay.Where(c => c.Type == Schedule_Type.Attendance).ToList().LastOrDefault();
                        if (holiday != null)
                        {
                            todayType = holiday;
                            start_time = null;
                            end_time = null;
                            mondatory_hours = null;
                            type = Schedule_Type.holiday;
                        }
                        else if (weekend != null)
                        {
                            todayType = weekend;
                            start_time = null;
                            end_time = null;
                            mondatory_hours = null;
                            type = Schedule_Type.Weekend;
                        }
                        else if (vacation != null)
                        {
                            todayType = vacation;
                            start_time = null;
                            end_time = null;
                            mondatory_hours = null;
                            type = Schedule_Type.Vacation;
                        }
                        else if (attendance != null)
                        {
                            todayType = attendance;
                            start_time = DateTime.Today.Add(attendance.Attend_Start_Time.Value);
                            end_time = DateTime.Today.Add(attendance.Attend_End_Time.Value);
                            if (end_time - start_time > new TimeSpan(6, 0, 0))
                            {
                                TimeSpan? s = end_time - start_time - new TimeSpan(1, 0, 0);
                                mondatory_hours = s.Value;
                            }
                            else
                            {
                                TimeSpan? s = end_time - start_time;
                                mondatory_hours = s.Value;
                            }
                            type = Schedule_Type.Attendance;
                        }


                        if (leave != null)
                        {
                            TimeSpan? s = leave.Attend_End_Time - leave.Attend_Start_Time;
                            leave_hours = s.Value;
                        }

                        #endregion
                        if (actual_attend != null && start_time != null)
                        {
                            if (actual_attend > new DateTime(actual_attend.Value.Year, actual_attend.Value.Month, actual_attend.Value.Day, start_time.Value.Hour, start_time.Value.Minute, 0))
                            {
                                delay = actual_attend - new DateTime(actual_attend.Value.Year, actual_attend.Value.Month, actual_attend.Value.Day, start_time.Value.Hour, start_time.Value.Minute, 0);
                            }
                        }
                        if (empService.getExtendOrNot(selected.Id, new DateTime(currYear, currMonth, day)))
                        {
                            extended = IsExtended.Yes;
                        }
                        else
                        {
                            extended = IsExtended.No;
                        }
                        empService.Close();
                        if (attendance_hours != null)
                        {
                            if (attendance_hours.Value > new TimeSpan(12, 0, 0) && extended != IsExtended.Yes && transResult != TransactionsResult.ActionsError)
                            {
                                transResult = TransactionsResult.TimeError;
                            }
                        }
                        ReportItem reportItem = new ReportItem(day, dayAsString, type, start_time, end_time, actual_attend, actual_leave, transResult, delay, mondatory_hours, attendance_hours, extended, break_hours, leave_hours);
                        report.Add(reportItem);
                    }
                }
                Mouse.OverrideCursor = null;
            }
            catch (Exception)
            {
            }
        }

        private StringBuilder buildhtmlMessageBody()
        {
            StringBuilder strB = new StringBuilder();
            if (FingerprintCapturer.CurrEmployee != null)
            {
                getFinalReport(FingerprintCapturer.CurrEmployee);
                //create html & table
                strB.AppendLine("<html><body><center>");

                strB.AppendLine("<table width='800' border= '0' align= 'center' cellpadding= '5' cellspacing= '0' style= 'border-collapse:collapse;table-layout: fixed;background-color:#44557E;border:5px solid #5A698D;color:black;font-family:arial,helvetica,sans-serif;text-align:center;'>");
                strB.AppendLine("<tbody>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + string.Format("{0} {1}", FingerprintCapturer.CurrEmployee.First_Name, FingerprintCapturer.CurrEmployee.Last_Name) + " Report For " + string.Format("{0} {1}", DateTime.Now.ToString("MMMM"), DateTime.Now.Year) + "</td>");
                strB.AppendLine("</tr>");

                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "</td>");
                strB.AppendLine("</tr>");

                #region Month days
                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + "Month Days Details" + "</td>");
                strB.AppendLine("</tr>");
                //create table body
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Work Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + workDays + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Attended Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + attendedDays + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Weekend Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + weekendDays + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Holiday Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + holidayDays + "</td>");
                strB.AppendLine("</tr>");

                #endregion

                #region Month Hours
                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + "Month Hours Details" + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Mandatory Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + string.Format("{0} hours {1} minutes", (int)mondatoryHours.TotalHours, mondatoryHours.Minutes) + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Attended Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + string.Format("{0} hours {1} minutes", (int)attendedHours.TotalHours, attendedHours.Minutes) + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Delay Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + string.Format("{0} hours {1} minutes", (int)delayshours.TotalHours, delayshours.Minutes) + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Number of fixed actions" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + numberOfFiexedRows + "</td>");
                strB.AppendLine("</tr>");
                #endregion
                #region year
                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + "This Year" + "</td>");
                strB.AppendLine("</tr>");

                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Vacation Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + vacationDays + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Leave Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + (int)leavesNum.Value.TotalHours + "Hours" + "</td>");
                strB.AppendLine("</tr>");
                #endregion


                strB.AppendLine("</tbody>");
                ////table footer & end of html file
                strB.AppendLine("</table></center></body></html>");



                strB.AppendLine("<table border= '0' align= 'center' cellpadding= '5' cellspacing= '0' style= 'border-collapse:collapse;table-layout: fixed;background-color:#44557E;border:5px solid #5A698D;color:black;font-family:arial,helvetica,sans-serif;text-align:center;'>");
                strB.AppendLine("<tbody>");
                //strB.AppendLine("<tr>");
                //strB.AppendLine("<td colspan='13' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + string.Format("{0} {1}", ((IEmployee)emplist.SelectedItem).First_Name, ((IEmployee)emplist.SelectedItem).Last_Name) + " monthly report until " + DateTime.Now.ToLongDateString() + "</td>");
                //strB.AppendLine("</tr>");

                //cteate table header
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Day in month" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Type" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Sched Start" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Sched End" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Actual Attend" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Actual Leave" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Delay" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Breaks" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Final Attendance" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Mandatory Attendance" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Is Extended" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Partial leave" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "State" + "</td>");
                strB.AppendLine("</tr>");

                //create table body
                //strB.AppendLine("<tr>");
                //var rows = GetDataGridRows(dg);
                #region build table
                foreach (var item in report)
                {
                    strB.AppendLine("<tr>");
                    strB.AppendLine("<td style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + item.dayAsString + "</td>");
                    strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.type + "</td>");
                    if (item.start_time.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.start_time.Value.ToString("hh:mm tt") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.start_time + "</td>");
                    }
                    if (item.end_time.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.end_time.Value.ToString("hh:mm tt") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.end_time + "</td>");
                    }
                    if (item.actual_attend.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.actual_attend.Value.ToString("hh:mm tt") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.actual_attend + "</td>");
                    }
                    if (item.actual_leave.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.actual_leave.Value.ToString("hh:mm tt") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.actual_leave + "</td>");
                    }
                    if (item.Delay.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.Delay.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.Delay + "</td>");
                    }

                    if (item.break_hours.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.break_hours.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.break_hours + "</td>");
                    }

                    if (item.attendance_hours.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.attendance_hours.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.attendance_hours + "</td>");
                    }

                    if (item.mondatory_hours.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.mondatory_hours.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.mondatory_hours + "</td>");
                    }

                    strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.extended + "</td>");

                    if (item.leave_hours.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.leave_hours.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.leave_hours + "</td>");
                    }
                    strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.transResult + "</td>");
                    strB.AppendLine("</tr>");
                }
                #endregion
                strB.AppendLine("</tbody>");
                ////table footer & end of html file
                strB.AppendLine("</table></center></body></html>");
            }

            return strB;
        }

        private void getFinalReport(IEmployee selectedEmp)
        {
            mondatoryHours = new TimeSpan();
            attendedHours = new TimeSpan();
            delayshours = new TimeSpan();
            numberOfFiexedRows = 0;
            workDays = 0;
            attendedDays = 0;
            holidayDays = 0;
            vacationDays = 0;
            weekendDays = 0;
            leavesNum = new TimeSpan();
            #region Calculations
            try
            {
                Service1Client empService = new Service1Client();
                foreach (var item in report)
                {
                    if (item.attendance_hours != null)
                    {
                        attendedHours += item.attendance_hours.Value;
                        attendedDays += 1;
                    }
                    if (item.Delay != null)
                    {
                        delayshours += item.Delay.Value;
                    }
                    if (item.type == Schedule_Type.Attendance)
                    {
                        workDays += 1;
                        mondatoryHours += item.mondatory_hours.Value;
                    }
                    else if (item.type == Schedule_Type.holiday)
                    {
                        holidayDays += 1;
                    }
                    else if (item.type == Schedule_Type.Vacation)
                    {
                        vacationDays += 1;
                    }
                    else if (item.type == Schedule_Type.Weekend)
                    {
                        weekendDays += 1;
                    }
                    leavesNum = empService.getLeavesThisYear(selectedEmp.Id, DateTime.Now.Year);
                }
                numberOfFiexedRows = empService.getFixedRowsCount(selectedEmp.Id, DateTime.Now.Year, DateTime.Now.Month);
                empService.Close();
            }
            catch (Exception)
            {
            }
            #endregion
        }

        private async void MenuItem_Click_9(object sender, RoutedEventArgs e)
        {
            try
            {
                MessageBox.Show("check your email to view the monthly report");
                getSelectedEmployeeReport();
                StringBuilder message = buildhtmlMessageBody();
                System.Net.NetworkCredential SMTPUserInfo = new System.Net.NetworkCredential("REDACTED", GetPassword());
                MailMessage mail = new MailMessage("REDACTED", FingerprintCapturer.CurrEmployee.Email, "Monthly Report", "your monthly report is in Attachments");
                //NetworkCredential auth = new NetworkCredential("REDACTED",secur
                SmtpClient client = new SmtpClient("mail.messagingengine.com", 587);

                string fileName = string.Format("{0} {1}.html", FingerprintCapturer.CurrEmployee.First_Name, FingerprintCapturer.CurrEmployee.Last_Name);
                System.IO.File.WriteAllText(fileName, message.ToString());
                mail.Attachments.Add(new Attachment(fileName));

                client.EnableSsl = true;
                mail.IsBodyHtml = true;
                client.Credentials = SMTPUserInfo;
                await client.SendMailAsync(mail);
            }
            catch (Exception)
            {
            }
        }

        private void MenuItem_Click_10(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void MenuItem_Click_11(object sender, RoutedEventArgs e)
        {
            holidays holid = new holidays();
            holid.ShowDialog();
        }

        private void Window_MouseMove(object sender, MouseEventArgs e)
        {
            Point point = Mouse.GetPosition(Application.Current.MainWindow);
            if (point.Y == 0)
            {
                menuMain.Visibility = Visibility.Visible;
            }
            else if (point.Y > 200)
            {
                menuMain.Visibility = Visibility.Hidden;
            }
        }
    }

}
