using Employees.ServiceReference1;
using NLog;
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
    public partial class MainWindow : Window, DPFP.Capture.EventHandler
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        static TimeSpan workedHours = new TimeSpan();
        static TimeSpan breakHours = new TimeSpan();
        List<ReportItem> report = new List<ReportItem>();
        System.Windows.Threading.DispatcherTimer dispatcherTimer = new System.Windows.Threading.DispatcherTimer();
        IEmployee employee = new IEmployee();
        DPFP.Sample sample;
        public DPFP.Processing.Enrollment enroller = new DPFP.Processing.Enrollment();
        public DPFP.Capture.Capture capturer = new DPFP.Capture.Capture();
        private DPFP.Verification.Verification Verificator;
        public static event EventHandler<FingerSannedEventArgs> FingerprintScanned = new EventHandler<FingerSannedEventArgs>(Instance_FingerprintScanned);


        private static void Instance_FingerprintScanned(object sender, FingerSannedEventArgs e)
        {
        }

        private void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                btnClose.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                dispatcherTimer.Stop();
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("dispatcherTimer_Tick", ex);
            }
        }

        private void startTimer(int sec)
        {
            try
            {
                dispatcherTimer.Tick += new EventHandler(dispatcherTimer_Tick);
                dispatcherTimer.Interval = new TimeSpan(0, 0, sec);
                dispatcherTimer.Start();
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("startTimer", ex);
            }
        }

        private DPFP.Capture.Capture Capturer;

        public DPFP.FeatureSet ExtractFeatures(DPFP.Sample Sample, DPFP.Processing.DataPurpose Purpose)
        {
            try
            {
                Log.Instance.Info("Extracting Features ...");
                DPFP.Processing.FeatureExtraction Extractor = new DPFP.Processing.FeatureExtraction();	// Create a feature extractor
                DPFP.Capture.CaptureFeedback feedback = DPFP.Capture.CaptureFeedback.None;
                DPFP.FeatureSet features = new DPFP.FeatureSet();
                Extractor.CreateFeatureSet(Sample, Purpose, ref feedback, ref features);			// TODO: return features as a result?
                if (feedback == DPFP.Capture.CaptureFeedback.Good)
                    return features;
                else
                    return null;
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("ExtractFeatures", ex);
                return null;
            }
        }

        private void tryVertify()
        {
            Log.Instance.Info("try Vertifying ...");
            DPFP.FeatureSet features = ExtractFeatures(sample, DPFP.Processing.DataPurpose.Verification);
            DPFP.Verification.Verification.Result result = new DPFP.Verification.Verification.Result();
            Verificator = new DPFP.Verification.Verification();
            try
            {
                Service1Client empService = new Service1Client();
                List<IEmployee> emps = empService.getEmployees().ToList();
                empService.Close();
                Log.Instance.Info("retrieving employees ...");
                foreach (var emp in emps)
                {
                    using (MemoryStream fs = new MemoryStream(emp.FingurePrint))
                    {
                        DPFP.Template template = new DPFP.Template(fs);
                        Verificator.Verify(features, template, ref result);
                    }

                    if (result.Verified)
                    {
                        Log.Instance.Info("Vertified ...");
                        employee = emp;
                        Vertify();
                        break;
                        //VerificationForm
                    }
                }
                if (result.Verified == false)
                {
                    Log.Instance.Info("UnVertified ...");
                    employee = null;
                    UnVertify("Please Try Again ...");
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("tryVertify", ex);
                employee = null;
                UnVertify("There is a problem with connection to the server please check it and try again.");
            }
        }

        private void AnimationCompleted(object sender, RoutedEventArgs e)
        {
            Log.Instance.Info("Animation Completed ...");
            Log.Instance.Info("<<-<<-<<-<<-<<-<<-<<-<<-<<-<<-<<-<<-<<-<<-");
            tryVertify();
        }

        private void Vertify()
        {
            if (employee != null && employee.First_Name != string.Empty)
            {
                Log.Instance.Info("Calculate Employee information ...");
                try
                {
                    ClaculateWorkHours();
                    #region get last action
                    IAttendance_Transaction lastAction = null;
                    Service1Client empService = new Service1Client();
                    lastAction = empService.getLastAction(employee.Id);
                    empService.Close();
                    #endregion
                    Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        try
                        {
                            #region UI actions and setting work and break hours
                            DockPanel.SetDock(spScanFingre, Dock.Left);
                            spActions.Visibility = Visibility.Visible;
                            infoSP.Visibility = Visibility.Visible;
                            mainLabel.Text = string.Format("{0} {1}", employee.First_Name, employee.Last_Name);
                            txtWorkH.Text = string.Format("{0} Hours {1} Minutes {2} Seconds", workedHours.Hours, workedHours.Minutes, workedHours.Seconds);
                            txtBreakH.Text = string.Format("{0} Hours {1} Minutes {2} Seconds", breakHours.Hours, breakHours.Minutes, breakHours.Seconds);
                            #endregion
                            #region get Today transactions
                            empService = new Service1Client();
                            List<IAttendance_Transaction> todayTrans = empService.getAttendance_TransactionByNameDate(employee.Id, DateTime.Now).ToList();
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
                            if (employee.Image != null)
                            {
                                ImageBehavior.SetAnimatedSource(fingurePrint, getImageFromBytearray(employee.Image));
                            }
                            else
                            {
                                var uri = new Uri("pack://application:,,,/images/unknown-person.jpg");
                                var bitmap = new BitmapImage(uri);
                                ImageBehavior.SetAnimatedSource(fingurePrint, bitmap);
                            }
                            #endregion
                            #region set the admin button visibility
                            if (employee.Is_Admin == true)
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
                            bool[] extend = empService.getExtendOrNot(employee.Id, DateTime.Now.AddHours(-12), DateTime.Now);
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
                        }
                        catch (Exception ex)
                        {
                            Log.Instance.ErrorException("Vertify", ex);
                        }
                    }));
                    Log.Instance.Info("get last action ...");
                    Log.Instance.Info("set interface logic ...");
                }
                catch (Exception ex)
                {
                    Log.Instance.ErrorException("Vertify", ex);
                    UnVertify("Please ReScan your finger ...");
                }
            }
            else
            {
                UnVertify("Please Scan your finger ...");
            }
        }

        private void ClaculateWorkHours()
        {
            Log.Instance.Info("Claculate Work Hours ...");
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
                List<IAttendance_Transaction> trans = empService.getAttendance_TransactionByNameDate(employee.Id, DateTime.Now).ToList();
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
                    DateTime date = DateTime.Now.Date.AddDays(-1);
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
                    trans = empService.getAttendTransByIDDate(employee.Id, date, date.AddHours(24)).ToList();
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
                            List<IAttendance_Transaction> nextDayTrans = empService.getAttendTransByIDDate(employee.Id, nextDate, nextDate.AddHours(24)).ToList();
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
            catch (Exception ex)
            {
                Log.Instance.ErrorException("ClaculateWorkHours", ex);
                UnVertify("Please ReScan your finger ...");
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

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                capturer = new DPFP.Capture.Capture();
                enroller = new DPFP.Processing.Enrollment();
                // Create an enrollment.
                capturer.EventHandler = this;
                capturer.StartCapture();
                Log.Instance.Info("...........................................................................................");
                Log.Instance.Info("*******************************************************************************************");
                Log.Instance.Info("...........................................................................................");
                Log.Instance.Info("Start Capturing ...");
                menuMain.Visibility = Visibility.Hidden;
                Capturer = new DPFP.Capture.Capture();				// Create a capture operation.
                UnVertify("Please Scan your finger ...");
                Service1Client empService = new Service1Client();
                await empService.getEmployeesAsync();
                empService.Close();
                Log.Instance.Info("Connected to the DB and Service ...");
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("Window_Loaded", ex);
                UnVertify("There is a problem with connection to the server please check it and try again.");
            }
        }

        private void UnVertify(string message)
        {
            Log.Instance.Info("Reset employee interface ...");
            Log.Instance.Info("->>->>->>->>->>->>->>->>->>->>->>->>->>->>");
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                   {
                       try
                       {

                           mainLabel.Text = string.Format(message);
                           var uri = new Uri("pack://application:,,,/images/finger_reader.gif");
                           var bitmap = new BitmapImage(uri);
                           ImageBehavior.SetAnimatedSource(fingurePrint, bitmap);
                       }
                       catch (Exception ex)
                       {
                           Log.Instance.ErrorException("UnVertify", ex);
                       }
                       report = new List<ReportItem>();
                       infoSP.Visibility = Visibility.Hidden;
                       spActions.Visibility = Visibility.Hidden;
                       //spProfile.Visibility = Visibility.Hidden;
                       DockPanel.SetDock(spScanFingre, Dock.Top);
                       adminMI.IsEnabled = false;
                       btnEmps.IsEnabled = false;
                   }));
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Log.Instance.Info("open New Employee window ...");
                dispatcherTimer.Stop();
                NewEmployee ne = new NewEmployee();
                ne.ShowDialog();
                startTimer(3 * 60);
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("MenuItem_Click", ex);
            }
        }

        private void btnCheckIn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Log.Instance.Info("Check In ...");
                Service1Client empService = new Service1Client();
                empService.checkIn(employee.Id);
                Vertify();
                empService.Close();
                btnClose.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                sendEmail(Transaction_Type.Check_In, employee);
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("btnCheckIn_Click", ex);
            }
        }

        public static SecureString GetPassword(string clearPass = "REDACTED")
        {
            SecureString pass = new SecureString();
            try
            {
                for (int i = 0; i < clearPass.Length; i += 2)
                {
                    pass.AppendChar(clearPass[i]);
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("GetPassword", ex);
            }
            return pass;
        }

        private void btnCheckOut_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Log.Instance.Info("Check Out ...");
                Service1Client empService = new Service1Client();
                empService.checkOut(employee.Id);
                Vertify();
                empService.Close();
                btnClose.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                sendEmail(Transaction_Type.Check_Out, employee);
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("btnCheckOut_Click", ex);
            }
        }

        private void btnStepOut_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Log.Instance.Info("Step Out ...");
                Service1Client empService = new Service1Client();
                empService.stepOut(employee.Id);
                Vertify();
                empService.Close();
                btnClose.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                sendEmail(Transaction_Type.Step_Out, employee);
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("btnStepOut_Click", ex);
            }
        }

        private void btnStepIn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Log.Instance.Info("Step In ...");
                Service1Client empService = new Service1Client();
                empService.stepIn(employee.Id);
                Vertify();
                empService.Close();
                btnClose.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                sendEmail(Transaction_Type.Step_In, employee);
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("btnStepIn_Click", ex);
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    UnVertify("Please Scan your finger ...");
                }));
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("btnClose_Click", ex);
            }
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                Log.Instance.Info("open attendance window ...");
                dispatcherTimer.Stop();
                attendance at = new attendance();
                at.ShowDialog();
                startTimer(3 * 60);
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("MenuItem_Click_1", ex);
            }
        }

        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            try
            {
                Log.Instance.Info("open Employees Actions window ...");
                dispatcherTimer.Stop();
                EmployeesActions emps = new EmployeesActions(employee);
                emps.ShowDialog();
                startTimer(3 * 60);
                Vertify();
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("MenuItem_Click_2", ex);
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
                Log.Instance.Info("open fix An Action window ...");
                dispatcherTimer.Stop();
                fixAnAction fa = new fixAnAction(employee);
                fa.ShowDialog();
                Vertify();
                startTimer(3 * 60);
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("MenuItem_Click_4", ex);
            }
        }

        private void btnExtend_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Log.Instance.Info("Extend ...");
                Service1Client empService = new Service1Client();
                empService.doSpecifiedAction(employee.Id, DateTime.Now, Transaction_Type.Extend);
                Vertify();
                empService.Close();
                btnClose.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                sendEmail(Transaction_Type.Extend, employee);
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("btnExtend_Click", ex);
            }
        }

        private static StringBuilder DailyActionsMessageBody(IEmployee employee)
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
                List<IAttendance_Transaction> actions = empService.getAttendance_TransactionByNameDate(employee.Id, DateTime.Now).ToList();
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
            catch (Exception ex)
            {
                Log.Instance.ErrorException("DailyActionsMessageBody", ex);
            }
            strB.AppendLine("</tbody>");
            ////table footer & end of html file
            strB.AppendLine("</table></center></body></html>");
            return strB;
        }

        public static bool CheckForInternetConnection()
        {
            try
            {
                using (var client = new WebClient())
                using (var stream = client.OpenRead("http://www.google.com"))
                {
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public static async void sendEmail(Transaction_Type type, IEmployee employee)
        {
            try
            {
                if (CheckForInternetConnection())
                {
                    Log.Instance.Info("Sending Email ...");
                    StringBuilder message = DailyActionsMessageBody(employee);
                    System.Net.NetworkCredential SMTPUserInfo = new System.Net.NetworkCredential("REDACTED", GetPassword());
                    MailMessage Empmail = new MailMessage("REDACTED", employee.Email, type.ToString(), message.ToString());
                    MailMessage Adminmail = new MailMessage("REDACTED", "REDACTED@example.com", string.Format("{0} {1} {2} at {3}", employee.First_Name, employee.Last_Name, type.ToString(), DateTime.Now.ToString("f")), message.ToString());
                    SmtpClient client = new SmtpClient("mail.messagingengine.com", 587);
                    client.EnableSsl = true;
                    Empmail.IsBodyHtml = true;
                    Adminmail.IsBodyHtml = true;
                    client.Credentials = SMTPUserInfo;
                    await client.SendMailAsync(Empmail);
                    await client.SendMailAsync(Adminmail);
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("sendEmail", ex);
            }
        }

        private void MenuItem_Click_5(object sender, RoutedEventArgs e)
        {
            Log.Instance.Info("open employee Details window ...");
            employeeDetails emd = new employeeDetails(employee,employee);
            emd.ShowDialog();
            Vertify();
        }

        private void MenuItem_Click_6(object sender, RoutedEventArgs e)
        {
            Log.Instance.Info("open employee Schedule window ...");
            employeeSchedule empsschedule = new employeeSchedule();
            empsschedule.ShowDialog();
        }

        private void MenuItem_Click_7(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MessageBox.Show("The Last action that you did will be deleted, Are you sure ?", "Undo Last Action", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    Log.Instance.Info("Undo Some Action ...");
                    Service1Client empservice = new Service1Client();
                    empservice.deleteLastAction(employee.Id);
                    empservice.Close();
                    Vertify();
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("MenuItem_Click_7", ex);
            }
        }

        private void MenuItem_Click_8(object sender, RoutedEventArgs e)
        {
            Log.Instance.Info("open Monthly Report window ...");
            empMonthlyReport empReport = new empMonthlyReport();
            empReport.ShowDialog();
        }

        private async void MenuItem_Click_9(object sender, RoutedEventArgs e)
        {
            try
            {
                Log.Instance.Info("sending monthly report by email ...");
                MessageBox.Show("check your email to view the monthly report");
                Mouse.OverrideCursor = Cursors.Wait;
                DateTime startD = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                DateTime endD = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
                ReportManager.getSelectedEmployeeReport(employee, startD, endD);
                StringBuilder message = ReportManager.htmlMessageBody(employee, startD, endD);
                System.Net.NetworkCredential SMTPUserInfo = new System.Net.NetworkCredential("REDACTED", GetPassword());
                MailMessage mail = new MailMessage("REDACTED", employee.Email, "Monthly Report", "your monthly report is in Attachments");
                //NetworkCredential auth = new NetworkCredential("REDACTED",secur
                SmtpClient client = new SmtpClient("mail.messagingengine.com", 587);

                string fileName = string.Format("{0} {1}.html", employee.First_Name, employee.Last_Name);
                System.IO.File.WriteAllText(fileName, message.ToString());
                mail.Attachments.Add(new Attachment(fileName));

                client.EnableSsl = true;
                mail.IsBodyHtml = true;
                client.Credentials = SMTPUserInfo;
                await client.SendMailAsync(mail);
                Mouse.OverrideCursor = null;
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("MenuItem_Click_9", ex);
            }
        }

        private void MenuItem_Click_10(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void MenuItem_Click_11(object sender, RoutedEventArgs e)
        {
            Log.Instance.Info("open holidays window ...");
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
                catch (Exception ex)
                {
                    Log.Instance.ErrorException("Window_KeyDown", ex);
                }
            }
            if ((Keyboard.Modifiers == (ModifierKeys.Shift | ModifierKeys.Control)) && (e.Key == Key.Home))
            {
                try
                {
                    dispatcherTimer.Stop();
                    attendance ne = new attendance();
                    ne.ShowDialog();
                    startTimer(3 * 60);
                }
                catch (Exception ex)
                {
                    Log.Instance.ErrorException("Window_KeyDown", ex);
                }
            }
        }

        public void OnComplete(object Capture, string ReaderSerialNumber, DPFP.Sample Sample)
        {
            employee = new IEmployee();
            workedHours = new TimeSpan();
            breakHours = new TimeSpan();
            sample = Sample;
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    var controller = ImageBehavior.GetAnimationController(fingurePrint);
                    if (controller != null)
                    {
                        controller.Play();
                    }
                    else
                    {
                        tryVertify();
                    }
                }
                catch (Exception ex)
                {
                    Log.Instance.ErrorException("Main_Windows_OnComplete", ex);
                    tryVertify();
                }
            }));
            FingerprintScanned(this, new FingerSannedEventArgs() { Sample = Sample });
        }

        public void OnFingerGone(object Capture, string ReaderSerialNumber)
        {
        }

        public void OnFingerTouch(object Capture, string ReaderSerialNumber)
        {
        }

        public void OnReaderConnect(object Capture, string ReaderSerialNumber)
        {
            Log.Instance.Info("The Scanner is connected.");
            UnVertify("The Scanner is connected.");
        }

        public void OnReaderDisconnect(object Capture, string ReaderSerialNumber)
        {
            Log.Instance.Info("The Scanner is diconnected.");
            UnVertify("The Scanner is diconnected.");
        }

        public void OnSampleQuality(object Capture, string ReaderSerialNumber, DPFP.Capture.CaptureFeedback CaptureFeedback)
        {
        }


    }
    public class FingerSannedEventArgs : EventArgs
    {
        public DPFP.Sample Sample { get; set; }
    }
}
