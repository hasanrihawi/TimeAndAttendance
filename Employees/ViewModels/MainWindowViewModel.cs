using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Employees.ServiceReference1;
using Employees.ViewModels;
using TAA;
using TAA.Reporting;

namespace Employees
{
    public class MainWindowViewModel : ViewModelBase
    {
        MainScreen mainWindow;
        public NewEmployeeViewModel newEmpVM;
        //ReportManager reportManager = new ReportManager();
        public MainWindowViewModel(MainScreen _mainWindow)
        {
            mainWindow = _mainWindow;
            DailyActions = new ObservableCollection<DailyAction>();
            Employee = null;
            workedHours = new TimeSpan();
            breakHours = new TimeSpan();
            checkInCommand = new RelayCommand(new Action<object>(checkInCommandCommand_Execute));
            checkOutCommand = new RelayCommand(new Action<object>(checkOutCommandCommand_Execute));
            stepInCommand = new RelayCommand(new Action<object>(stepInCommandCommand_Execute));
            stepOutCommand = new RelayCommand(new Action<object>(stepOutCommandCommand_Execute));
            specificTimeCommand = new RelayCommand(new Action<object>(specificTimeCommand_Execute));
            adjustTimeCommand = new RelayCommand(new Action<object>(adjustTimeCommand_Execute));
            adjustAmPmCommand = new RelayCommand(new Action<object>(adjustAmPmCommand_Execute));
            adjustDayCommand = new RelayCommand(new Action<object>(adjustDayCommand_Execute));
            editPictureCommand = new RelayCommand(new Action<object>(editPictureCommand_Execute));
            undoLastActionCommand = new RelayCommand(new Action<object>(undoLastActionCommand_Execute));
            sendReportByEmailCommand = new RelayCommand(new Action<object>(sendReportByEmailCommand_Execute));
            SendLateListByEmailCommand = new RelayCommand(SendLateListByEmailCommand_Executed);

            newEmployeeCommand = new RelayCommand(new Action<object>(newEmployeeCommand_Execute));
            addScheduleCommand = new RelayCommand(new Action<object>(addScheduleCommand_Execute));
            viewScheduleCommand = new RelayCommand(new Action<object>(viewScheduleCommand_Execute));
            monthlyReportCommand = new RelayCommand(new Action<object>(monthlyReportCommand_Execute));
            holidaysCommand = new RelayCommand(new Action<object>(holidaysCommand_Execute));
            employeesCommand = new RelayCommand(new Action<object>(employeesCommand_Execute));
        }



        private IEmployee employee;
        public IEmployee Employee
        {
            get
            {
                return employee;
            }
            set
            {
                employee = value;
                raisePropertyChanged("Employee");
                raisePropertyChanged("EmpFullName");
                raisePropertyChanged("EmpType");
                raisePropertyChanged("IsUndoEnabled");
                raisePropertyChanged("IsCheckInEnabled");
                raisePropertyChanged("IsCheckOutEnabled");
                raisePropertyChanged("IsStepInEnabled");
                raisePropertyChanged("IsStepOutEnabled");

                raisePropertyChanged("DayName");
                raisePropertyChanged("ShortDate");
                raisePropertyChanged("TimeString");
                raisePropertyChanged("TimeAmPm");
                raisePropertyChanged("IsEmpAdmin");
            }
        }

        public String EmpFullName
        {
            get
            {
                if (Employee != null && Employee.First_Name != null)
                    return String.Format("{0} {1}", Employee.First_Name.ToUpper()[0] + Employee.First_Name.ToLower().Substring(1, Employee.First_Name.Length - 1)
                                                  , Employee.Last_Name.ToUpper()[0] + Employee.Last_Name.ToLower().Substring(1, Employee.Last_Name.Length - 1));
                else
                    return string.Empty;
            }
        }

        public String EmpType
        {
            get
            {
                if (Employee != null && Employee.First_Name != null)
                    if (employee.Employee_Type == Employee_Type.Developer)
                        return "Software Developer";
                    else
                        return "System Engineering Team";
                else
                    return string.Empty;
            }
        }

        public bool IsEmpAdmin
        {
            get
            {
                if (Employee != null)
                    return Employee.Is_Admin;
                else
                    return false;
            }
        }


