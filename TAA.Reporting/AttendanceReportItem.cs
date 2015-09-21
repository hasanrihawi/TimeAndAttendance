using EmployeeServiceClient.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TAA.Reporting
{
    public class ReportItem
    {
        public ReportItem()
        {

        }
        public int day { get; set; }
        public DateTime date { get; set; }
        public string dayAsString { get; set; }
        public Schedule_Type type { get; set; }
        public Nullable<DateTime> start_time { get; set; }
        public Nullable<DateTime> end_time { get; set; }
        public Nullable<DateTime> actual_attend { get; set; }
        public Nullable<DateTime> actual_leave { get; set; }
        public TransactionsResult transResult { get; set; }
        public Nullable<TimeSpan> Delay { get; set; }
        public Nullable<TimeSpan> overTime { get; set; }
        public Nullable<TimeSpan> cutTime { get; set; }
        public Nullable<TimeSpan> balanceTime { get; set; }
        public string balanceTimeString
        {
            get
            {
                if (balanceTime!=null)
                {
                    return ToHMString(balanceTime.Value);
                }
                else
                {
                    return string.Empty;
                }
            }
        }
        public Nullable<TimeSpan> mondatory_hours { get; set; }
        public Nullable<TimeSpan> attendance_hours { get; set; }
        public IsExtended extended { get; set; }
        public Nullable<TimeSpan> break_hours { get; set; }
        public Nullable<TimeSpan> leave_hours { get; set; }
        static string ToHMString(TimeSpan timespan)
        {
            if (timespan.Ticks < 0) return "-" + ToHMString(timespan.Negate());

            return timespan.Hours.ToString("#0") + ":" + timespan.Minutes.ToString("00");
        }
    }
    public class FinalReport
    {
        public TimeSpan mondatoryHours { get; set; }
        public TimeSpan attendedHours { get; set; }
        public TimeSpan totalDelayshours { get; set; }
        public TimeSpan totalOverTimeshours { get; set; }
        public TimeSpan totalCuthours { get; set; }
        public TimeSpan Balancehours { get; set; }
        public int numberOfFiexedRows { get; set; }
        public int numberOfDeletedRows { get; set; }
        public int workDays { get; set; }
        public int attendedDays { get; set; }
        public int holidayDays { get; set; }
        public int vacationDays { get; set; }
        public int weekendDays { get; set; }
        public TimeSpan? leavesHours = new TimeSpan();
    }

    public enum IsExtended : int
    {
        No = 1,
        Yes = 2
    }

    public enum TransactionsResult : int
    {
        Ok = 1,
        Incomplete = 2,
        ActionsError = 3,
        TimeError = 4
    }
}
