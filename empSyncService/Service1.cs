using empSyncService.ServiceReference2;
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

        Timer dispatcherTimer = new Timer();

        public void OnDebug()
        {
            OnStart(null);
        }

        protected override void OnStart(string[] args)
        {
            dispatcherTimer.Elapsed += new ElapsedEventHandler(OnTimedEvent);
            //3600000;
            dispatcherTimer.Interval = 1000;
            dispatcherTimer.Enabled = true;
            //ServiceReference1.IEmployee emp = new ServiceReference1.IEmployee();
            //ServiceReference2.IEmployee emp2 = emp;
        }

        private void OnTimedEvent(object sender, ElapsedEventArgs e)
        {
            dispatcherTimer.Stop();

            #region connect to local DB and get data
            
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
                Attendance_TransListToSync.Add(new ServiceReference2.IAttendance_Transaction { Id= item.Id, Transaction_Date= item.Transaction_Date, Transaction_Type= (ServiceReference2.Transaction_Type)item.Transaction_Type, Is_Fixed =item.Is_Fixed, Employee_Id= item.Employee_Id,isDeleted= item.isDeleted,isSync= item.isSync });
            }

            List<ServiceReference1.IMonthly_Schedule> Monthly_SchedList = localDB.getUnSyncMonthly_Sched().ToList();
            List<ServiceReference2.IMonthly_Schedule> Monthly_SchedListToSync = new List<ServiceReference2.IMonthly_Schedule>();
            foreach (var item in Monthly_SchedList)
            {
                Monthly_SchedListToSync.Add(new ServiceReference2.IMonthly_Schedule { Id= item.Id,Start_Date= item.Start_Date,End_Date= item.End_Date, Attend_Start_Time = item.Attend_Start_Time,Attend_End_Time= item.Attend_End_Time,Type= (ServiceReference2.Schedule_Type)item.Type,Employee_Id= item.Employee_Id,isDeleted= item.isDeleted,isSync= item.isSync });
            }


            List<ServiceReference1.IHolidays> HolidaysList = localDB.getUnSyncHolidays().ToList();
            List<ServiceReference2.IHolidays> HolidaysListToSync = new List<ServiceReference2.IHolidays>();
            foreach (var item in HolidaysList)
            {
                HolidaysListToSync.Add(new ServiceReference2.IHolidays {Id= item.Id,date= item.date, isDeleted= item.isDeleted,isSync= item.isSync });
            }



            #endregion


            #region upload UnSync data to online database and mark the data as sync
            
            ServiceReference2.Service1Client onlineDB = new ServiceReference2.Service1Client();
            bool x = onlineDB.SyncEmployee(GetAuth(), employeesListToSync.ToArray());
            if (x==true)
            {
                localDB.syncEmployees(employeesList.ToArray());
                x = false;
            }
            x = onlineDB.SyncIAttendance_Transaction(GetAuth(), Attendance_TransListToSync.ToArray());
            if (x == true)
            {
                localDB.syncAttendance_Trans(Attendance_TransList.ToArray());
                x = false;
            }
            x = onlineDB.SyncIMonthly_Schedule(GetAuth(), Monthly_SchedListToSync.ToArray());
            if (x == true)
            {
                localDB.syncMonthly_Sched(Monthly_SchedList.ToArray());
                x = false;
            }
            x = onlineDB.SyncIHolidays(GetAuth(), HolidaysListToSync.ToArray());
            if (x == true)
            {
                localDB.syncHolidays(HolidaysList.ToArray());
                x = false;
            }
            onlineDB.Close();
            localDB.Close();
            #endregion

            //DateTime startD = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            //DateTime endD = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
            //System.Net.NetworkCredential SMTPUserInfo = new System.Net.NetworkCredential("REDACTED", GetPassword());
            //MailMessage mail = new MailMessage("REDACTED", "REDACTED@example.com", "Monthly Report", "your monthly report is in Attachments");
            ////NetworkCredential auth = new NetworkCredential("REDACTED",secur
            //SmtpClient client = new SmtpClient("mail.messagingengine.com", 587);

            //client.EnableSsl = true;
            //mail.IsBodyHtml = true;
            //client.Credentials = SMTPUserInfo;
            //client.Send(mail);
            dispatcherTimer.Start();
        }
        public IAuthintication GetAuth()
        {
            return new IAuthintication() { UserName = "REDACTED", Password = "REDACTED" };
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
