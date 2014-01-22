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
        List<IAttendance_Transaction> getAttendance_TransactionByNameDate(int empID, DateTime date);
        [OperationContract]
        List<IAttendance_Transaction> getAttendTransByIDDate(int empID, int year, int month, int day);
        [OperationContract]
        List<IMonthly_Schedule> getDaySechedByIDDate(int empID, int year, int month, int day);
        [OperationContract]
        List<IAttendance_Transaction> getAtt_TransByTwoDays(int empID);
        [OperationContract]
        List<IMonthly_Schedule> getMonthly_Schedule(int empID, int year, int month);
        [OperationContract]
        bool Enroll(byte[] Template, string firstName, string lastName, string email, DateTime startDate, Boolean isActive, DateTime deactiveDate, Employee_Type empType, int salary, Boolean isAmin, byte[] image);
        [OperationContract]
        IEmployee getEmployee(int id);
        [OperationContract]
        List<IEmployee> getDeveloperEmployees();
        [OperationContract]
        List<IEmployee> getTechnical_SupportEmployees();
        [OperationContract]
        int getCheckedIN(int CurrEmployeeId);
        [OperationContract]
        int getCheckedOUT(int CurrEmployeeId);
        [OperationContract]
        int getStepedINCount(int CurrEmployeeId);
        [OperationContract]
        int getStepedOUTCount(int CurrEmployeeId);
        [OperationContract]
        bool getExtendOrNot(int empID, DateTime currenteDate);
        [OperationContract]
        void checkIn(int empID);
        [OperationContract]
        void checkOut(int empID);
        [OperationContract]
        void stepIn(int empID);
        [OperationContract]
        void stepOut(int empID);
        [OperationContract]
        void newAttend(int empID, DateTime startDate , DateTime endDate, int startHour, int endHour, Schedule_Type type);
        [OperationContract]
        void fixAttendanceTrans(int attendanceID, DateTime newDate);
        [OperationContract]
        void doSpecifiedAction(int empID, DateTime date, Transaction_Type type);
        [OperationContract]
        IAttendance_Transaction getLastAction(int empID);
        [OperationContract]
        void updateEmployeeInformation(int empID, string First_Name, string Last_Name, string Email, DateTime Start_Date, bool Is_Active, DateTime Deactivate_Date, byte[] Image, Employee_Type Employee_Type, int Salary, bool Is_Admin);
        [OperationContract]
        void deleteLastAction(int empID);
        [OperationContract]
        void deleteSpecifiedAction(int actionID);
        [OperationContract]
        void deleteSpecifiedSchedule(int scheduleID);
        // TODO: Add your service operations here
        [OperationContract]
        int getVacationsThisYear(int empID, int year);
        [OperationContract]
        TimeSpan? getLeavesThisYear(int empID, int year);
        [OperationContract]
        List<IHolidays> getHolidays();
        [OperationContract]
        void deleteHoliday(int holdayID);
        [OperationContract]
        void addHoliday(DateTime date, string description);
        [OperationContract]
        bool isDayHoliday(int month, int day);
        [OperationContract]
        int getFixedRowsCount(int empID,int year, int month);
    }

    [DataContract]
    public class IEmployee
    {
        [DataMember]
        public int Id { get; set; }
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
        public IEmployee(int Id, string First_Name, string Last_Name, string Email, byte[] FingurePrint, DateTime Start_Date, bool Is_Active, DateTime Deactivate_Date, byte[] Image, Employee_Type Employee_Type, int Salary, bool Is_Admin)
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
        }
    }

    [DataContract]
    public class IAttendance_Transaction
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public System.DateTime Transaction_Date { get; set; }
        [DataMember]
        public Transaction_Type Transaction_Type { get; set; }
        [DataMember]
        public bool Is_Fixed { get; set; }
        [DataMember]
        public int Employee_Id { get; set; }
        public IAttendance_Transaction(int Id, DateTime Transaction_Date, Transaction_Type Transaction_Type, bool Is_Fixed, int Employee_Id)
        {
            this.Id = Id;
            this.Transaction_Date = Transaction_Date;
            this.Transaction_Type = Transaction_Type;
            this.Is_Fixed = Is_Fixed;
            this.Employee_Id = Employee_Id;
        }
    }

    [DataContract]
    public class IMonthly_Schedule
    {
        [DataMember]
        public int Id { get; set; }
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
        public int Employee_Id { get; set; }
        public IMonthly_Schedule(int Id, DateTime Start_Date, DateTime End_Date, Nullable<System.TimeSpan> Attend_Start_Time, Nullable<System.TimeSpan> Attend_End_Time, Schedule_Type Type, int Employee_Id)
        {
            this.Id = Id;
            this.Start_Date = Start_Date;
            this.End_Date = End_Date;
            this.Attend_Start_Time = Attend_Start_Time;
            this.Attend_End_Time = Attend_End_Time;
            this.Type = Type;
            this.Employee_Id = Employee_Id;
        }
    }

    [DataContract]
    public class IHolidays
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public DateTime date { get; set; }
        [DataMember]
        public string description { get; set; }
        public IHolidays(int Id, DateTime date, string description)
        {
            this.Id = Id;
            this.date = date;
            this.description = description;
        }
    }
    // Use a data contract as illustrated in the sample below to add composite types to service operations.

}
