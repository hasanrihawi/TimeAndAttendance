using Employees;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Employees.ServiceReference1;
using WpfAnimatedGif;

namespace TAA
{
    /// <summary>
    /// Interaction logic for MainScreen.xaml
    /// </summary>
    public partial class MainScreen : Window, DPFP.Capture.EventHandler
    {
        MainWindowViewModel mainVm;
        public DPFP.Capture.Capture capturer;
        private DPFP.Verification.Verification Verificator = new DPFP.Verification.Verification();
        //private DPFP.Processing.Enrollment Enroller;
        Service1Client empService = null;
        bool isFinishedSearching = false;


        public MainScreen()
        {
            mainVm = new MainWindowViewModel(this);
            InitializeComponent();
            capturer = new DPFP.Capture.Capture();
            capturer.EventHandler = this;
            capturer.StartCapture();
            StandByScreen stUC = new StandByScreen();
            this.Content = stUC;
        }

        public void RenewCapturer()
        {
            string pathofApp = System.Reflection.Assembly.GetEntryAssembly().Location;
            this.Close();
            Process.Start(pathofApp);
            //capturer = null;
            //capturer = new DPFP.Capture.Capture();
            //capturer.EventHandler = this;
        }

        public DPFP.FeatureSet ExtractFeatures(DPFP.Sample Sample, DPFP.Processing.DataPurpose Purpose)
        {
            try
            {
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

        public void OnComplete(object Capture, string ReaderSerialNumber, DPFP.Sample Sample)
        {
            isFinishedSearching = false;
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                if ((this.Content) is StandByScreen)
                {
                    ((this.Content) as StandByScreen).StopInitialAnimation();
                    ((this.Content) as StandByScreen).fingerPrint.Visibility = Visibility.Hidden;
                    Storyboard pressed = (Storyboard)((this.Content) as StandByScreen).TryFindResource("OnLoaded1");
                    pressed.Completed += pressed_Completed;
                    ((this.Content) as StandByScreen).StartPressedAnimation();
                    ((this.Content) as StandByScreen).fingerPressedAnimation.Visibility = Visibility.Visible;
                }
            }));
            ResetViewModel(Sample);
            LookUpEmployee();
            isFinishedSearching = true;
        }

