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

        private void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            btnClose.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            dispatcherTimer.Stop();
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
                    startTimer(3 * 60);
                    if (FingerprintCapturer.Vertified)
                    {
                        Vertify();
                    }
                    else if (FingerprintCapturer.ConnectionError == true)
                    {
                        //MessageBox.Show("There is a problem with connection to the server please check it and try again.");
                        mainLabel.Text = string.Format("There is a problem with connection to the server please check it and try again.");
                        var uri = new Uri("pack://application:,,,/images/finger_reader.gif");
                        var bitmap = new BitmapImage(uri);
                        ImageBehavior.SetAnimatedSource(fingurePrint, bitmap);
                        UnVertify();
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
                }));
            }
            catch (Exception)
            {
                UnVertify();
            }
        }

        private void AnimationCompleted(object sender, RoutedEventArgs e)
        {
            tryVertify();
        }

        private void Vertify()
        {
            if (FingerprintCapturer.CurrEmployee != null)
            {
                try
                {
                    ClaculateWorkHours();
                    #region get last action
                    IAttendance_Transaction lastAction = null;
                    Service1Client empService = new Service1Client();
                    lastAction = empService.getLastAction(FingerprintCapturer.CurrEmployee.Id);
                    empService.Close();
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
                        #region get Today transactions
                        empService = new Service1Client();
                        List<IAttendance_Transaction> todayTrans = empService.getAttendance_TransactionByNameDate(FingerprintCapturer.CurrEmployee.Id, DateTime.Now).ToList();
                        ststusDG.ItemsSource = todayTrans;
                        empService.Close();
                        #endregion
                        #region undo button enabled?
                        if (todayTrans.Count() > 0)
                        {
                            undoBtn.IsEnabled = true;
                        }
                        else
                        {
                            undoBtn.IsEnabled = false;
                        }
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
                        bool[] extend = empService.getExtendOrNot(FingerprintCapturer.CurrEmployee.Id, DateTime.Now, DateTime.Now.AddHours(24));
                        if (extend.Count() > 0)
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
                    }));
                }
                catch (Exception)
                {
                    UnVertify();
                }
            }
            else
            {
                UnVertify();
            }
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
                TransactionsResult transResult = TransactionsResult.Ok;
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


                    #endregion
                    #region get the first checkIn today

                    empService = new Service1Client();
                    trans = empService.getAttendTransByIDDate(FingerprintCapturer.CurrEmployee.Id, date, date.AddHours(24)).ToList();
                    trans.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                    temp = trans.Where(s => s.Transaction_Type == Transaction_Type.Check_In).ToList();
                    temp.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                    checkedIn = temp.FirstOrDefault();
                    lastItem = checkedIn;

                    #endregion
                    if (checkedIn != null)
                    {
                        #region if today transactions not completed, trying to complete it from next days actions
                        if (trans.LastOrDefault().Transaction_Type != Transaction_Type.Check_Out)
                        {
                            DateTime nextDate = new DateTime(currYear, currMonth, day);
                            nextDate = nextDate.AddDays(1);
                            List<IAttendance_Transaction> nextDayTrans = empService.getAttendTransByIDDate(FingerprintCapturer.CurrEmployee.Id, nextDate, nextDate.AddHours(24)).ToList();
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
                        #region get all trans after first check in and sort them and handle all today actions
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
                //MessageBox.Show("There is a problem with connection to the server please check it and try again.");
                mainLabel.Text = string.Format("There is a problem with connection to the server please check it and try again.");
            }
        }

        private void UnVertify()
        {
            workedHours = new TimeSpan();
            breakHours = new TimeSpan();
            report = new List<ReportItem>();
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
                startTimer(3 * 60);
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



        private void btnCheckOut_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Service1Client empService = new Service1Client();
                empService.checkOut(FingerprintCapturer.CurrEmployee.Id);
                Vertify();
                empService.Close();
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
                    mainLabel.Text = string.Format("Please Scan your finger ...");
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
                startTimer(3 * 60);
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
                startTimer(3 * 60);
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
                startTimer(3 * 60);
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

        private StringBuilder DailyActionsMessageBody()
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
                StringBuilder message = DailyActionsMessageBody();
                System.Net.NetworkCredential SMTPUserInfo = new System.Net.NetworkCredential("REDACTED", GetPassword());
                MailMessage Empmail = new MailMessage("REDACTED", FingerprintCapturer.CurrEmployee.Email, type.ToString(), message.ToString());
                MailMessage Adminmail = new MailMessage("REDACTED", "REDACTED@example.com", string.Format("{0} {1} {2} at {3}", FingerprintCapturer.CurrEmployee.First_Name, FingerprintCapturer.CurrEmployee.Last_Name, type.ToString(), DateTime.Now.ToString("f")), message.ToString());
                SmtpClient client = new SmtpClient("mail.messagingengine.com", 587);
                client.EnableSsl = true;
                Empmail.IsBodyHtml = true;
                Adminmail.IsBodyHtml = true;
                client.Credentials = SMTPUserInfo;
                await client.SendMailAsync(Empmail);
                await client.SendMailAsync(Adminmail);
            }
            catch (Exception)
            {
                //mainLabel.Text = string.Format("Failed to send email, internet connection problem.");
            }
        }

        private void MenuItem_Click_5(object sender, RoutedEventArgs e)
        {
            employeeDetails emd = new employeeDetails(FingerprintCapturer.CurrEmployee.Id);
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

        private async void MenuItem_Click_9(object sender, RoutedEventArgs e)
        {
            try
            {
                MessageBox.Show("check your email to view the monthly report");
                Mouse.OverrideCursor = Cursors.Wait;
                DateTime startD = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                DateTime endD = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
                ReportManager.getSelectedEmployeeReport(FingerprintCapturer.CurrEmployee, startD, endD);
                StringBuilder message = ReportManager.htmlMessageBody(FingerprintCapturer.CurrEmployee, startD, endD);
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
                Mouse.OverrideCursor = null;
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

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if ((Keyboard.Modifiers == (ModifierKeys.Shift | ModifierKeys.Control)) && (e.Key == Key.Insert))
            {
                try
                {
                    dispatcherTimer.Stop();
                    NewEmployee ne = new NewEmployee();
                    ne.ShowDialog();
                    startTimer(3 * 60);
                }
                catch (Exception)
                {
                }
            }
        }
    }
}