        private TimeSpan workedHours;
        public TimeSpan WorkedHours
        {
            get
            {
                return workedHours;
            }
            set
            {
                workedHours = value;
                raisePropertyChanged("WorkedHours");
                raisePropertyChanged("WorkedHoursString");

            }
        }
        public String WorkedHoursString
        {
            get
            {
                return string.Format("{0:hh\\:mm\\:ss}", WorkedHours);
            }
        }


        private TimeSpan breakHours;
        public TimeSpan BreakHours
        {
            get
            {
                return breakHours;
            }
            set
            {
                breakHours = value;
                raisePropertyChanged("BreakHours");
                raisePropertyChanged("BreakHoursString");

            }
        }
        public String BreakHoursString
        {
            get
            {
                return string.Format("{0:hh\\:mm\\:ss}", BreakHours);
            }
        }

        private bool isUndoEnabled = false;
        public bool IsUndoEnabled
        {
            set
            {
                isUndoEnabled = value;
                raisePropertyChanged("IsUndoEnabled");
            }
            get
            {
                return isUndoEnabled;
            }
        }

        private bool isCheckInEnabled = false;
        public bool IsCheckInEnabled
        {
            set
            {
                isCheckInEnabled = value;
                raisePropertyChanged("IsCheckInEnabled");
            }
            get
            {
                return isCheckInEnabled;
            }
        }

        private bool isCheckOutEnabled = false;
        public bool IsCheckOutEnabled
        {
            set
            {
                isCheckOutEnabled = value;
                raisePropertyChanged("IsCheckOutEnabled");
            }
            get
            {
                return isCheckOutEnabled;
            }
        }

        private bool isStepInEnabled = false;
        public bool IsStepInEnabled
        {
            set
            {
                isStepInEnabled = value;
                raisePropertyChanged("IsStepInEnabled");
            }
            get
            {
                return isStepInEnabled;
            }
        }

        private bool isStepOutEnabled = false;
        public bool IsStepOutEnabled
        {
            set
            {
                isStepOutEnabled = value;
                raisePropertyChanged("IsStepOutEnabled");
            }
            get
            {
                return isStepOutEnabled;
            }
        }

        /// <summary>
        /// Specific time Variables
        /// </summary>
        #region Specific time Variables

        private bool isSpecificTimeEnabled = false;
        public bool IsSpecificTimeEnabled
        {
            set
            {
                isSpecificTimeEnabled = value;
                raisePropertyChanged("IsSpecificTimeEnabled");
            }
            get
            {
                return isSpecificTimeEnabled;
            }
        }

        private int specificHour = 12;
        public int SpecificHour
        {
            set
            {
                specificHour = value;
                raisePropertyChanged("SpecificHour");
            }
            get
            {
                return specificHour;
            }
        }

        private int specificMin = 00;
        public int SpecificMin
        {
            set
            {
                specificMin = value;
                raisePropertyChanged("SpecificMin");
            }
            get
            {
                return specificMin;
            }
        }

        private string specificAmPm = "PM";
        public String SpecificAmPm
        {
            set
            {
                specificAmPm = value;
                raisePropertyChanged("SpecificAmPm");
            }
            get
            {
                return specificAmPm;
            }
        }
        private string specificDay = "Today";
        public String SpecificDay
        {
            set
            {
                specificDay = value;
                raisePropertyChanged("SpecificDay");
            }
            get
            {
                return specificDay;
            }
        }

        public DateTime SpecificDate
        {
            get
            {
                int tempHour = specificHour;
                if (SpecificAmPm == "PM" && SpecificHour < 12)
                    tempHour += 12;
                if (SpecificAmPm == "AM" && SpecificHour == 12)
                    tempHour = 0;
                DateTime datetimeOfAction = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, tempHour, SpecificMin, 0);
                if (specificDay == "Yesterday")
                    datetimeOfAction = datetimeOfAction.AddDays(-1);
                return datetimeOfAction;
            }
        }

