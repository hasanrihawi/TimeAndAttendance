using Employees.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
//using System.Windows.Media.Imaging;

namespace Employees
{
    public class FingerprintCapturer : DPFP.Capture.EventHandler
    {
        private static DPFP.Processing.Enrollment enroller;
        private static FingerprintCapturer instance;
        private static DPFP.Capture.Capture capturer;
        private static DPFP.Verification.Verification Verificator;
        private static DPFP.Sample sample;
        private static bool vertfied;
        private static IEmployee employee;
        private static bool connectionError = false;

        #region final report items
        public static TimeSpan mondatoryHours = new TimeSpan();
        public static TimeSpan attendedHours = new TimeSpan();
        public static TimeSpan delayshours = new TimeSpan();
        public static int numberOfFiexedRows = 0;
        public static int workDays = 0;
        public static int attendedDays = 0;
        public static int holidayDays = 0;
        public static int vacationDays = 0;
        public static int weekendDays = 0;
        public static TimeSpan? leavesHours = new TimeSpan();
        #endregion
        public static List<ReportItem> report = new List<ReportItem>();

        public static IEmployee CurrEmployee
        {
            get
            {
                return employee;
            }
        }
        public static bool ConnectionError
        {
            set
            {
                connectionError = value;
            }
            get
            {
                return connectionError;
            }
        }
        public static bool Vertified
        {
            set
            {
                vertfied = value;
            }
            get
            {
                return vertfied;
            }
        }
        public static FingerprintCapturer Instance
        {
            get
            {
                if (instance == null)
                    instance = new FingerprintCapturer();
                return instance;
            }
        }
        public static DPFP.Processing.Enrollment Enroller
        {
            set
            {
                enroller = value;
            }
            get
            {
                return enroller;
            }
        }
        public static DPFP.Capture.Capture Capturer
        {
            set
            {
                capturer = value;
            }
            get
            {
                return capturer;
            }
        }
        public static DPFP.Sample Sample
        {
            set
            {
                sample = value;
            }
            get
            {
                return sample;
            }
        }

        public event EventHandler<FingerSannedEventArgs> FingerprintScanned;

        private FingerprintCapturer()
        {
            capturer = new DPFP.Capture.Capture();
            enroller = new DPFP.Processing.Enrollment();
            // Create an enrollment.
            capturer.EventHandler = this;
            capturer.StartCapture();
            //FingerprintCapturer.Instance.FingerprintScanned += new EventHandler<FingerSannedEventArgs>(Instance_FingerprintScanned);
        }

        public void Initialize()
        {
            
        }

        private void Instance_FingerprintScanned(object sender, FingerSannedEventArgs e)
        {
            //throw new NotImplementedException();
        }
        protected static System.Drawing.Bitmap ConvertSampleToBitmap(DPFP.Sample Sample)
        {
            try
            {
                DPFP.Capture.SampleConversion Convertor = new DPFP.Capture.SampleConversion();	// Create a sample convertor.
                System.Drawing.Bitmap bitmap = null;												            // TODO: the size doesn't matter
                Convertor.ConvertToPicture(Sample, ref bitmap);									// TODO: return bitmap as a result
                return bitmap;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static BitmapSource Process()
        {
            // Draw fingerprint sample image.
            System.Drawing.Bitmap bitmap = ConvertSampleToBitmap(sample);
            BitmapSource ss = ToWpfBitmap(bitmap);
            return ss;
        }

        protected static BitmapSource ToWpfBitmap(System.Drawing.Bitmap bitmap)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                try
                {
                    bitmap.Save(stream, ImageFormat.Bmp);
                    stream.Position = 0;
                    BitmapImage result = new BitmapImage();
                    result.BeginInit();
                    // According to MSDN, "The default OnDemand cache option retains access to the stream until the image is needed."
                    // Force the bitmap to load right now so we can dispose the stream.
                    result.CacheOption = BitmapCacheOption.OnLoad;
                    result.StreamSource = stream;
                    result.EndInit();
                    result.Freeze();
                    return result;
                }
                catch (Exception)
                {
                    return null;
                }
            }
        }

        public static DPFP.FeatureSet ExtractFeatures(DPFP.Sample Sample, DPFP.Processing.DataPurpose Purpose)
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
            catch (Exception)
            {
                return null;
            }
        }

