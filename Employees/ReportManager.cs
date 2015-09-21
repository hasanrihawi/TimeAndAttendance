using Employees.ServiceReference1;
using Employees.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Employees
{
    public class ReportManager
    {
        public static List<ReportItem> report = new List<ReportItem>();

        public int duration(DateTime startdate, DateTime enddate)
        {
            TimeSpan ts = enddate.Subtract(startdate);
            int days = ts.Days;
            return days;
        }

        public static List<ReportItem> getSelectedEmployeeReport(IEmployee selected, DateTime startDate, DateTime endDate)
        {
            endDate = endDate.AddHours(24);
            #region Defintions
            FinalReport.mondatoryHours = new TimeSpan();
            FinalReport.attendedHours = new TimeSpan();
            FinalReport.totalDelayshours = new TimeSpan();
            FinalReport.totalOverTimeshours = new TimeSpan();
            FinalReport.totalCuthours = new TimeSpan();
            FinalReport.Balancehours = new TimeSpan();
            FinalReport.numberOfFiexedRows = 0;
            FinalReport.workDays = 0;
            FinalReport.attendedDays = 0;
            FinalReport.holidayDays = 0;
            FinalReport.vacationDays = 0;
            FinalReport.weekendDays = 0;
            FinalReport.leavesHours = new TimeSpan();
            #endregion
            try
            {
                report = new List<ReportItem>();
                if (selected != null)
                {
                    Service1Client empService = new Service1Client();
                    List<IAttendance_Transaction> rangeTrans = empService.getAttendTransByIDDate(selected.Id, startDate, endDate).ToList();
                    List<IMonthly_Schedule> rangeSchedules = empService.getDaySechedByIDDate(selected.Id, startDate, endDate).ToList();
                    bool[] holidays = empService.isDayHoliday(startDate, endDate);
                    bool[] extends = empService.getExtendOrNot(selected.Id, startDate, endDate);
                    empService.Close();
                    int i = 0;
                    for (DateTime date = startDate; date.Date < endDate.Date; date = date.AddDays(1))
                    {
                        #region defintions
                        ReportItem reportItem = new ReportItem();
                        reportItem.transResult = TransactionsResult.Ok;
                        reportItem.type = Schedule_Type.holiday;
                        reportItem.day = date.Day;
                        reportItem.date = date;
                        reportItem.dayAsString = string.Format("{0} {1} {2}", date.DayOfWeek.ToString(), Environment.NewLine, date.ToString("dd/MM/yyyy"));
                        TimeSpan workedHours = new TimeSpan();
                        TimeSpan breakHours = new TimeSpan();
                        IAttendance_Transaction checkedIn;
                        IAttendance_Transaction checkedOut;
                        IAttendance_Transaction stepIn = new IAttendance_Transaction();
                        IAttendance_Transaction stepOut = new IAttendance_Transaction();
                        IAttendance_Transaction lastItem = new IAttendance_Transaction();
                        #endregion
                        #region calculate Work and Break Hours
                        #region get the first checkIn in current day
                        List<IAttendance_Transaction> trans = rangeTrans.Where(c => c.Transaction_Date.Year == date.Year && c.Transaction_Date.Month == date.Month && c.Transaction_Date.Day == date.Day).ToList();
                        trans.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                        List<IAttendance_Transaction> temp = trans.Where(s => s.Transaction_Type == Transaction_Type.Check_In).ToList();
                        temp.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                        checkedIn = temp.FirstOrDefault();
                        lastItem = checkedIn;
                        #endregion
                        if (checkedIn != null)
                        {
                            reportItem.actual_attend = checkedIn.Transaction_Date;
                            #region if today transactions not completed, trying to complete it from next days actions
                            if (trans.LastOrDefault().Transaction_Type != Transaction_Type.Check_Out)
                            {
                                DateTime nextDate = date.AddDays(1);
                                //nextDate = nextDate.AddDays(1);
                                List<IAttendance_Transaction> nextDayTrans = rangeTrans.Where(c => c.Transaction_Date.Year == nextDate.Year && c.Transaction_Date.Month == nextDate.Month && c.Transaction_Date.Day == nextDate.Day).ToList();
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
                                        reportItem.transResult = TransactionsResult.ActionsError;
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
                                        reportItem.transResult = TransactionsResult.ActionsError;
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
                                        reportItem.transResult = TransactionsResult.ActionsError;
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
                                        reportItem.transResult = TransactionsResult.ActionsError;
                                    }
                                }
                                #endregion
                            }
                            #region decide the final state for this day

                            if (lastItem != null && (lastItem.Transaction_Type != Transaction_Type.Check_Out) && reportItem.transResult != TransactionsResult.ActionsError)
                            {
                                reportItem.transResult = TransactionsResult.Incomplete;
                            }

                            #endregion
                            if (lastItem != null && (lastItem.Transaction_Type == Transaction_Type.Check_Out))
                            {
                                reportItem.actual_leave = lastItem.Transaction_Date;
                            }
                            else
                            {
                                reportItem.actual_leave = null;
                            }
                            reportItem.attendance_hours = workedHours;
                            reportItem.break_hours = breakHours;
                            #endregion
                        }
                        else
                        {
                            reportItem.actual_attend = null;
                            reportItem.actual_leave = null;
                            reportItem.attendance_hours = null;
                            reportItem.break_hours = null;
                        }

                        #endregion
                        #region calculate Schedule time on that day, get the day type with make priority with holiday has the max priority and so can overrite any other types
                        List<IMonthly_Schedule> schedulesByDay = rangeSchedules.Where(c => (date >= c.Start_Date && date <= c.End_Date)).ToList();
                        IMonthly_Schedule todayType;
                        bool holid = holidays[i];
                        IMonthly_Schedule holiday = null;
                        if (holid == true)
                        {
                            holiday = new IMonthly_Schedule();
                            holiday.Start_Date = date;
                            holiday.End_Date = date;
                        }
                        IMonthly_Schedule weekend = schedulesByDay.Where(c => c.Type == Schedule_Type.Weekend).ToList().LastOrDefault();
                        IMonthly_Schedule vacation = schedulesByDay.Where(c => c.Type == Schedule_Type.Vacation).ToList().LastOrDefault();
                        List<IMonthly_Schedule> leave = schedulesByDay.Where(c => c.Type == Schedule_Type.leave).ToList();
                        IMonthly_Schedule attendance = schedulesByDay.Where(c => c.Type == Schedule_Type.Attendance).ToList().LastOrDefault();
                        if (holiday != null)
                        {
                            todayType = holiday;
                            reportItem.start_time = null;
                            reportItem.end_time = null;
                            reportItem.mondatory_hours = null;
                            reportItem.type = Schedule_Type.holiday;
                        }
                        else if (weekend != null)
                        {
                            todayType = weekend;
                            reportItem.start_time = null;
                            reportItem.end_time = null;
                            reportItem.mondatory_hours = null;
                            reportItem.type = Schedule_Type.Weekend;
                        }
                        else if (vacation != null)
                        {
                            todayType = vacation;
                            reportItem.start_time = null;
                            reportItem.end_time = null;
                            reportItem.mondatory_hours = null;
                            reportItem.type = Schedule_Type.Vacation;
                        }
                        else if (attendance != null)
                        {
                            todayType = attendance;
                            reportItem.start_time = date.Add(attendance.Attend_Start_Time.Value);
                            if (attendance.Attend_Start_Time.Value.Hours >= 12 && attendance.Attend_End_Time.Value.Hours <= 12)
                            {
                                reportItem.end_time = date.AddDays(1).Add(attendance.Attend_End_Time.Value);
                            }
                            else
                            {
                                reportItem.end_time = date.Add(attendance.Attend_End_Time.Value);
                            }
                            // if its full day attendance, there must be one hour as break
                            if (reportItem.end_time - reportItem.start_time > new TimeSpan(6, 0, 0))
                            {
                                TimeSpan? s = reportItem.end_time - reportItem.start_time - new TimeSpan(1, 0, 0);
                                reportItem.mondatory_hours = s.Value;
                            }
                            else
                            {
                                TimeSpan? s = reportItem.end_time - reportItem.start_time;
                                reportItem.mondatory_hours = s.Value;
                            }
                            reportItem.type = Schedule_Type.Attendance;
                        }


                        if (leave != null)
                        {
                            reportItem.leave_hours = new TimeSpan();
                            foreach (var item in leave)
                            {
                                if (item.Attend_End_Time.Value.Hours == 12)
                                {

                                }
                                else if (item.Attend_Start_Time.Value.Hours <= 12 && item.Attend_End_Time.Value.Hours >= 13)
                                {
                                    reportItem.mondatory_hours += new TimeSpan(1, 0, 0);
                                }

                                TimeSpan? s = item.Attend_End_Time - item.Attend_Start_Time;
                                reportItem.leave_hours += s.Value;
                            }
                        }

                        #endregion
                        #region Calculate schedStart, schedEnd, Delay, overTime, cutTime
                        if (reportItem.actual_attend != null && reportItem.start_time != null)
                        {
                            reportItem.cutTime = new TimeSpan();
                            reportItem.Delay = new TimeSpan();
                            reportItem.overTime = new TimeSpan();
                            DateTime schedStart = new DateTime(reportItem.actual_attend.Value.Year, reportItem.actual_attend.Value.Month, reportItem.actual_attend.Value.Day,
                            reportItem.start_time.Value.Hour, reportItem.start_time.Value.Minute, 0);
                            if (reportItem.actual_attend > schedStart)
                            {
                                reportItem.Delay = reportItem.actual_attend - schedStart;
                            }
                            else
                            {
                                reportItem.overTime = schedStart - reportItem.actual_attend;
                            }
                        }

                        if (reportItem.actual_leave != null && reportItem.end_time != null)
                        {
                            DateTime schedEnd = new DateTime(reportItem.actual_leave.Value.Year, reportItem.actual_leave.Value.Month, reportItem.actual_leave.Value.Day,
                             reportItem.end_time.Value.Hour, reportItem.end_time.Value.Minute, 0);
                            if (reportItem.actual_leave > schedEnd)
                            {
                                reportItem.overTime += reportItem.actual_leave - schedEnd;
                            }
                            else
                            {
                                reportItem.cutTime = schedEnd - reportItem.actual_leave;
                            }
                        }
                        #endregion
                        #region if there is a partial leave it must be subtracted from mondatory_hours and cutTime

                        if (reportItem.mondatory_hours != null && reportItem.leave_hours != null)
                        {
                            reportItem.mondatory_hours = reportItem.mondatory_hours.Value - reportItem.leave_hours.Value;
                            foreach (var item in leave)
                            {
                                if (item.Attend_Start_Time.Value.Hours == reportItem.start_time.Value.Hour)
                                {
                                    reportItem.Delay -= reportItem.leave_hours.Value;
                                    if (item.Attend_End_Time.Value.Hours == 12)
                                    {
                                        reportItem.Delay -= new TimeSpan(1, 0, 0);
                                    }
                                    if (reportItem.Delay.Value.Ticks < 0)
                                    {
                                        reportItem.overTime = reportItem.overTime + reportItem.Delay.Value.Negate();
                                        reportItem.Delay = new TimeSpan();
                                    }
                                }
                                else if (item.Attend_End_Time.Value.Hours == reportItem.end_time.Value.Hour)
                                {
                                    reportItem.cutTime -= (item.Attend_End_Time.Value - item.Attend_Start_Time.Value);
                                    if (reportItem.cutTime.Value.Ticks < 0)
                                    {
                                        reportItem.overTime = reportItem.overTime + reportItem.cutTime.Value.Negate();
                                        reportItem.cutTime = new TimeSpan();
                                    }
                                }
                            }
                        }
                        #endregion
                        #region Calculate the balance time and if its value very big reset it to zero

                        reportItem.balanceTime = reportItem.overTime - reportItem.Delay - reportItem.cutTime;
                        if (reportItem.cutTime != null && reportItem.Delay != null && reportItem.overTime != null && reportItem.balanceTime != null && Math.Abs(reportItem.balanceTime.Value.TotalHours) > 4)
                        {
                            reportItem.cutTime = new TimeSpan(0, 0, 0);
                            reportItem.Delay = new TimeSpan(0, 0, 0);
                            reportItem.overTime = reportItem.attendance_hours - reportItem.attendance_hours;
                            reportItem.balanceTime = new TimeSpan(0, 0, 0);
                        }
                        #endregion
                        #region is extended, final transResult
                        if (extends[i])
                        {
                            reportItem.extended = IsExtended.Yes;
                        }
                        else
                        {
                            reportItem.extended = IsExtended.No;
                        }
                        if (reportItem.attendance_hours != null)
                        {
                            if (reportItem.attendance_hours.Value > new TimeSpan(12, 0, 0) && reportItem.extended != IsExtended.Yes && reportItem.transResult != TransactionsResult.ActionsError)
                            {
                                reportItem.transResult = TransactionsResult.TimeError;
                            }
                        }
                        #endregion
                        report.Add(reportItem);
                        i++;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("ReportManager_getSelectedEmployeeReport", ex);
            }
            return report;
        }

        public static void getFinalReport(IEmployee selected, DateTime startDate, DateTime endDate)
        {
            #region defintions
            FinalReport.mondatoryHours = new TimeSpan();
            FinalReport.attendedHours = new TimeSpan();
            FinalReport.totalDelayshours = new TimeSpan();
            FinalReport.totalOverTimeshours = new TimeSpan();
            FinalReport.totalCuthours = new TimeSpan();
            FinalReport.Balancehours = new TimeSpan();
            FinalReport.numberOfFiexedRows = 0;
            FinalReport.numberOfDeletedRows = 0;
            FinalReport.workDays = 0;
            FinalReport.attendedDays = 0;
            FinalReport.holidayDays = 0;
            FinalReport.vacationDays = 0;
            FinalReport.weekendDays = 0;
            FinalReport.leavesHours = new TimeSpan();
            #endregion
            #region Calculations
            try
            {
                foreach (var item in report)
                {
                    if (item.attendance_hours != null)
                    {
                        FinalReport.attendedHours += item.attendance_hours.Value;
                        FinalReport.attendedDays += 1;
                    }
                    if (item.Delay != null)
                    {
                        FinalReport.totalDelayshours += item.Delay.Value;
                    }
                    if (item.overTime != null)
                    {
                        FinalReport.totalOverTimeshours += item.overTime.Value;
                    }
                    if (item.cutTime != null)
                    {
                        FinalReport.totalCuthours += item.cutTime.Value;
                    }
                    if (item.balanceTime != null)
                    {
                        FinalReport.Balancehours += item.balanceTime.Value;
                    }
                    if (item.type == Schedule_Type.Attendance)
                    {
                        FinalReport.workDays += 1;
                        FinalReport.mondatoryHours += item.mondatory_hours.Value;
                    }
                    else if (item.type == Schedule_Type.holiday)
                    {
                        FinalReport.holidayDays += 1;
                    }
                    else if (item.type == Schedule_Type.Weekend)
                    {
                        FinalReport.weekendDays += 1;
                    }
                }
                Service1Client empService = new Service1Client();
                FinalReport.vacationDays = empService.getVacationsThisYear(selected.Id, DateTime.Now.Year);
                FinalReport.leavesHours = empService.getLeavesThisYear(selected.Id, startDate.Year);
                FinalReport.numberOfFiexedRows = empService.getFixedRowsCount(selected.Id, startDate, endDate);
                FinalReport.numberOfDeletedRows = empService.getDeletedActionsCount(selected.Id, startDate, endDate);
                empService.Close();
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("ReportManager_getFinalReport", ex);
            }
            #endregion
        }

        static string ToHMString(TimeSpan timespan)
        {
            if (timespan.Ticks < 0) return "-" + ToHMString(timespan.Negate());
            if (timespan.TotalHours >= 1)
            {
                return timespan.TotalHours.ToString("#0") + " Hours " + timespan.Minutes.ToString("00") + " minutes ";
            }
            else
            {
                return timespan.Minutes.ToString("00") + " minutes ";
            }
        }

        public static StringBuilder htmlMessageBody(IEmployee selected, DateTime startDate, DateTime endDate)
        {
            StringBuilder strB = new StringBuilder();
            if (selected != null)
            {
                strB.AppendLine(finalReportAsHTML(selected, startDate, endDate).ToString());
                #region Details report
                strB.AppendLine("<table border= '0' align= 'center' cellpadding= '5' cellspacing= '0' style= 'border-collapse:collapse;table-layout: fixed;background-color:#44557E;border:5px solid #5A698D;color:black;font-family:arial,helvetica,sans-serif;text-align:center;'>");
                strB.AppendLine("<tbody>");
                //strB.AppendLine("<tr>");
                //strB.AppendLine("<td colspan='13' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + string.Format("{0} {1}", ((IEmployee)emplist.SelectedItem).First_Name, ((IEmployee)emplist.SelectedItem).Last_Name) + " monthly report until " + DateTime.Now.ToLongDateString() + "</td>");
                //strB.AppendLine("</tr>");

                //cteate table header
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Date" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Type" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Schedule In" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "In Time" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Schedule Out" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Out Time" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Late" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Over Time" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Early Out" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Balance Time" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Regular Hrs" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Work Hrs" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Breaks" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Is Extend" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "leave" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "State" + "</td>");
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
                    if (item.actual_attend.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.actual_attend.Value.ToString("hh:mm tt") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.actual_attend + "</td>");
                    }
                    if (item.end_time.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.end_time.Value.ToString("hh:mm tt") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.end_time + "</td>");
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
                    if (item.overTime.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.overTime.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.overTime + "</td>");
                    }
                    if (item.cutTime.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.cutTime.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.cutTime + "</td>");
                    }
                    if (item.balanceTime.HasValue)
                    {
                        string ss = string.Empty;
                        if (item.balanceTime.Value.Ticks < 0)
                            ss += "-";
                        ss += Math.Abs(item.balanceTime.Value.Hours).ToString("#0") + ":" + Math.Abs(item.balanceTime.Value.Minutes).ToString("00");
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + ss + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.balanceTime + "</td>");
                    }



                    if (item.mondatory_hours.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.mondatory_hours.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.mondatory_hours + "</td>");
                    }
                    if (item.attendance_hours.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.attendance_hours.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.attendance_hours + "</td>");
                    }
                    if (item.break_hours.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.break_hours.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.break_hours + "</td>");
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
                #endregion
            }
            return strB;
        }

        public static StringBuilder finalReportAsHTML(IEmployee selected, DateTime startDate, DateTime endDate)
        {
            StringBuilder strB = new StringBuilder();
            if (selected != null)
            {
                #region final report
                getFinalReport(selected, startDate, endDate);
                //create html & table
                strB.AppendLine("<html><body><center>");

                strB.AppendLine("<table width='800' border= '0' align= 'center' cellpadding= '5' cellspacing= '0' style= 'border-collapse:collapse;table-layout: fixed;background-color:#44557E;border:5px solid #5A698D;color:black;font-family:arial,helvetica,sans-serif;text-align:center;'>");
                strB.AppendLine("<tbody>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + string.Format("{0} {1}", selected.First_Name, selected.Last_Name) + " Report " + "</td>");
                //+ string.Format("{0} {1}", startDate.ToString("MMMM"), startDate.Year) 
                strB.AppendLine("</tr>");

                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "</td>");
                strB.AppendLine("</tr>");

                #region Month days
                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + "Days Details" + "</td>");
                strB.AppendLine("</tr>");
                //create table body
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Regular Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + FinalReport.workDays + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Work Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + FinalReport.attendedDays + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Weekend Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + FinalReport.weekendDays + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Holiday Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + FinalReport.holidayDays + "</td>");
                strB.AppendLine("</tr>");

                #endregion

                #region Month Hours
                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + "Hours Details" + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Mandatory Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + ToHMString(FinalReport.mondatoryHours) + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Attended Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + ToHMString(FinalReport.attendedHours) + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Total Delays Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + ToHMString(FinalReport.totalDelayshours) + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Total Cut Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + ToHMString(FinalReport.totalCuthours) + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Total Over Time Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + ToHMString(FinalReport.totalOverTimeshours) + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Total Balance Time Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + ToHMString(FinalReport.Balancehours) + "</td>");
                strB.AppendLine("</tr>");

                #endregion

                #region Actions
                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + "Daily Actions Details" + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Number of fixed actions" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + FinalReport.numberOfFiexedRows + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Number of deleted actions" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + FinalReport.numberOfDeletedRows + "</td>");
                strB.AppendLine("</tr>");
                #endregion

                #region year
                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + "This Year" + "</td>");
                strB.AppendLine("</tr>");

                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Vacation Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + FinalReport.vacationDays + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Leave Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + (int)FinalReport.leavesHours.Value.TotalHours + " Hours" + "</td>");
                strB.AppendLine("</tr>");
                #endregion
                strB.AppendLine("</tbody>");
                ////table footer & end of html file
                strB.AppendLine("</table></center></body></html>");
                #endregion
            }
            return strB;
        }

        public static StringBuilder LateListMessageBody(List<LatePersonItem> LateList)
        {
            StringBuilder strB = new StringBuilder();
            //create html & table
            strB.AppendLine("<html><body><center><" +
                            "table border='0' align='center' cellpadding='5' cellspacing='0' style='border-collapse:collapse;background-color:#44557E;border:5px solid #5A698D;color:black;font-family:arial,helvetica,sans-serif;text-align:center;'>");
            strB.AppendLine("<tbody>");
            strB.AppendLine("<tr>");
            strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + DateTime.Now.ToLongDateString() + ", Late List" + "</td>");
            strB.AppendLine("</tr>");
            try
            {
                //create table body
                strB.AppendLine("<tr>");
                //var rows = GetDataGridRows(dg);
                foreach (var item in LateList)
                {
                    strB.AppendLine("<tr>");
                    strB.AppendLine("<td style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + item.EmployeeName + "</td>");
                    strB.AppendLine("<td width='25%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + string.Format("{0:D2}:{1:D2}", item.Delay.Hours, item.Delay.Minutes) + "</td>");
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

        public static StringBuilder fullReportMessageBody(IEmployee selected, DateTime startDate, DateTime endDate)
        {
            StringBuilder strB = new StringBuilder();
            if (selected != null)
            {
                strB.AppendLine(finalReportAsHTML(selected, startDate, endDate).ToString());
                #region Details report
                strB.AppendLine("<table border= '0' align= 'center' cellpadding= '5' cellspacing= '0' style= 'border-collapse:collapse;table-layout: fixed;background-color:#44557E;border:5px solid #5A698D;color:black;font-family:arial,helvetica,sans-serif;text-align:center;'>");
                strB.AppendLine("<tbody>");
                //strB.AppendLine("<tr>");
                //strB.AppendLine("<td colspan='13' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + string.Format("{0} {1}", ((IEmployee)emplist.SelectedItem).First_Name, ((IEmployee)emplist.SelectedItem).Last_Name) + " monthly report until " + DateTime.Now.ToLongDateString() + "</td>");
                //strB.AppendLine("</tr>");

                //cteate table header
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Day" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Type" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Schedule Start" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Actual Start" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Schedule End" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Actual End" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Delay" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Over Time" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Cut Time" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Balance Time" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Schedule Attendance" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Actual Attendance" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Breaks" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Is Extended" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Partial leave" + "</td>");
                strB.AppendLine("<td width='(100 / 16)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "State" + "</td>");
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
                    if (item.actual_attend.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.actual_attend.Value.ToString("hh:mm tt") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.actual_attend + "</td>");
                    }
                    if (item.end_time.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.end_time.Value.ToString("hh:mm tt") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.end_time + "</td>");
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
                    if (item.overTime.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.overTime.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.overTime + "</td>");
                    }
                    if (item.cutTime.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.cutTime.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.cutTime + "</td>");
                    }
                    if (item.balanceTime.HasValue)
                    {
                        string ss = string.Empty;
                        if (item.balanceTime.Value.Ticks < 0)
                            ss += "-";
                        ss += Math.Abs(item.balanceTime.Value.Hours).ToString("#0") + ":" + Math.Abs(item.balanceTime.Value.Minutes).ToString("00");
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + ss + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.balanceTime + "</td>");
                    }



                    if (item.mondatory_hours.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.mondatory_hours.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.mondatory_hours + "</td>");
                    }
                    if (item.attendance_hours.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.attendance_hours.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.attendance_hours + "</td>");
                    }
                    if (item.break_hours.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.break_hours.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.break_hours + "</td>");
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
                #endregion
            }
            return strB;
        }
    }
}