        private RelayCommand adjustTimeCommand;
        public ICommand AdjustTimeCommand { get { return adjustTimeCommand; } }
        private void adjustTimeCommand_Execute(object parameter)
        {
            switch (parameter.ToString())
            {
                case "UpHour":
                    if (SpecificHour < 12)
                        SpecificHour++;
                    else
                        SpecificHour = 1;
                    break;
                case "DownHour":
                    if (SpecificHour > 1)
                        SpecificHour--;
                    else
                        SpecificHour = 12;
                    break;
                case "UpMin":
                    if (SpecificMin < 59)
                        SpecificMin++;
                    else
                        SpecificMin = 0;
                    break;
                case "DownMin":
                    if (SpecificMin > 0)
                        SpecificMin--;
                    else
                        SpecificMin = 59;
                    break;
                default:
                    break;
            }
        }

        private RelayCommand adjustAmPmCommand;
        public ICommand AdjustAmPmCommand { get { return adjustAmPmCommand; } }
        private void adjustAmPmCommand_Execute(object parameter)
        {
            if (SpecificAmPm == "PM")
                SpecificAmPm = "AM";
            else
                SpecificAmPm = "PM";
        }

        private RelayCommand adjustDayCommand;
        public ICommand AdjustDayCommand { get { return adjustDayCommand; } }
        private void adjustDayCommand_Execute(object parameter)
        {
            if (SpecificDay == "Today")
                SpecificDay = "Yesterday";
            else
                SpecificDay = "Today";
        }

        #endregion

        /// <summary>
        /// Watch and date
        /// </summary>
        #region Watch and Date

        public String DayName
        {
            get
            {
                return DateTime.Now.DayOfWeek.ToString();
            }
        }

        public string ShortDate
        {
            get
            {
                return string.Format("{0},{1}", DateTime.Now.Day, CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(DateTime.Now.Month));
            }
        }

        public string TimeString
        {
            get
            {
                return string.Format("{0:hh:mm tt}", DateTime.Now).Split(' ')[0].Trim();
            }
        }

        public string TimeAmPm
        {
            get
            {
                return string.Format("{0:hh:mm:ss tt}", DateTime.Now).Split(' ')[1].Trim();
            }
        }

        #endregion

        public DPFP.Sample sample;

        private ObservableCollection<DailyAction> dailyActions;
        public ObservableCollection<DailyAction> DailyActions
        {
            get { return dailyActions; }
            set
            {
                dailyActions = value;
                raisePropertyChanged("DailyActions");
            }
        }



        private RelayCommand checkInCommand;
        public ICommand CheckInCommand { get { return checkInCommand; } }
        private void checkInCommandCommand_Execute(object parameter)
        {
            try
            {
                Log.Instance.Info("Check In ...");
                Service1Client empService = new Service1Client();
                if (isSpecificTimeEnabled)
                {
                    empService.doSpecifiedAction(Employee.Id, employee.Id, SpecificDate, Transaction_Type.Check_In);
                    sendEmail(Transaction_Type.Check_In, employee, SpecificDate, workedHours, breakHours);
                }
                else
                {
                    empService.checkIn(employee.Id);
                    sendEmail(Transaction_Type.Check_In, employee, DateTime.Now, workedHours, breakHours);
                }
                empService.Close();
                ResetLayout();
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("btnCheckIn_Click", ex);
            }
        }

        System.Threading.CancellationTokenSource documentTestingCancellationTokenSource;
        System.Threading.CancellationToken documentTestingCancellationToken;

        public static void sendEmail(Transaction_Type type, IEmployee employee, DateTime date, TimeSpan workedHours, TimeSpan breakHours)
        {
            Log.Instance.Info("Sending Email ...");
            Task ActionTask = new Task(new Action(() =>
            {
                StringBuilder message = DailyActionsMessageBody(employee, workedHours, breakHours);
                System.Net.NetworkCredential SMTPUserInfo = new System.Net.NetworkCredential("REDACTED", GetPassword());
                MailMessage Empmail = new MailMessage("REDACTED", employee.Email, type.ToString(), message.ToString());
                MailMessage Adminmail = new MailMessage("REDACTED", "REDACTED@example.com", string.Format("{0} {1} {2} at {3}", employee.First_Name, employee.Last_Name, type.ToString(), date.ToString("f")), message.ToString());
                SmtpClient client = new SmtpClient("mail.messagingengine.com", 587);
                client.EnableSsl = true;
                client.Timeout = 100;
                Empmail.IsBodyHtml = true;
                Adminmail.IsBodyHtml = true;
                client.Credentials = SMTPUserInfo;
                try
                {
                    client.Send(Empmail);
                    client.Send(Adminmail);
                }
                catch (Exception ex)
                {
                    Log.Instance.ErrorException("sendEmail", ex);
                }
            }), System.Threading.Tasks.TaskCreationOptions.LongRunning);
            ActionTask.Start();
        }

