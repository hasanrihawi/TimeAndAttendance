using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace EmployeeService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface IService1
    {
        [OperationContract]
        List<IEmployee> getEmployees();
        [OperationContract]
        List<IEmployee> getUnSyncEmployees();
        [OperationContract]
        List<IAttendance_Transaction> getUnSyncAttendance_Trans();
        [OperationContract]
        List<IMonthly_Schedule> getUnSyncMonthly_Sched();
        [OperationContract]
        List<IHolidays> getUnSyncHolidays();
        [OperationContract]
        void syncEmployees(List<IEmployee> EmployeeToSync);
        [OperationContract]
        void syncAttendance_Trans(List<IAttendance_Transaction> Attendance_TransactionToSync);
        [OperationContract]
        void syncMonthly_Sched(List<IMonthly_Schedule> Monthly_SchedToSync);
        [OperationContract]
        void syncHolidays(List<IHolidays> HolidaysToSync);
        [OperationContract]
        List<IAttendance_Transaction> getAttendance_TransactionByNameDate(Guid empID, DateTime date);
        [OperationContract]
        List<IAttendance_Transaction> getAttendTransByIDDate(Guid empID, DateTime start, DateTime end);
        [OperationContract]
        List<IMonthly_Schedule> getDaySechedByIDDate(Guid empID, DateTime start, DateTime end);
        [OperationContract]
        List<IAttendance_Transaction> getAtt_TransByTwoDays(Guid empID);
        [OperationContract]
        List<IMonthly_Schedule> getMonthly_Schedule(Guid empID, int year, int month);
        [OperationContract]
        bool Enroll(byte[] Template, string firstName, string lastName, string email, DateTime startDate, Boolean isActive, DateTime deactiveDate, Employee_Type empType, int salary, Boolean isAmin, byte[] image);
        [OperationContract]
        IEmployee getEmployee(Guid id);
        [OperationContract]
        List<IEmployee> getDeveloperEmployees();
        [OperationContract]
        List<IEmployee> getTechnical_SupportEmployees();
        [OperationContract]
        int getCheckedIN(Guid CurrEmployeeId);
        [OperationContract]
        int getCheckedOUT(Guid CurrEmployeeId);
        [OperationContract]
        int getStepedINCount(Guid CurrEmployeeId);
        [OperationContract]
        int getStepedOUTCount(Guid CurrEmployeeId);
        [OperationContract]
        bool[] getExtendOrNot(Guid empID, DateTime start, DateTime end);
        [OperationContract]
        void checkIn(Guid empID);
        [OperationContract]
        void checkOut(Guid empID);
        [OperationContract]
        void stepIn(Guid empID);
        [OperationContract]
        void stepOut(Guid empID);
        [OperationContract]
        void newAttend(Guid empID, DateTime startDate, DateTime endDate, int startHour, int endHour, Schedule_Type type, string remarks);
        [OperationContract]
        void doSpecifiedAction(Guid empID, DateTime date, Transaction_Type type);
        [OperationContract]
        IAttendance_Transaction getLastAction(Guid empID);
        [OperationContract]
        void updateEmployeeInformation(Guid empID, string First_Name, string Last_Name, string Email, DateTime Start_Date, bool Is_Active, DateTime Deactivate_Date, byte[] Image, Employee_Type Employee_Type, int Salary, bool Is_Admin);
        [OperationContract]
        void deleteLastAction(Guid empID);
        [OperationContract]
        void deleteSpecifiedAction(Guid actionID);
        [OperationContract]
        void deleteSpecifiedSchedule(Guid scheduleID);
        // TODO: Add your service operations here
        [OperationContract]
        int getVacationsThisYear(Guid empID, int year);
        [OperationContract]
        TimeSpan? getLeavesThisYear(Guid empID, int year);
        [OperationContract]
        List<IHolidays> getHolidays();
        [OperationContract]
        void deleteHoliday(Guid holdayID);
        [OperationContract]
        void addHoliday(DateTime date, string description);
        [OperationContract]
        bool[] isDayHoliday(DateTime start, DateTime end);
        [OperationContract]
        int getFixedRowsCount(Guid empID, DateTime startDate, DateTime endDate);
        [OperationContract]
        int getDeletedActionsCount(Guid empID, DateTime startDate, DateTime endDate);
    }

    [DataContract]
    public class IEmployee
    {
        [DataMember]
        public Guid Id { get; set; }
        [DataMember]
        public string First_Name { get; set; }
        [DataMember]
        public string Last_Name { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public byte[] FingurePrint { get; set; }
        [DataMember]
        public System.DateTime Start_Date { get; set; }
        [DataMember]
        public bool Is_Active { get; set; }
        [DataMember]
        public System.DateTime Deactivate_Date { get; set; }
        [DataMember]
        public byte[] Image { get; set; }
        [DataMember]
        public Employee_Type Employee_Type { get; set; }
        [DataMember]
        public int Salary { get; set; }
        [DataMember]
        public bool Is_Admin { get; set; }
        [DataMember]
        public bool? isDeleted { get; set; }
        [DataMember]
        public bool? isSync { get; set; }
        public IEmployee(Guid Id, string First_Name, string Last_Name, string Email, byte[] FingurePrint, DateTime Start_Date, bool Is_Active, DateTime Deactivate_Date, byte[] Image, Employee_Type Employee_Type, int Salary, bool Is_Admin, bool? isDeleted, bool? isSync)
        {
            this.Id = Id;
            this.First_Name = First_Name;
            this.Last_Name = Last_Name;
            this.Email = Email;
            this.FingurePrint = FingurePrint;
            this.Start_Date = Start_Date;
            this.Is_Active = Is_Active;
            this.Deactivate_Date = Deactivate_Date;
            this.Image = Image;
            this.Employee_Type = Employee_Type;
            this.Salary = Salary;
            this.Is_Admin = Is_Admin;
            this.isDeleted = isDeleted;
            this.isSync = isSync;
        }
    }

    [DataContract]
    public class IAttendance_Transaction
    {
        [DataMember]
        public Guid Id { get; set; }
        [DataMember]
        public System.DateTime Transaction_Date { get; set; }
        [DataMember]
        public Transaction_Type Transaction_Type { get; set; }
        [DataMember]
        public bool Is_Fixed { get; set; }
        [DataMember]
        public Guid Employee_Id { get; set; }
        [DataMember]
        public string remarks { get; set; }
        [DataMember]
        public bool? isDeleted { get; set; }
        [DataMember]
        public bool? isSync { get; set; }
        public IAttendance_Transaction(Guid Id, DateTime Transaction_Date, Transaction_Type Transaction_Type, bool Is_Fixed, Guid Employee_Id, string remarks, bool? isDeleted, bool? isSync)
        {
            this.Id = Id;
            this.Transaction_Date = Transaction_Date;
            this.Transaction_Type = Transaction_Type;
            this.Is_Fixed = Is_Fixed;
            this.Employee_Id = Employee_Id;
            this.remarks = remarks;
            this.isDeleted = isDeleted;
            this.isSync = isSync;
        }
    }

    [DataContract]
    public class IMonthly_Schedule
    {
        [DataMember]
        public Guid Id { get; set; }
        [DataMember]
        public System.DateTime Start_Date { get; set; }
        [DataMember]
        public System.DateTime End_Date { get; set; }
        [DataMember]
        public Nullable<System.TimeSpan> Attend_Start_Time { get; set; }
        [DataMember]
        public Nullable<System.TimeSpan> Attend_End_Time { get; set; }
        [DataMember]
        public Schedule_Type Type { get; set; }
        [DataMember]
        public Guid Employee_Id { get; set; }
        [DataMember]
        public string remarks { get; set; }
        [DataMember]
        public bool? isDeleted { get; set; }
        [DataMember]
        public bool? isSync { get; set; }
        public IMonthly_Schedule(Guid Id, DateTime Start_Date, DateTime End_Date, Nullable<System.TimeSpan> Attend_Start_Time, Nullable<System.TimeSpan> Attend_End_Time, Schedule_Type Type, Guid Employee_Id, string remarks, bool? isDeleted, bool? isSync)
        {
            this.Id = Id;
            this.Start_Date = Start_Date;
            this.End_Date = End_Date;
            this.Attend_Start_Time = Attend_Start_Time;
            this.Attend_End_Time = Attend_End_Time;
            this.Type = Type;
            this.Employee_Id = Employee_Id;
            this.remarks = remarks;
            this.isDeleted = isDeleted;
            this.isSync = isSync;
        }
    }

    [DataContract]
    public class IHolidays
    {
        [DataMember]
        public Guid Id { get; set; }
        [DataMember]
        public DateTime date { get; set; }
        [DataMember]
        public string description { get; set; }
        [DataMember]
        public bool? isDeleted { get; set; }
        [DataMember]
        public bool? isSync { get; set; }
        public IHolidays(Guid Id, DateTime date, string description, bool? isDeleted, bool? isSync)
        {
            this.Id = Id;
            this.date = date;
            this.description = description;
            this.isDeleted = isDeleted;
            this.isSync = isSync;
        }
    }
    // Use a data contract as illustrated in the sample below to add composite types to service operations.

}