        public void OnComplete(object Capture, string ReaderSerialNumber, DPFP.Sample Sample)
        {
            sample = Sample;
            if (FingerprintScanned != null)
            {
                DPFP.FeatureSet features = ExtractFeatures(Sample, DPFP.Processing.DataPurpose.Verification);
                DPFP.Verification.Verification.Result result = new DPFP.Verification.Verification.Result();
                Verificator = new DPFP.Verification.Verification();
                try
                {
                    Service1Client empService = new Service1Client();
                    List<IEmployee> emps = empService.getEmployees().ToList();
                    empService.Close();
                    connectionError = false;
                    foreach (var emp in emps)
                    {
                        using (MemoryStream fs = new MemoryStream(emp.FingurePrint))
                        {
                            DPFP.Template template = new DPFP.Template(fs);
                            Verificator.Verify(features, template, ref result);
                        }

                        if (result.Verified)
                        {
                            vertfied = true;
                            employee = emp;
                            break;
                            //VerificationForm
                        }
                        else
                        {
                            vertfied = false;
                        }
                    }
                    FingerprintScanned(this, new FingerSannedEventArgs() { Sample = Sample });
                }
                catch (Exception)
                {
                    connectionError = true;
                    FingerprintScanned(this, new FingerSannedEventArgs() { Sample = Sample });
                }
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
        public static void getSelectedEmployeeReport(IEmployee selected, int currYear, int currMonth)
        {
            try
            {
                //Mouse.OverrideCursor = Cursors.Wait;
                //int currYear = (int)cbYears.SelectedValue;
                //int currMonth = (int)cbMonths.SelectedIndex + 1;
                report = new List<ReportItem>();
                //IEmployee selected = (IEmployee)emplist.SelectedItem;
                int daysInSelectedMonth = DateTime.DaysInMonth(currYear, currMonth);
                if (selected != null)
                {
                    for (int i = 0; i < daysInSelectedMonth; i++)
                    {
                        #region new report item
                        int day;
                        string dayAsString;
                        Schedule_Type type = Schedule_Type.holiday;
                        Nullable<DateTime> start_time = null;
                        Nullable<DateTime> end_time = null;
                        Nullable<DateTime> actual_attend;
                        Nullable<DateTime> actual_leave;
                        Nullable<TimeSpan> mondatory_hours = null;
                        Nullable<TimeSpan> attendance_hours;
                        Nullable<TimeSpan> delay = null;
                        IsExtended extended = IsExtended.No;
                        Nullable<TimeSpan> break_hours;
                        Nullable<TimeSpan> leave_hours = null;
                        TransactionsResult transResult = TransactionsResult.Ok;
                        #endregion
                        day = i + 1;
                        DateTime dt = new DateTime(currYear, currMonth, day);
                        dayAsString = string.Format("{0}/{1}", day, dt.DayOfWeek.ToString());
                        #region calculate Work and Break Hours
                        #region defintions
                        TimeSpan workedHours = new TimeSpan();
                        TimeSpan breakHours = new TimeSpan();
                        IAttendance_Transaction checkedIn;
                        IAttendance_Transaction checkedOut;
                        IAttendance_Transaction stepIn = new IAttendance_Transaction();
                        IAttendance_Transaction stepOut = new IAttendance_Transaction();
                        IAttendance_Transaction lastItem = new IAttendance_Transaction();

                        #endregion
                        #region get the first checkIn today

                        Service1Client empService = new Service1Client();
                        List<IAttendance_Transaction> trans = empService.getAttendTransByIDDate(selected.Id, currYear, currMonth, i + 1).ToList();
                        trans.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                        List<IAttendance_Transaction> temp = trans.Where(s => s.Transaction_Type == Transaction_Type.Check_In).ToList();
                        temp.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
                        checkedIn = temp.FirstOrDefault();
                        lastItem = checkedIn;

                        #endregion
                        if (checkedIn != null)
                        {
                            actual_attend = checkedIn.Transaction_Date;
                            #region get all trans after first check in and sort them and if today transactions not completed, trying to complete it from next days actions
                            if (trans.LastOrDefault().Transaction_Type != Transaction_Type.Check_Out)
                            {
                                DateTime nextDate = new DateTime(currYear, currMonth, i + 1);
                                nextDate = nextDate.AddDays(1);
                                List<IAttendance_Transaction> nextDayTrans = empService.getAttendTransByIDDate(selected.Id, currYear, currMonth, nextDate.Day).ToList();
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
                            empService.Close();
                            #endregion
                            #region handle all today actions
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
                            #region decide the final state for this day

                            if (lastItem != null && (lastItem.Transaction_Type != Transaction_Type.Check_Out) && transResult != TransactionsResult.ActionsError)
                            {
                                transResult = TransactionsResult.Incomplete;
                            }

                            #endregion
                            if (lastItem != null && (lastItem.Transaction_Type == Transaction_Type.Check_Out))
                            {
                                actual_leave = lastItem.Transaction_Date;
                            }
                            else
                            {
                                actual_leave = null;
                            }
                            attendance_hours = workedHours;
                            break_hours = breakHours;
                            #endregion
                        }
                        else
                        {
                            actual_attend = null;
                            actual_leave = null;
                            attendance_hours = null;
                            break_hours = null;
                        }

                        #endregion
                        #region calculate Schedule time on that day

                        empService = new Service1Client();
                        List<IMonthly_Schedule> schedulesByDay = empService.getDaySechedByIDDate(selected.Id, currYear, currMonth, i + 1).ToList();
                        IMonthly_Schedule todayType;
                        #endregion
                        #region get the day type with make priority with holiday has the max priority and so can overriten any other types
                        bool holid = empService.isDayHoliday(currMonth, i + 1);
                        IMonthly_Schedule holiday = null;
                        if (holid == true)
                        {
                            holiday = new IMonthly_Schedule();
                            holiday.Start_Date = new DateTime(currYear, currMonth, i + 1);
                            holiday.End_Date = new DateTime(currYear, currMonth, i + 1);
                        }
                        //= schedulesByDay.Where(c => c.Type == Schedule_Type.holiday).ToList().LastOrDefault();
                        IMonthly_Schedule weekend = schedulesByDay.Where(c => c.Type == Schedule_Type.Weekend).ToList().LastOrDefault();
                        IMonthly_Schedule vacation = schedulesByDay.Where(c => c.Type == Schedule_Type.Vacation).ToList().LastOrDefault();
                        IMonthly_Schedule leave = schedulesByDay.Where(c => c.Type == Schedule_Type.leave).ToList().LastOrDefault();
                        IMonthly_Schedule attendance = schedulesByDay.Where(c => c.Type == Schedule_Type.Attendance).ToList().LastOrDefault();
                        if (holiday != null)
                        {
                            todayType = holiday;
                            start_time = null;
                            end_time = null;
                            mondatory_hours = null;
                            type = Schedule_Type.holiday;
                        }
                        else if (weekend != null)
                        {
                            todayType = weekend;
                            start_time = null;
                            end_time = null;
                            mondatory_hours = null;
                            type = Schedule_Type.Weekend;
                        }
                        else if (vacation != null)
                        {
                            todayType = vacation;
                            start_time = null;
                            end_time = null;
                            mondatory_hours = null;
                            type = Schedule_Type.Vacation;
                        }
                        else if (attendance != null)
                        {
                            todayType = attendance;
                            start_time = DateTime.Today.Add(attendance.Attend_Start_Time.Value);
                            end_time = DateTime.Today.Add(attendance.Attend_End_Time.Value);
                            if (end_time - start_time > new TimeSpan(6, 0, 0))
                            {
                                TimeSpan? s = end_time - start_time - new TimeSpan(1, 0, 0);
                                mondatory_hours = s.Value;
                            }
                            else
                            {
                                TimeSpan? s = end_time - start_time;
                                mondatory_hours = s.Value;
                            }
                            type = Schedule_Type.Attendance;
                        }


                        if (leave != null)
                        {
                            TimeSpan? s = leave.Attend_End_Time - leave.Attend_Start_Time;
                            leave_hours = s.Value;
                        }

                        #endregion
                        if (actual_attend != null && start_time != null)
                        {
                            if (actual_attend > new DateTime(actual_attend.Value.Year, actual_attend.Value.Month, actual_attend.Value.Day, start_time.Value.Hour, start_time.Value.Minute, 0))
                            {
                                delay = actual_attend - new DateTime(actual_attend.Value.Year, actual_attend.Value.Month, actual_attend.Value.Day, start_time.Value.Hour, start_time.Value.Minute, 0);
                            }
                        }
                        if (empService.getExtendOrNot(selected.Id, new DateTime(currYear, currMonth, day)))
                        {
                            extended = IsExtended.Yes;
                        }
                        else
                        {
                            extended = IsExtended.No;
                        }
                        empService.Close();
                        if (attendance_hours != null)
                        {
                            if (attendance_hours.Value > new TimeSpan(12, 0, 0) && extended != IsExtended.Yes && transResult != TransactionsResult.ActionsError)
                            {
                                transResult = TransactionsResult.TimeError;
                            }
                        }
                        if (mondatory_hours != null && leave_hours != null)
                        {
                            mondatory_hours = mondatory_hours.Value - leave_hours.Value;
                        }
                        ReportItem reportItem = new ReportItem(day, dayAsString, type, start_time, end_time, actual_attend, actual_leave, transResult, delay, mondatory_hours, attendance_hours, extended, break_hours, leave_hours);
                        report.Add(reportItem);
                    }
                    //ststusDG.ItemsSource = report;
                }
                //Mouse.OverrideCursor = null;
            }
            catch (Exception)
            {
            }
        }

        public static StringBuilder htmlMessageBody(IEmployee selected)
        {
            StringBuilder strB = new StringBuilder();
            if (selected != null)
            {
                #region final report
                
                getFinalReport(selected);
                //create html & table
                strB.AppendLine("<html><body><center>");
                strB.AppendLine("<head><meta http-equiv='Content-Type' content='text/html; charset=UTF-8'><title>Test</title><style type='text/css'> table { page-break-inside:auto } tr    { page-break-inside:avoid; page-break-after:auto } thead { display:table-header-group } tfoot { display:table-footer-group } </style> </head>");
                strB.AppendLine("<body><center>");
                strB.AppendLine("<table width='800' border= '0' align= 'center' cellpadding= '5' cellspacing= '0' style= 'border-collapse:collapse;table-layout: fixed;background-color:#44557E;border:5px solid #5A698D;color:black;font-family:arial,helvetica,sans-serif;text-align:center;'>");
                strB.AppendLine("<tbody>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + string.Format("{0} {1}", selected.First_Name, selected.Last_Name) + " Report For " + string.Format("{0} {1}", DateTime.Now.ToString("MMMM"), DateTime.Now.Year) + "</td>");
                strB.AppendLine("</tr>");

                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "</td>");
                strB.AppendLine("</tr>");

                #region Month days
                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + "Month Days Details" + "</td>");
                strB.AppendLine("</tr>");
                //create table body
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Work Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + workDays + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Attended Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + attendedDays + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Weekend Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + weekendDays + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Holiday Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + holidayDays + "</td>");
                strB.AppendLine("</tr>");

                #endregion

                #region Month Hours
                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + "Month Hours Details" + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Mandatory Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + string.Format("{0} hours {1} minutes", (int)mondatoryHours.TotalHours, mondatoryHours.Minutes) + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Attended Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + string.Format("{0} hours {1} minutes", (int)attendedHours.TotalHours, attendedHours.Minutes) + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Delay Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + string.Format("{0} hours {1} minutes", (int)delayshours.TotalHours, delayshours.Minutes) + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Number of fixed actions" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + numberOfFiexedRows + "</td>");
                strB.AppendLine("</tr>");
                #endregion
                #region year
                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + "This Year" + "</td>");
                strB.AppendLine("</tr>");

                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Vacation Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + vacationDays + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Leave Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + (int)leavesHours.Value.TotalHours + "Hours" + "</td>");
                strB.AppendLine("</tr>");
                #endregion
                strB.AppendLine("</tbody>");
                ////table footer & end of html file
                strB.AppendLine("</table>");
                #endregion
                #region Details report

                strB.AppendLine("<table border= '0' align= 'center' cellpadding= '5' cellspacing= '0' style= 'border-collapse:collapse;table-layout: fixed;background-color:#44557E;border:5px solid #5A698D;color:black;font-family:arial,helvetica,sans-serif;text-align:center;'>");
                strB.AppendLine("<tbody>");
                //strB.AppendLine("<tr>");
                //strB.AppendLine("<td colspan='13' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + string.Format("{0} {1}", ((IEmployee)emplist.SelectedItem).First_Name, ((IEmployee)emplist.SelectedItem).Last_Name) + " monthly report until " + DateTime.Now.ToLongDateString() + "</td>");
                //strB.AppendLine("</tr>");

                //cteate table header
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Day in month" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Type" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Sched Start" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Sched End" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Actual Attend" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Actual Leave" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Delay" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Breaks" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Final Attendance" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Mandatory Attendance" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Is Extended" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Partial leave" + "</td>");
                strB.AppendLine("<td width='(100 / 13)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "State" + "</td>");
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
                    if (item.end_time.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.end_time.Value.ToString("hh:mm tt") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.end_time + "</td>");
                    }
                    if (item.actual_attend.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.actual_attend.Value.ToString("hh:mm tt") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.actual_attend + "</td>");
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

