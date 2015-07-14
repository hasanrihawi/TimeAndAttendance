using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace EmployeeService
{
    // NOTE: You can use the "Rename"  command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class Service1 : IService1
    {
        public List<IEmployee> getEmployees()
        {
            using (var ctx = new Model1Container())
            {
                try
                {
                    List<IEmployee> emps = new List<IEmployee>();
                    foreach (var item in ctx.Employees.ToList())
                    {
                        IEmployee emp = new IEmployee(item.Id, item.First_Name, item.Last_Name, item.Email, item.FingurePrint, item.Start_Date, item.Is_Active, item.Deactivate_Date, null, item.Employee_Type, item.Salary, item.Is_Admin, item.isDeleted, item.isSync);
                        emps.Add(emp);
                    }
                    return emps;
                }
                catch (Exception)
                {
                    return null;
                }
            }
        }

        public List<IAttendance_Transaction> getAttendance_TransactionByNameDate(Guid empID, DateTime date)
        {
            using (var ctx = new Model1Container())
            {
                List<IAttendance_Transaction> sstoreturn = new List<IAttendance_Transaction>();
                var tmp = ctx.Attendance_Transaction.Where(c => c.EmployeeId == empID && c.Transaction_Date.Day == date.Day && c.Transaction_Date.Month == date.Month && c.Transaction_Date.Year == date.Year && (c.isDeleted == null || c.isDeleted == false)).ToList();
                foreach (var item in tmp)
                {
                    IAttendance_Transaction tt = new IAttendance_Transaction(item.Id, item.Transaction_Date, item.Transaction_Type, item.Is_Fixed, item.EmployeeId, item.remarks, item.isDeleted, item.isSync);
                    sstoreturn.Add(tt);
                }
                sstoreturn.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                return sstoreturn;
            }
        }

        public List<IAttendance_Transaction> getAtt_TransByTwoDays(Guid empID)
        {
            using (var ctx = new Model1Container())
            {
                List<IAttendance_Transaction> sstoreturn = new List<IAttendance_Transaction>();
                DateTime dateMinTwo = DateTime.Now.AddDays(-2);
                var tmp = ctx.Attendance_Transaction.Where(c => c.EmployeeId == empID && c.Transaction_Date >= dateMinTwo && (c.isDeleted == null || c.isDeleted == false)).ToList();
                foreach (var item in tmp)
                {
                    IAttendance_Transaction tt = new IAttendance_Transaction(item.Id, item.Transaction_Date, item.Transaction_Type, item.Is_Fixed, item.EmployeeId, item.remarks, item.isDeleted, item.isSync);
                    sstoreturn.Add(tt);
                }
                sstoreturn.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                return sstoreturn;
            }
        }

        public List<IMonthly_Schedule> getMonthly_Schedule(Guid empID, int year, int month)
        {
            using (var ctx = new Model1Container())
            {
                List<IMonthly_Schedule> sstoreturn = new List<IMonthly_Schedule>();
                var tmp = ctx.Monthly_Schedule.Where(c => c.EmployeeId == empID && c.Start_Date.Year == year && c.Start_Date.Month == month && (c.isDeleted == null || c.isDeleted == false)).ToList();
                foreach (var item in tmp)
                {
                    IMonthly_Schedule tt = new IMonthly_Schedule(item.Id, item.Start_Date, item.End_Date, new TimeSpan(item.Attend_Start_Time, 0, 0), new TimeSpan(item.Attend_End_Time, 0, 0), item.Schedule_Type, item.EmployeeId, item.remarks, item.isDeleted, item.isSync);
                    sstoreturn.Add(tt);
                }
                sstoreturn.Sort((a, b) => a.Start_Date.CompareTo(b.Start_Date));
                return sstoreturn;
            }
        }

        public IEmployee getEmployee(Guid id)
        {
            using (var ctx = new Model1Container())
            {
                Employee item = ctx.Employees.Where(c => c.Id == id && (c.isDeleted == null || c.isDeleted != true)).FirstOrDefault();
                return new IEmployee(item.Id, item.First_Name, item.Last_Name, item.Email, item.FingurePrint, item.Start_Date, item.Is_Active, item.Deactivate_Date, item.Image, item.Employee_Type, item.Salary, item.Is_Admin, item.isDeleted, item.isSync);
            }
        }

        //public int getStepedINCount(Guid CurrEmployeeId)
        //{
        //    using (var ctx = new Model1Container())
        //    {
        //        DateTime currenteDate = DateTime.Now.Date.AddDays(-2);
        //        return ctx.Attendance_Transaction.Where(c => c.EmployeeId == CurrEmployeeId).Where(c => c.Transaction_Type == Transaction_Type.Step_In)
        //            .Where(c => c.Transaction_Date >= currenteDate).Where(c => c.isDeleted == null || c.isDeleted != true).Count();
        //    }
        //}

        //public int getStepedOUTCount(Guid CurrEmployeeId)
        //{
        //    using (var ctx = new Model1Container())
        //    {
        //        DateTime currenteDate = DateTime.Now.Date.AddDays(-2);

        //        return ctx.Attendance_Transaction.Where(c => c.EmployeeId == CurrEmployeeId).Where(c => c.Transaction_Type == Transaction_Type.Step_Out)
        //            .Where(c => c.Transaction_Date >= currenteDate).Where(c => c.isDeleted == null || c.isDeleted != true).Count();
        //    }
        //}

        //public int getCheckedIN(Guid CurrEmployeeId)
        //{
        //    using (var ctx = new Model1Container())
        //    {
        //        DateTime currenteDate = DateTime.Now.Date.AddDays(-2);

        //        return ctx.Attendance_Transaction.Where(c => c.EmployeeId == CurrEmployeeId).Where(c => c.Transaction_Type == Transaction_Type.Check_In)
        //            .Where(c => c.Transaction_Date >= currenteDate).Where(c => c.isDeleted == null || c.isDeleted != true).Count();
        //    }
        //}

        //public int getCheckedOUT(Guid CurrEmployeeId)
        //{
        //    using (var ctx = new Model1Container())
        //    {
        //        DateTime currenteDate = DateTime.Now.Date.AddDays(-2);

        //        return ctx.Attendance_Transaction.Where(c => c.EmployeeId == CurrEmployeeId).Where(c => c.Transaction_Type == Transaction_Type.Check_Out)
        //            .Where(c => c.Transaction_Date >= currenteDate).Where(c => c.isDeleted == null || c.isDeleted != true).Count();
        //    }
        //}

        public bool Enroll(byte[] Template, string firstName, string lastName, string email, DateTime startDate, bool isActive, DateTime deactiveDate, Employee_Type empType, int salary, bool isAmin, byte[] image)
        {
            using (var ctx = new Model1Container())
            {
                Employee stud = new Employee() { First_Name = firstName, Last_Name = lastName, Email = email, FingurePrint = Template, Start_Date = startDate, Is_Active = isActive, Deactivate_Date = deactiveDate, Employee_Type = empType, Salary = salary, Is_Admin = isAmin, Image = image };
                ctx.Employees.Add(stud);
                ctx.SaveChanges();
            }
            return true;
        }

        public void checkIn(Guid empID)
        {
            using (var ctx = new Model1Container())
            {
                Attendance_Transaction att = new Attendance_Transaction() { EmployeeId = empID, Is_Fixed = false, Transaction_Date = DateTime.Now, Transaction_Type = Transaction_Type.Check_In };
                ctx.Attendance_Transaction.Add(att);
                ctx.SaveChanges();
            }
        }

        public void checkOut(Guid empID)
        {
            using (var ctx = new Model1Container())
            {
                Attendance_Transaction att = new Attendance_Transaction() { EmployeeId = empID, Is_Fixed = false, Transaction_Date = DateTime.Now, Transaction_Type = Transaction_Type.Check_Out };
                ctx.Attendance_Transaction.Add(att);
                ctx.SaveChanges();
            }
        }

        public void stepIn(Guid empID)
        {
            using (var ctx = new Model1Container())
            {
                Attendance_Transaction att = new Attendance_Transaction() { EmployeeId = empID, Is_Fixed = false, Transaction_Date = DateTime.Now, Transaction_Type = Transaction_Type.Step_In };
                ctx.Attendance_Transaction.Add(att);
                ctx.SaveChanges();
            }
        }

        public void stepOut(Guid empID)
        {
            using (var ctx = new Model1Container())
            {
                Attendance_Transaction att = new Attendance_Transaction() { EmployeeId = empID, Is_Fixed = false, Transaction_Date = DateTime.Now, Transaction_Type = Transaction_Type.Step_Out };
                ctx.Attendance_Transaction.Add(att);
                ctx.SaveChanges();
            }
        }

        public List<IEmployee> getDeveloperEmployees()
        {
            using (var ctx = new Model1Container())
            {
                List<IEmployee> emps = new List<IEmployee>();
                var tmp = ctx.Employees.Where(c => c.Employee_Type == Employee_Type.Developer && (c.isDeleted == null || c.isDeleted == false)).ToList();
                foreach (var item in tmp)
                {
                    IEmployee emp = new IEmployee(item.Id, item.First_Name, item.Last_Name, item.Email, item.FingurePrint, item.Start_Date, item.Is_Active, item.Deactivate_Date, item.Image, item.Employee_Type, item.Salary, item.Is_Admin, item.isDeleted, item.isSync);
                    emps.Add(emp);
                }
                return emps;
            }
        }

        public List<IEmployee> getTechnical_SupportEmployees()
        {
            using (var ctx = new Model1Container())
            {
                List<IEmployee> emps = new List<IEmployee>();
                var tmp = ctx.Employees.Where(c => c.Employee_Type == Employee_Type.Technical_Support && (c.isDeleted == null || c.isDeleted == false)).ToList();
                foreach (var item in tmp)
                {
                    IEmployee emp = new IEmployee(item.Id, item.First_Name, item.Last_Name, item.Email, item.FingurePrint, item.Start_Date, item.Is_Active, item.Deactivate_Date, item.Image, item.Employee_Type, item.Salary, item.Is_Admin, item.isDeleted, item.isSync);
                    emps.Add(emp);
                }
                return emps;
            }
        }

        public void newAttend(Guid empID, DateTime startDate, DateTime endDate, int startHour, int endHour, Schedule_Type type, string remarks)
        {
            using (var ctx = new Model1Container())
            {
                Monthly_Schedule mched = new Monthly_Schedule() { Start_Date = startDate, End_Date = endDate, Attend_Start_Time = startHour, Attend_End_Time = endHour, EmployeeId = empID, Schedule_Type = type, remarks = remarks };
                ctx.Monthly_Schedule.Add(mched);
                ctx.SaveChanges();
            }
        }

        public void doSpecifiedAction(Guid empID, DateTime date, Transaction_Type type)
        {
            using (var ctx = new Model1Container())
            {
                Attendance_Transaction att = new Attendance_Transaction() { EmployeeId = empID, Is_Fixed = true, Transaction_Date = date, Transaction_Type = type };
                ctx.Attendance_Transaction.Add(att);
                ctx.SaveChanges();
            }
        }

        public IAttendance_Transaction getLastAction(Guid empID)
        {
            using (var ctx = new Model1Container())
            {
                DateTime currenteDate = DateTime.Now.Date.AddDays(-1);
                List<Attendance_Transaction> temp = ctx.Attendance_Transaction
                        .Where(c => c.EmployeeId == empID
                        && c.Transaction_Type != Transaction_Type.Extend
                        && c.Transaction_Date >= currenteDate
                        && (c.isDeleted == null || c.isDeleted == false)).ToList();
                temp.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                Attendance_Transaction at = temp.LastOrDefault();
                if (at != null)
                {
                    IAttendance_Transaction newAtt = new IAttendance_Transaction(at.Id, at.Transaction_Date, at.Transaction_Type, at.Is_Fixed, at.EmployeeId, at.remarks, at.isDeleted, at.isSync);
                    return newAtt;
                }
                return null;
            }
        }

        public void updateEmployeeInformation(Guid empID, string First_Name, string Last_Name, string Email, DateTime Start_Date, bool Is_Active, DateTime Deactivate_Date, byte[] Image, byte[] fingerPrint, Employee_Type Employee_Type, int Salary, bool Is_Admin)
        {
            using (var ctx = new Model1Container())
            {
                var emp = ctx.Employees.Find(empID);
                if (emp != null)
                {
                    if (First_Name != null)
                    {
                        emp.First_Name = First_Name;
                    }
                    if (Last_Name != null)
                    {
                        emp.Last_Name = Last_Name;
                    }
                    if (Email != null)
                    {
                        emp.Email = Email;
                    }
                    if (fingerPrint != null)
                    {
                        emp.FingurePrint = fingerPrint;
                    }

                    emp.Start_Date = Start_Date;
                    emp.Is_Active = Is_Active;
                    emp.Deactivate_Date = Deactivate_Date;
                    if (Image != null)
                    {
                        emp.Image = Image;
                    }
                    emp.Employee_Type = Employee_Type;
                    emp.Salary = Salary;
                    emp.Is_Admin = Is_Admin;
                    emp.isSync = false;
                }
                ctx.SaveChanges();
            }
        }

        public bool[] getExtendOrNot(Guid empID, DateTime start, DateTime end)
        {
            TimeSpan ts = end.Subtract(start);
            bool[] days;
            if (ts.Days > 0)
            {
                days = new bool[ts.Days];
            }
            else
            {
                days = new bool[1];
            }
            using (var ctx = new Model1Container())
            {
                int i = 0;
                for (DateTime date = start; date < end; date = date.AddDays(1))
                {
                    days[i] = ctx.Attendance_Transaction
                    .Where(c => c.EmployeeId == empID && c.Transaction_Type == Transaction_Type.Extend
                    && c.Transaction_Date.Day == date.Day && c.Transaction_Date.Month == date.Month && c.Transaction_Date.Year == date.Year
                    && (c.isDeleted == null || c.isDeleted == false)).Count() > 0;
                    i++;
                }
                return days;
            }
        }

        public void deleteLastAction(Guid empID)
        {
            using (var ctx = new Model1Container())
            {
                DateTime currenteDate = DateTime.Now.Date;
                List<Attendance_Transaction> temp = ctx.Attendance_Transaction.Where(c => c.EmployeeId == empID)
                    .Where(c => c.Transaction_Date >= currenteDate).Where(c => c.isDeleted == null || c.isDeleted != true).ToList();
                temp.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                Attendance_Transaction at = temp.LastOrDefault();
                if (at != null)
                {
                    //ctx.Attendance_Transaction.Remove(at);
                    at.isDeleted = true;
                    at.isSync = false;
                    ctx.SaveChanges();
                }
            }
        }

        public List<IMonthly_Schedule> getDaySechedByIDDate(Guid empID, DateTime start, DateTime end)
        {
            using (var ctx = new Model1Container())
            {
                List<IMonthly_Schedule> sstoreturn = new List<IMonthly_Schedule>();
                var tmp = ctx.Monthly_Schedule.Where(e => e.EmployeeId == empID &&
                                                          (e.isDeleted == null || e.isDeleted == false) &&
                                                          ((e.Start_Date >= start && e.Start_Date <= end) || (e.End_Date >= start && e.End_Date <= end))
                                                          ).ToList();
                foreach (var item in tmp)
                {
                    IMonthly_Schedule tt = new IMonthly_Schedule(item.Id, item.Start_Date, item.End_Date, new TimeSpan(item.Attend_Start_Time, 0, 0), new TimeSpan(item.Attend_End_Time, 0, 0), item.Schedule_Type, item.EmployeeId, item.remarks, item.isDeleted, item.isSync);
                    sstoreturn.Add(tt);
                }
                sstoreturn.Sort((a, b) => a.Start_Date.CompareTo(b.Start_Date));
                return sstoreturn;
            }
        }

        public void deleteSpecifiedAction(Guid actionID)
        {
            using (var ctx = new Model1Container())
            {
                Attendance_Transaction temp = ctx.Attendance_Transaction.Where(c => c.Id == actionID).Where(c => c.isDeleted == null || c.isDeleted != true).First();
                //ctx.Attendance_Transaction.Remove(temp);
                temp.isDeleted = true;
                temp.isSync = false;
                ctx.SaveChanges();
            }
        }

        public void deleteSpecifiedSchedule(Guid scheduleID)
        {
            using (var ctx = new Model1Container())
            {
                Monthly_Schedule temp = ctx.Monthly_Schedule.Where(c => c.Id == scheduleID).First();
                //ctx.Monthly_Schedule.Remove(temp);
                temp.isDeleted = true;
                temp.isSync = false;
                ctx.SaveChanges();
            }
        }

        public int getVacationsThisYear(Guid empID, int year)
        {
            int counter = 0;
            DateTime lastDayOfYear = new DateTime(year + 1, 1, 1).AddDays(1);
            using (var ctx = new Model1Container())
            {
                List<Monthly_Schedule> list = ctx.Monthly_Schedule
                    .Where(c => c.EmployeeId == empID && c.Schedule_Type == Schedule_Type.Vacation
                    && c.Start_Date < lastDayOfYear && (c.isDeleted == null || c.isDeleted != true)).ToList();
                foreach (var item in list)
                {
                    for (DateTime day = item.Start_Date; day <= item.End_Date; day = day.AddDays(1))
                    {
                        counter++;
                    }
                }
            }
            return counter;
        }

        public TimeSpan? getLeavesThisYear(Guid empID, int year)
        {
            TimeSpan? leaveHours = new TimeSpan();
            using (var ctx = new Model1Container())
            {
                List<Monthly_Schedule> list = ctx.Monthly_Schedule
                    .Where(c => c.EmployeeId == empID
                    && c.Schedule_Type == Schedule_Type.leave
                    && c.Start_Date.Year == DateTime.Now.Year
                    && (c.isDeleted == null || c.isDeleted != true)).ToList();
                foreach (var item in list)
                {
                    leaveHours += new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, item.Attend_End_Time, 0, 0) - new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, item.Attend_Start_Time, 0, 0);
                }
            }
            return leaveHours;
        }

        public List<IHolidays> getHolidays()
        {
            using (var ctx = new Model1Container())
            {
                List<IHolidays> holidays = new List<IHolidays>();
                var tmp = ctx.Holidays.Where(c => (c.isDeleted == null || c.isDeleted == false)).ToList();
                foreach (var item in tmp)
                {
                    IHolidays holid = new IHolidays(item.id, item.date, item.remarks, item.isDeleted, item.isSync);
                    holidays.Add(holid);
                }
                return holidays;
            }
        }

        public void deleteHoliday(Guid holdayID)
        {
            using (var ctx = new Model1Container())
            {
                Holiday temp = ctx.Holidays.Where(c => c.id == holdayID).Where(c => c.isDeleted == null || c.isDeleted != true).First();
                //ctx.Holidays.Remove(temp);
                temp.isDeleted = true;
                temp.isSync = false;
                ctx.SaveChanges();
            }
        }

        public void addHoliday(DateTime date, string description)
        {
            using (var ctx = new Model1Container())
            {
                Holiday att = new Holiday() { id = Guid.NewGuid(), date = date, remarks = description };
                ctx.Holidays.Add(att);
                ctx.SaveChanges();
            }
        }

        public bool[] isDayHoliday(DateTime start, DateTime end)
        {
            TimeSpan ts = end.Subtract(start);
            bool[] days = new bool[ts.Days];
            using (var ctx = new Model1Container())
            {
                int i = 0;
                for (DateTime date = start; date < end; date = date.AddDays(1))
                {
                    days[i] = ctx.Holidays.Where(c => c.date.Month == date.Month).Where(c => c.date.Day == date.Day).Where(c => c.isDeleted == null || c.isDeleted == false).Count() > 0;
                    i++;
                }
                return days;
            }
        }

        public int getFixedRowsCount(Guid empID, DateTime startDate, DateTime endDate)
        {
            using (var ctx = new Model1Container())
            {
                return ctx.Attendance_Transaction
                    .Where(c => c.EmployeeId == empID
                    && c.Transaction_Date >= startDate && c.Transaction_Date <= endDate
                    && c.Is_Fixed == true && (c.isDeleted == null || c.isDeleted == false)).Count();
            }
        }

        public int getDeletedActionsCount(Guid empID, DateTime startDate, DateTime endDate)
        {
            using (var ctx = new Model1Container())
            {
                return ctx.Attendance_Transaction
                    .Where(c => c.EmployeeId == empID
                    && c.Transaction_Date >= startDate && c.Transaction_Date <= endDate
                    && c.isDeleted == true).Count();
            }
        }

        public List<IEmployee> getUnSyncEmployees()
        {
            using (var ctx = new Model1Container())
            {
                List<IEmployee> emps = new List<IEmployee>();
                var tmp = ctx.Employees.Where(c => c.isSync == null || c.isSync == false).ToList();
                foreach (var item in tmp)
                {
                    IEmployee emp = new IEmployee(item.Id, item.First_Name, item.Last_Name, item.Email, item.FingurePrint, item.Start_Date, item.Is_Active, item.Deactivate_Date, item.Image, item.Employee_Type, item.Salary, item.Is_Admin, item.isDeleted, item.isSync);
                    emps.Add(emp);
                }
                return emps;
            }
        }

        public List<IAttendance_Transaction> getUnSyncAttendance_Trans()
        {
            using (var ctx = new Model1Container())
            {
                List<IAttendance_Transaction> trans = new List<IAttendance_Transaction>();
                var tmp = ctx.Attendance_Transaction.Where(c => c.isSync == null || c.isSync == false).ToList();
                foreach (var item in tmp)
                {
                    IAttendance_Transaction emp = new IAttendance_Transaction(item.Id, item.Transaction_Date, item.Transaction_Type, item.Is_Fixed, item.EmployeeId, item.remarks, item.isDeleted, item.isSync);
                    trans.Add(emp);
                }
                return trans;
            }
        }

        public List<IMonthly_Schedule> getUnSyncMonthly_Sched()
        {
            using (var ctx = new Model1Container())
            {
                List<IMonthly_Schedule> sched = new List<IMonthly_Schedule>();
                var tmp = ctx.Monthly_Schedule.Where(c => c.isSync == null || c.isSync == false).ToList();
                foreach (var item in tmp)
                {
                    IMonthly_Schedule emp = new IMonthly_Schedule(item.Id, item.Start_Date, item.End_Date, new TimeSpan(item.Attend_Start_Time, 0, 0), new TimeSpan(item.Attend_End_Time, 0, 0), item.Schedule_Type, item.EmployeeId, item.remarks, item.isDeleted, item.isSync);
                    sched.Add(emp);
                }
                return sched;
            }
        }

        public List<IHolidays> getUnSyncHolidays()
        {
            using (var ctx = new Model1Container())
            {
                List<IHolidays> holid = new List<IHolidays>();
                var tmp = ctx.Holidays.Where(c => c.isSync == null || c.isSync == false).ToList();
                foreach (var item in tmp)
                {
                    IHolidays emp = new IHolidays(item.id, item.date, item.remarks, item.isDeleted, item.isSync);
                    holid.Add(emp);
                }
                return holid;
            }
        }

        public void syncEmployees(List<IEmployee> EmployeeToSync)
        {
            using (var ctx = new Model1Container())
            {
                foreach (var item in EmployeeToSync)
                {
                    var emp = ctx.Employees.Find(item.Id);
                    emp.isSync = true;
                }
                ctx.SaveChanges();
            }
        }

        public void syncAttendance_Trans(List<IAttendance_Transaction> Attendance_TransactionToSync)
        {
            using (var ctx = new Model1Container())
            {
                foreach (var item in Attendance_TransactionToSync)
                {
                    var att = ctx.Attendance_Transaction.Find(item.Id);
                    att.isSync = true;
                }
                ctx.SaveChanges();
            }
        }

        public void syncMonthly_Sched(List<IMonthly_Schedule> Monthly_SchedToSync)
        {
            using (var ctx = new Model1Container())
            {
                foreach (var item in Monthly_SchedToSync)
                {
                    var month = ctx.Monthly_Schedule.Find(item.Id);
                    month.isSync = true;
                }
                ctx.SaveChanges();
            }
        }

        public void syncHolidays(List<IHolidays> HolidaysToSync)
        {
            using (var ctx = new Model1Container())
            {
                foreach (var item in HolidaysToSync)
                {
                    var holid = ctx.Holidays.Find(item.Id);
                    holid.isSync = true;
                }
                ctx.SaveChanges();
            }
        }

        public List<IAttendance_Transaction> getAttendTransByIDDate(Guid empID, DateTime start, DateTime end)
        {
            using (var ctx = new Model1Container())
            {
                List<IAttendance_Transaction> sstoreturn = new List<IAttendance_Transaction>();
                var tmp = ctx.Attendance_Transaction.Where(c => c.EmployeeId == empID &&
                    (c.Transaction_Date >= start && c.Transaction_Date <= end)
                    && c.Transaction_Type != Transaction_Type.Extend && (c.isDeleted == null || c.isDeleted == false)).ToList();
                foreach (var item in tmp)
                {
                    IAttendance_Transaction tt = new IAttendance_Transaction(item.Id, item.Transaction_Date, item.Transaction_Type, item.Is_Fixed, item.EmployeeId, item.remarks, item.isDeleted, item.isSync);
                    sstoreturn.Add(tt);
                }
                sstoreturn.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                return sstoreturn;
            }
        }


        public void HideEmployee(Guid empID)
        {
            using (var ctx = new Model1Container())
            {
                var emp = ctx.Employees.Find(empID);
                if (emp != null)
                {
                    emp.isDeleted = true;
                    emp.isSync = false;
                }
                ctx.SaveChanges();
            }
        }
    }
}