        private static StringBuilder DailyActionsMessageBody(IEmployee employee, TimeSpan workedHours, TimeSpan breakHours)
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

        private RelayCommand checkOutCommand;
        public ICommand CheckOutCommand { get { return checkOutCommand; } }
        private void checkOutCommandCommand_Execute(object parameter)
        {
            try
            {
                Log.Instance.Info("Check Out ...");
                Service1Client empService = new Service1Client();
                if (isSpecificTimeEnabled)
                {
                    empService.doSpecifiedAction(employee.Id, employee.Id, SpecificDate, Transaction_Type.Check_Out);
                    sendEmail(Transaction_Type.Check_Out, employee, SpecificDate, workedHours, breakHours);
                }
                else
                {
                    empService.checkOut(employee.Id);
                    sendEmail(Transaction_Type.Check_Out, employee, DateTime.Now, workedHours, breakHours);
                }
                empService.Close();
                ResetLayout();
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("btnCheckOut_Click", ex);
            }
        }

        private void ResetLayout()
        {
            StandByScreen STUC = new StandByScreen();
            mainWindow.Content = STUC;
        }

        private RelayCommand stepInCommand;
        public ICommand StepInCommand { get { return stepInCommand; } }
        private void stepInCommandCommand_Execute(object parameter)
        {
            try
            {
                Log.Instance.Info("Step In ...");
                Service1Client empService = new Service1Client();
                if (isSpecificTimeEnabled)
                {
                    empService.doSpecifiedAction(employee.Id, employee.Id, SpecificDate, Transaction_Type.Step_In);
                    sendEmail(Transaction_Type.Step_In, employee, SpecificDate, workedHours, breakHours);
                }
                else
                {
                    empService.stepIn(employee.Id);
                    sendEmail(Transaction_Type.Step_In, employee, DateTime.Now, workedHours, breakHours);
                }
                empService.Close();
                ResetLayout();
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("btnStepIn_Click", ex);
            }
        }

        private RelayCommand stepOutCommand;
        public ICommand StepOutCommand { get { return stepOutCommand; } }
        private void stepOutCommandCommand_Execute(object parameter)
        {
            try
            {
                Log.Instance.Info("Step Out ...");
                Service1Client empService = new Service1Client();
                if (isSpecificTimeEnabled)
                {
                    empService.doSpecifiedAction(employee.Id, employee.Id, SpecificDate, Transaction_Type.Step_Out);
                    sendEmail(Transaction_Type.Step_Out, employee, SpecificDate, workedHours, breakHours);
                }
                else
                {
                    empService.stepOut(employee.Id);
                    sendEmail(Transaction_Type.Step_Out, employee, DateTime.Now, workedHours, breakHours);
                }
                empService.Close();
                ResetLayout();
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("btnStepOut_Click", ex);
            }

        }

        private RelayCommand specificTimeCommand;
        public ICommand SpecificTimeCommand { get { return specificTimeCommand; } }
        private void specificTimeCommand_Execute(object parameter)
        {
            if (IsSpecificTimeEnabled)
            {
                IsSpecificTimeEnabled = false;
            }
            else
            {
                IsSpecificTimeEnabled = true;
            }
        }