                    if (item.break_hours.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.break_hours.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.break_hours + "</td>");
                    }

                    if (item.attendance_hours.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.attendance_hours.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.attendance_hours + "</td>");
                    }

                    if (item.mondatory_hours.HasValue)
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.mondatory_hours.Value.ToString(@"hh\:mm") + "</td>");
                    }
                    else
                    {
                        strB.AppendLine("<td style='background-color:white;border:2px solid #DDDDDD;'>" + item.mondatory_hours + "</td>");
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
        public static StringBuilder finalReportAsHTML(IEmployee selected)
        {
            StringBuilder strB = new StringBuilder();
            if (selected != null)
            {
                #region final report
                
                getFinalReport(selected);
                //create html & table
                strB.AppendLine("<html><body><center>");

                strB.AppendLine("<table width='800' border= '0' align= 'center' cellpadding= '5' cellspacing= '0' style= 'border-collapse:collapse;table-layout: fixed;background-color:#44557E;border:5px solid #5A698D;color:black;font-family:arial,helvetica,sans-serif;text-align:center;'>");
                strB.AppendLine("<tbody>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + string.Format("{0} {1}", selected.First_Name, selected.Last_Name) + " Report For " + string.Format("{0} {1}", DateTime.Now.ToString("MMMM"), DateTime.Now.Year) + "</td>");
                strB.AppendLine("</tr>");

                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "</td>");
                strB.AppendLine("</tr>");

                #region Month days
                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + "Month Days Details" + "</td>");
                strB.AppendLine("</tr>");
                //create table body
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Work Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + workDays + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Attended Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + attendedDays + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Weekend Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + weekendDays + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Holiday Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + holidayDays + "</td>");
                strB.AppendLine("</tr>");

                #endregion

                #region Month Hours
                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + "Month Hours Details" + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Mandatory Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + string.Format("{0} hours {1} minutes", (int)mondatoryHours.TotalHours, mondatoryHours.Minutes) + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Attended Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + string.Format("{0} hours {1} minutes", (int)attendedHours.TotalHours, attendedHours.Minutes) + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Delay Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + string.Format("{0} hours {1} minutes", (int)delayshours.TotalHours, delayshours.Minutes) + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Number of fixed actions" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + numberOfFiexedRows + "</td>");
                strB.AppendLine("</tr>");
                #endregion
                #region year
                strB.AppendLine("<tr>");
                strB.AppendLine("<td colspan='2' width='25%' style='padding:5px; text-align:center; background-color:#5A698D; color:white;font-size:150%;border:2px solid #5A698D;'>" + "This Year" + "</td>");
                strB.AppendLine("</tr>");

                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Vacation Days" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + vacationDays + "</td>");
                strB.AppendLine("</tr>");
                strB.AppendLine("<tr>");
                strB.AppendLine("<td width='(100 / 2)%' style='text-align:center;background-color:#F6F6F6;color:#343434;font-size:125%;border:2px solid #DDDDDD;'>" + "Leave Hours" + "</td>");
                strB.AppendLine("<td width='(100 / 2)%' style='background-color:white;border:2px solid #DDDDDD;'>" + (int)leavesHours.Value.TotalHours + "Hours" + "</td>");
                strB.AppendLine("</tr>");
                #endregion
                strB.AppendLine("</tbody>");
                ////table footer & end of html file
                strB.AppendLine("</table></center></body></html>");
                #endregion
            }
            return strB;
        }

        public static void getFinalReport(IEmployee selectedEmp)
        {
            mondatoryHours = new TimeSpan();
            attendedHours = new TimeSpan();
            delayshours = new TimeSpan();
            numberOfFiexedRows = 0;
            workDays = 0;
            attendedDays = 0;
            holidayDays = 0;
            vacationDays = 0;
            weekendDays = 0;
            leavesHours = new TimeSpan();
            #region Calculations
            try
            {
                Service1Client empService = new Service1Client();
                foreach (var item in report)
                {
                    if (item.attendance_hours != null)
                    {
                        attendedHours += item.attendance_hours.Value;
                        attendedDays += 1;
                    }
                    if (item.Delay != null)
                    {
                        delayshours += item.Delay.Value;
                    }
                    if (item.type == Schedule_Type.Attendance)
                    {
                        workDays += 1;
                        mondatoryHours += item.mondatory_hours.Value;
                    }
                    else if (item.type == Schedule_Type.holiday)
                    {
                        holidayDays += 1;
                    }
                    else if (item.type == Schedule_Type.Vacation)
                    {
                        vacationDays += 1;
                    }
                    else if (item.type == Schedule_Type.Weekend)
                    {
                        weekendDays += 1;
                    }
                    leavesHours = empService.getLeavesThisYear(selectedEmp.Id, DateTime.Now.Year);
                }
                numberOfFiexedRows = empService.getFixedRowsCount(selectedEmp.Id, DateTime.Now.Year, DateTime.Now.Month);
                empService.Close();
            }
            catch (Exception)
            {
            }
            #endregion
        }
    }

    public class FingerSannedEventArgs : EventArgs
    {
        public DPFP.Sample Sample { get; set; }
    }
}