        void pressed_Completed(object sender, EventArgs e)
        {
            while (!isFinishedSearching)
                Thread.Sleep(500);
            if (mainVm != null && mainVm.EmpFullName != null && mainVm.EmpFullName != string.Empty)
                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    LoggedScreen lUc = new LoggedScreen(this, mainVm);
                    this.Content = lUc;
                }));
            else
            {
                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    if ((this.Content) is StandByScreen)
                    {
                        ((this.Content) as StandByScreen).StopPressedAnimation();
                        ((this.Content) as StandByScreen).StartUnvertifedAnimation();
                        ((this.Content) as StandByScreen).fingerPressedAnimation.Visibility = Visibility.Hidden;
                        ((this.Content) as StandByScreen).fingerPrint.Visibility = Visibility.Visible;
                    }
                }));
            }
        }

        private void ResetViewModel(DPFP.Sample Sample)
        {
            mainVm = new MainWindowViewModel(this);
            empService = new Service1Client();
            mainVm.Employee = new IEmployee();
            mainVm.WorkedHours = new TimeSpan();
            mainVm.BreakHours = new TimeSpan();
            mainVm.sample = Sample;
            //if (mainVm.newEmpVM == null)
            //    mainVm.newEmpVM = new NewEmployeeViewModel();
            //mainVm.newEmpVM.sample = Sample;
        }

        private void LookUpEmployee()
        {
            try
            {
                Log.Instance.Info("Look Up Employee ...");
                DPFP.FeatureSet features = ExtractFeatures(mainVm.sample, DPFP.Processing.DataPurpose.Verification);
                DPFP.Verification.Verification.Result result = new DPFP.Verification.Verification.Result();
                Verificator = new DPFP.Verification.Verification();

                List<IEmployee> emps = empService.getEmployees().ToList();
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
                        mainVm.Employee = empService.getEmployee(emp.Id);
                        GetEmployeeInformation();
                        break;
                        //VerificationForm
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("tryVertify", ex);
                mainVm = null;
                //UnVertify("There is a problem with connection to the server please check it and try again.");
            }
        }

        private void GetEmployeeInformation()
        {
            if (mainVm.Employee != null && mainVm.Employee.First_Name != null && mainVm.Employee.First_Name != string.Empty)
            {
                Log.Instance.Info("Calculate Employee information ...");
                try
                {
                    ClaculateWorkHours();
                    #region get last action
                    IAttendance_Transaction lastAction = null;
                    //Service1Client empService = new Service1Client();
                    lastAction = empService.getLastAction(mainVm.Employee.Id);
                    //empService.Close();
                    #endregion
                    #region get Today transactions
                    //empService = new Service1Client();
                    List<IAttendance_Transaction> todayTrans = empService.getAttendance_TransactionByNameDate(mainVm.Employee.Id, DateTime.Now).ToList();
                    ObservableCollection<DailyAction> temp = new ObservableCollection<DailyAction>();
                    int counter = 0;
                    foreach (var item in todayTrans)
                    {
                        temp.Add(new DailyAction { ActionNum = counter, ActionType = item.Transaction_Type, ActionTime = item.Transaction_Date });
                        counter++;
                    }
                    mainVm.DailyActions = temp;
                    //empService.Close();
                    #endregion
                    Log.Instance.Info("get last action ...");
                    Log.Instance.Info("set interface logic ...");
                }
                catch (Exception ex)
                {
                    mainVm = null;
                    Log.Instance.ErrorException("Vertify", ex);
                    //UnVertify("Please ReScan your finger ...");
                }
            }
            else
            {
                //UnVertify("Please ReScan your finger ...");
            }
            empService.Close();
        }

        private void ClaculateWorkHours()
        {
            Log.Instance.Info("Claculate Work Hours ...");
            try
            {
                #region defintions
                mainVm.WorkedHours = new TimeSpan();
                mainVm.BreakHours = new TimeSpan();
                IAttendance_Transaction checkedIn;
                IAttendance_Transaction checkedOut;
                IAttendance_Transaction stepIn = new IAttendance_Transaction();
                IAttendance_Transaction stepOut = new IAttendance_Transaction();
                IAttendance_Transaction lastItem = new IAttendance_Transaction();
                TransactionsResult transResult = TransactionsResult.Ok;
                #endregion
                #region get the first checkIn today

                //Service1Client empService = new Service1Client();
                List<IAttendance_Transaction> trans = empService.getAttendance_TransactionByNameDate(mainVm.Employee.Id, DateTime.Now).ToList();
                //empService.Close();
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
                                mainVm.WorkedHours += stepOut.Transaction_Date - lastItem.Transaction_Date;
                                lastItem = item;
                            }
                            else if (item.Transaction_Type == Transaction_Type.Check_Out)
                            {
                                checkedOut = item;
                                mainVm.WorkedHours += checkedOut.Transaction_Date - lastItem.Transaction_Date;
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
                                mainVm.BreakHours += stepIn.Transaction_Date - lastItem.Transaction_Date;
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
                                mainVm.WorkedHours += stepOut.Transaction_Date - lastItem.Transaction_Date;
                                lastItem = item;
                            }
                            else if (item.Transaction_Type == Transaction_Type.Check_Out)
                            {
                                checkedOut = item;
                                mainVm.WorkedHours += checkedOut.Transaction_Date - lastItem.Transaction_Date;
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
                            mainVm.WorkedHours += DateTime.Now - lastItem.Transaction_Date;
                        }
                        else if (lastItem.Transaction_Type == Transaction_Type.Step_Out)
                        {
                            mainVm.BreakHours += DateTime.Now - lastItem.Transaction_Date;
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
                    mainVm.WorkedHours = new TimeSpan();
                    mainVm.BreakHours = new TimeSpan();
                    checkedIn = new IAttendance_Transaction();
                    checkedOut = new IAttendance_Transaction();
                    stepIn = new IAttendance_Transaction();
                    stepOut = new IAttendance_Transaction();
                    lastItem = new IAttendance_Transaction();


                    #endregion
                    #region get the first checkIn today

                    empService = new Service1Client();
                    trans = empService.getAttendTransByIDDate(mainVm.Employee.Id, date, date.AddHours(24)).ToList();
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
                            List<IAttendance_Transaction> nextDayTrans = empService.getAttendTransByIDDate(mainVm.Employee.Id, nextDate, nextDate.AddHours(24)).ToList();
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
                                    mainVm.WorkedHours += stepOut.Transaction_Date - lastItem.Transaction_Date;
                                    lastItem = item;
                                }
                                else if (item.Transaction_Type == Transaction_Type.Check_Out)
                                {
                                    checkedOut = item;
                                    mainVm.WorkedHours += checkedOut.Transaction_Date - lastItem.Transaction_Date;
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
                                    mainVm.BreakHours += stepIn.Transaction_Date - lastItem.Transaction_Date;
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
                                    mainVm.WorkedHours += stepOut.Transaction_Date - lastItem.Transaction_Date;
                                    lastItem = item;
                                }
                                else if (item.Transaction_Type == Transaction_Type.Check_Out)
                                {
                                    checkedOut = item;
                                    mainVm.WorkedHours += checkedOut.Transaction_Date - lastItem.Transaction_Date;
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
                                mainVm.WorkedHours += DateTime.Now - lastItem.Transaction_Date;
                            }
                            else if (lastItem.Transaction_Type == Transaction_Type.Step_Out)
                            {
                                mainVm.BreakHours += DateTime.Now - lastItem.Transaction_Date;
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
                    //empService.Close();
                    #endregion
                    #endregion
                }
                if (trans.Count() > 0)
                {
                    mainVm.IsUndoEnabled = true;
                }
                if (lastItem == null || lastItem.Transaction_Type == Transaction_Type.Check_Out)
                {
                    mainVm.IsCheckInEnabled = true;
                }
                else if (lastItem.Transaction_Type == Transaction_Type.Check_In)
                {
                    mainVm.IsCheckOutEnabled = true;
                    mainVm.IsStepOutEnabled = true;
                }
                else if (lastItem.Transaction_Type == Transaction_Type.Step_Out)
                {
                    mainVm.IsStepInEnabled = true;
                }
                else if (lastItem.Transaction_Type == Transaction_Type.Step_In)
                {
                    mainVm.IsCheckOutEnabled = true;
                    mainVm.IsStepOutEnabled = true;
                }
            }
            catch (Exception ex)
            {
                mainVm = null;
                Log.Instance.ErrorException("ClaculateWorkHours", ex);
                //UnVertify("Please ReScan your finger ...");
            }
        }

        public void OnFingerGone(object Capture, string ReaderSerialNumber)
        {
        }

        public void OnFingerTouch(object Capture, string ReaderSerialNumber)
        {
        }

        public void OnReaderConnect(object Capture, string ReaderSerialNumber)
        {
        }

        public void OnReaderDisconnect(object Capture, string ReaderSerialNumber)
        {
        }

        public void OnSampleQuality(object Capture, string ReaderSerialNumber, DPFP.Capture.CaptureFeedback CaptureFeedback)
        {
        }

        private void MagicLogin_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            MagicLogIn mlog = new MagicLogIn();
            Guid guid;
            string password;
            if (mlog.ShowDialog() == true)
            {
                guid = mlog.guid;
                password = mlog.Password;
                if (password == "REDACTED")
                {
                    ResetViewModel(new DPFP.Sample());
                    mainVm.Employee = empService.getEmployee(guid);
                    GetEmployeeInformation();
                    Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        LoggedScreen lUc = new LoggedScreen(this, mainVm);
                        this.Content = lUc;
                    }));
                }
            }
        }

    }
    public class FingerSannedEventArgs : EventArgs
    {
        public DPFP.Sample Sample { get; set; }
    }

    public enum TransactionsResult : int
    {
        Ok = 1,
        Incomplete = 2,
        ActionsError = 3,
        TimeError = 4
    }
}
