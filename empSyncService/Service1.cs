using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net.Mail;
using System.Security;
using System.ServiceProcess;
using System.Text;
using System.Timers;

namespace empSyncService
{
    public partial class Service1 : ServiceBase
    {
        public Service1()
        {
            InitializeComponent();
        }
        bool emailsSent = false;
        Timer dispatcherTimer = new Timer();

        public void OnDebug()
        {
            OnStart(null);
        }

        protected override void OnStart(string[] args)
        {
            dispatcherTimer.Elapsed += new ElapsedEventHandler(OnTimedEvent);
            dispatcherTimer.Interval =  1000;
            dispatcherTimer.Enabled = true;
        }

        private void OnTimedEvent(object sender, ElapsedEventArgs e)
        {
            dispatcherTimer.Stop();
            try
            {
                #region connect to local DB and get data
                //Log.Instance.Info("connect to local DB and get data ...");
                ServiceReference1.Service1Client localDB = new ServiceReference1.Service1Client();
                List<ServiceReference1.IEmployee> employeesList = localDB.getUnSyncEmployees().ToList();
                List<ServiceReference2.IEmployee> employeesListToSync = new List<ServiceReference2.IEmployee>();
                foreach (var item in employeesList)
                {
                    employeesListToSync.Add(new ServiceReference2.IEmployee { Id = item.Id, First_Name = item.First_Name, Last_Name = item.Last_Name, Email = item.Email, FingurePrint = item.FingurePrint, Start_Date = item.Start_Date, Is_Active = item.Is_Active, Deactivate_Date = item.Deactivate_Date, Image = item.Image, Employee_Type = (ServiceReference2.Employee_Type)item.Employee_Type, Salary = item.Salary, Is_Admin = item.Is_Admin, isDeleted = item.isDeleted, isSync = item.isSync });
                }

                List<ServiceReference1.IAttendance_Transaction> Attendance_TransList = localDB.getUnSyncAttendance_Trans().ToList();
                List<ServiceReference2.IAttendance_Transaction> Attendance_TransListToSync = new List<ServiceReference2.IAttendance_Transaction>();
                foreach (var item in Attendance_TransList)
                {
                    Attendance_TransListToSync.Add(new ServiceReference2.IAttendance_Transaction { Id = item.Id, Transaction_Date = item.Transaction_Date, Transaction_Type = (ServiceReference2.Transaction_Type)item.Transaction_Type, Is_Fixed = item.Is_Fixed, Employee_Id = item.Employee_Id, isDeleted = item.isDeleted, isSync = item.isSync });
                }

                List<ServiceReference1.IMonthly_Schedule> Monthly_SchedList = localDB.getUnSyncMonthly_Sched().ToList();
                List<ServiceReference2.IMonthly_Schedule> Monthly_SchedListToSync = new List<ServiceReference2.IMonthly_Schedule>();
                foreach (var item in Monthly_SchedList)
                {
                    Monthly_SchedListToSync.Add(new ServiceReference2.IMonthly_Schedule { Id = item.Id, Start_Date = item.Start_Date, End_Date = item.End_Date, Attend_Start_Time = item.Attend_Start_Time, Attend_End_Time = item.Attend_End_Time, Type = (ServiceReference2.Schedule_Type)item.Type, Employee_Id = item.Employee_Id, isDeleted = item.isDeleted, isSync = item.isSync });
                    break;
                }


                List<ServiceReference1.IHolidays> HolidaysList = localDB.getUnSyncHolidays().ToList();
                List<ServiceReference2.IHolidays> HolidaysListToSync = new List<ServiceReference2.IHolidays>();
                foreach (var item in HolidaysList)
                {
                    HolidaysListToSync.Add(new ServiceReference2.IHolidays { Id = item.Id, date = item.date, isDeleted = item.isDeleted, isSync = item.isSync });
                }

                #endregion
                #region upload UnSync data to online database and mark the data as sync
                //Log.Instance.Info("upload UnSync data to online database and mark the data as sync ...");
                ServiceReference2.Service1Client onlineDB = new ServiceReference2.Service1Client();
                if (employeesListToSync.Count >0)
                {
                    bool x = onlineDB.SyncEmployee(GetAuth(), employeesListToSync.ToArray());
                    if (x == true)
                    {
                        localDB.syncEmployees(employeesList.ToArray());
                        x = false;
                    }
                }
                if (Attendance_TransListToSync.Count > 0)
                {
                    bool x = onlineDB.SyncIAttendance_Transaction(GetAuth(), Attendance_TransListToSync.ToArray());
                    if (x == true)
                    {
                        localDB.syncAttendance_Trans(Attendance_TransList.ToArray());
                        x = false;
                    }
                }
                if (Monthly_SchedListToSync.Count >0)
                {
                    bool x = onlineDB.SyncIMonthly_Schedule(GetAuth(), Monthly_SchedListToSync.ToArray());
                    if (x == true)
                    {
                        localDB.syncMonthly_Sched(Monthly_SchedList.ToArray());
                        x = false;
                    }
                }
                if (HolidaysListToSync.Count >0)
                {
                    bool x = onlineDB.SyncIHolidays(GetAuth(), HolidaysListToSync.ToArray());
                    if (x == true)
                    {
                        localDB.syncHolidays(HolidaysList.ToArray());
                        x = false;
                    }
                }
                onlineDB.Close();
                localDB.Close();
                #endregion
                #region send monthly reports to REDACTED@example.com
                DateTime nowDate = DateTime.Now;
                if (nowDate.Day == 1 && emailsSent == false)
	            {
                    //Log.Instance.Info("send monthly reports to REDACTED@example.com ...");
		            DateTime previousMonth = nowDate.AddMonths(-1);
                    DateTime start = new DateTime(previousMonth.Year, previousMonth.Month, 1);
                    DateTime end = new DateTime(previousMonth.Year, previousMonth.Month, DateTime.DaysInMonth(previousMonth.Year,previousMonth.Month));
                    ServiceReference1.Service1Client empService = new ServiceReference1.Service1Client();
                    List<empSyncService.ServiceReference1.IEmployee> emps= empService.getEmployees().ToList();
                    foreach (var emp in emps)
                    {
                        //Log.Instance.Info(string.Format("Sending to {0} {1}", emp.First_Name, emp.Last_Name));
                        Employees.ReportManager.getSelectedEmployeeReport(emp, start, end);
                        StringBuilder message = Employees.ReportManager.fullReportMessageBody(emp, start, end);
                        System.Net.NetworkCredential SMTPUserInfo = new System.Net.NetworkCredential("REDACTED", GetPassword());
                        MailMessage adminmail = new MailMessage("REDACTED", "REDACTED@example.com", string.Format("{0} {1} Monthly Report for {2}", emp.First_Name, emp.Last_Name, previousMonth.ToString("Y")), "The monthly report is in Attachments");
                        MailMessage empmail = new MailMessage("REDACTED", emp.Email, string.Format("{0} {1} Monthly Report for {2}", emp.First_Name, emp.Last_Name, previousMonth.ToString("Y")), "The monthly report is in Attachments");
                        SmtpClient client = new SmtpClient("mail.messagingengine.com", 587);
                        string fileName = string.Format("{0} {1}.html", emp.First_Name, emp.Last_Name);
                        System.IO.File.WriteAllText(fileName, message.ToString());
                        adminmail.Attachments.Add(new Attachment(fileName));
                        empmail.Attachments.Add(new Attachment(fileName));
                        client.EnableSsl = true;
                        adminmail.IsBodyHtml = true;
                        empmail.IsBodyHtml = true;
                        client.Credentials = SMTPUserInfo;
                        client.Send(adminmail);
                        //client.Send(empmail);
                    }
                    emailsSent = true;
	            }
                if (nowDate.Day == DateTime.DaysInMonth(nowDate.Year,nowDate.Month))
                {
                    emailsSent = false;
                }
	            #endregion
            }
            catch (Exception ex)
            {
                Log.Instance.Info("...........................................................................................");
                Log.Instance.Info("*******************************************************************************************");
                Log.Instance.Info("...........................................................................................");
                Log.Instance.ErrorException("Sync Service", ex);
                Log.Instance.Info("...........................................................................................");
                Log.Instance.Info("*******************************************************************************************");
                Log.Instance.Info("...........................................................................................");
            }
            dispatcherTimer.Start();
        }

        public empSyncService.ServiceReference2.IAuthintication GetAuth()
        {
            return new empSyncService.ServiceReference2.IAuthintication() { UserName = "REDACTED", Password = "REDACTED" };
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

        protected override void OnStop()
        {

        }
    }
}