        private RelayCommand editPictureCommand;
        public ICommand EditPictureCommand { get { return editPictureCommand; } }
        private void editPictureCommand_Execute(object parameter)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Images (*.jpg, *.jpeg, *.png, *.gif)|*.jpg;*.jpeg;*.png;*.gif";
            dialog.Title = "Please select an image file to encrypt.";
            if (dialog.ShowDialog().Value == true)
            {
                byte[] ProfilePicture = getByteArrayFromImage(new BitmapImage(new Uri(dialog.FileName)));
                Employee.Image = ProfilePicture;
                Service1Client empService = new Service1Client();
                empService.updateEmployeeInformation(Employee.Id, Employee.First_Name, Employee.Last_Name, Employee.Email, Employee.Start_Date, Employee.Is_Active,
                    Employee.Deactivate_Date, ProfilePicture, Employee.FingurePrint, Employee.Employee_Type, Employee.Salary, Employee.Is_Admin);
                empService.Close();
            }
        }

        public byte[] getByteArrayFromImage(BitmapImage imageC)
        {
            MemoryStream memStream = new MemoryStream();
            JpegBitmapEncoder encoder = new JpegBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(imageC));
            encoder.Save(memStream);
            return memStream.GetBuffer();
        }

        private RelayCommand undoLastActionCommand;
        public ICommand UndoLastActionCommand { get { return undoLastActionCommand; } }
        private void undoLastActionCommand_Execute(object parameter)
        {
            try
            {
                if (System.Windows.MessageBox.
                    Show("The Last action that you did will be deleted, Are you sure ?", "Undo Last Action", System.Windows.MessageBoxButton.YesNo)
                    == System.Windows.MessageBoxResult.Yes)
                {
                    Log.Instance.Info("Undo Some Action ...");
                    Service1Client empservice = new Service1Client();
                    empservice.deleteLastAction(employee.Id);
                    empservice.Close();
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("MenuItem_Click_7", ex);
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

        private RelayCommand sendReportByEmailCommand;
        public ICommand SendReportByEmailCommand { get { return sendReportByEmailCommand; } }
        private void sendReportByEmailCommand_Execute(object parameter)
        {
            try
            {
                Log.Instance.Info("sending monthly report by email ...");
                MessageBox.Show("check your email to view the monthly report");
                Mouse.OverrideCursor = Cursors.Wait;
                DateTime startD = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                DateTime endD = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
                report= ReportManager.getSelectedEmployeeReport(employee, startD, endD);
                //finalReport = reportManager.getFinalReport(employee.Id, startD, endD,report);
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
                client.Send(mail);
                Mouse.OverrideCursor = null;
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("MenuItem_Click_9", ex);
            }
        }

        private void SendLateListByEmailCommand_Executed(object obj)
        {
            #region Send Late Message To ssgeneral

            List<LatePersonItem> latePeople = new List<LatePersonItem>();
            List<AbsencePersonItem> AbsencePeople = new List<AbsencePersonItem>();
            List<PersonLeaveItem> PeopleOnLeave = new List<PersonLeaveItem>();
            //latenessTimer.Stop();
            TimeSpan CurrentTime = DateTime.Now.TimeOfDay;

            try
            {
                Service1Client empService = new Service1Client();
                var empList = empService.getEmployees();
                foreach (var emp in empList)
                {
                    ReportItem report = ReportManager.getSelectedEmployeeReport(emp, DateTime.Now.Date, DateTime.Now.AddDays(1).Date).FirstOrDefault();
                    if (report != null && report.Delay != null && report.Delay.Value > TimeSpan.FromMinutes(30))
                    {
                        latePeople.Add(new LatePersonItem() { EmployeeName = emp.First_Name + " " + emp.Last_Name, Delay = report.Delay.Value });
                    }
                    if (report.type == Schedule_Type.Attendance && report.actual_attend == null)
                    {
                        AbsencePeople.Add(new AbsencePersonItem() { EmployeeName = emp.First_Name + " " + emp.Last_Name });
                    }
                    if (report.leave_hours != null && report.leave_hours.Value > new TimeSpan(0,0,1) )
                    {
                        PeopleOnLeave.Add(new PersonLeaveItem() { EmployeeName = emp.First_Name + " " + emp.Last_Name, LeaveHours = report.leave_hours.Value });
                    }
                }
                StringBuilder LateListMessage = ReportManager.LateListMessageBody(latePeople);

                #region Send Message
                Log.Instance.Info("Sending Email ...");

                System.Net.NetworkCredential SMTPUserInfo = new System.Net.NetworkCredential("REDACTED", GetPassword());
                MailMessage Empmail = new MailMessage("REDACTED", Employee.Email, "Late List Email  -  " + DateTime.Now.ToLongDateString(), LateListMessage.ToString());
                //MailMessage Ahumail = new MailMessage("REDACTED", "REDACTED@example.com", "Late List Email  -  " + DateTime.Now.ToLongDateString(), LateListMessage.ToString());
                //MailMessage hasanmail = new MailMessage("REDACTED", "REDACTED@example.com", "Late List Email  -  " + DateTime.Now.ToLongDateString(), LateListMessage.ToString());
                SmtpClient client = new SmtpClient("mail.messagingengine.com", 587);
                client.EnableSsl = true;
                client.Timeout = 10000;
                Empmail.IsBodyHtml = true;
                //Ahumail.IsBodyHtml = true;
                //hasanmail.IsBodyHtml = true;
                client.Credentials = SMTPUserInfo;
                try
                {
                    client.Send(Empmail);
                    MessageBox.Show("An Email has sent to you");
                    //client.Send(Ahumail);
                    //client.Send(hasanmail);
                }
                catch (Exception ex)
                {
                    Log.Instance.ErrorException("sendEmail", ex);
                    MessageBox.Show("Error in seding the email, please try again!");
                }


                #endregion

            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("Generating Late List Failded", ex);
            }


            #endregion
        }

        private RelayCommand newEmployeeCommand;
        public ICommand NewEmployeeCommand { get { return newEmployeeCommand; } }
        private void newEmployeeCommand_Execute(object parameter)
        {
            (parameter as MainScreen).capturer.StopCapture();
            Log.Instance.Info("open New Employee window ...");
            NewEmployee ne = new NewEmployee(newEmpVM);
            ne.ShowDialog();
            ne.Capturer.StopCapture();
            ne.Capturer = null;
            ne = null;
            (parameter as MainScreen).RenewCapturer();
        }

        private RelayCommand addScheduleCommand;
        public ICommand AddScheduleCommand { get { return addScheduleCommand; } }
        private void addScheduleCommand_Execute(object parameter)
        {
            Log.Instance.Info("open attendance window ...");
            attendance at = new attendance();
            at.ShowDialog();
        }

        private RelayCommand viewScheduleCommand;
        public ICommand ViewScheduleCommand { get { return viewScheduleCommand; } }
        private void viewScheduleCommand_Execute(object parameter)
        {
            Log.Instance.Info("open employee Schedule window ...");
            employeeSchedule empsschedule = new employeeSchedule();
            empsschedule.ShowDialog();
        }

        private RelayCommand monthlyReportCommand;
        public ICommand MonthlyReportCommand { get { return monthlyReportCommand; } }
        private void monthlyReportCommand_Execute(object parameter)
        {
            Log.Instance.Info("open Monthly Report window ...");
            empMonthlyReport empReport = new empMonthlyReport(employee.Id);
            empReport.ShowDialog();
        }

        private RelayCommand holidaysCommand;
        public ICommand HolidaysCommand { get { return holidaysCommand; } }
        private void holidaysCommand_Execute(object parameter)
        {
            Log.Instance.Info("open holidays window ...");
            holidays holid = new holidays();
            holid.ShowDialog();
        }

        private RelayCommand employeesCommand;
        public RelayCommand SendLateListByEmailCommand { get; set; }
        private List<ReportItem> report;
        //private FinalReport finalReport;
        public ICommand EmployeesCommand { get { return employeesCommand; } }
        private void employeesCommand_Execute(object parameter)
        {
            Log.Instance.Info("open Employees Actions window ...");
            EmployeesActions emps = new EmployeesActions(Employee);
            emps.ShowDialog();
        }

    }
    public class DailyAction : ViewModelBase
    {
        private int actionNum;
        public int ActionNum
        {
            get { return actionNum; }
            set { actionNum = value; raisePropertyChanged("ActionNum"); }
        }

        private Transaction_Type actionType;
        public Transaction_Type ActionType
        {
            get { return actionType; }
            set { actionType = value; raisePropertyChanged("ActionType"); }
        }
        public string ActionString
        {
            get
            {
                switch (actionType)
                {
                    case Transaction_Type.Check_In:
                        return "Check In";
                    case Transaction_Type.Check_Out:
                        return "Check Out";
                    case Transaction_Type.Step_In:
                        return "Step In";
                    case Transaction_Type.Step_Out:
                        return "Step Out";
                    default:
                        return "";
                }
            }
        }

        private DateTime actionTime;
        public DateTime ActionTime
        {
            get { return actionTime; }
            set { actionTime = value; raisePropertyChanged("ActionTime"); }
        }
    }
}
