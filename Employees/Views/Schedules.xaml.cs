using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Employees.ServiceReference1;
using Telerik.Windows.Controls;

namespace Employees
{
    /// <summary>
    /// Interaction logic for Schedules.xaml
    /// </summary>
    public partial class Schedules : UserControl
    {
        IEmployee emp;
        int year;
        int month;
        public Schedules(IEmployee _emp, int _year, int _month)
        {
            InitializeComponent();
            emp = _emp;
            year = _year;
            month = _month;
            this.Loaded += new RoutedEventHandler(Schedules_Loaded);
        }

        private void Schedules_Loaded(object sender, RoutedEventArgs e)
        {
            generateAppointments();
        }

        private void generateAppointments()
        {
            ObservableCollection<CustomAppoinment> appoinments = new ObservableCollection<CustomAppoinment>();

            var Categories = new ObservableCollection<Category>() {
            new Category( Enum.GetName(typeof(Schedule_Type), Schedule_Type.Attendance), new SolidColorBrush( Colors.DarkSeaGreen ) ),
            new Category( Enum.GetName(typeof(Schedule_Type), Schedule_Type.Weekend), new SolidColorBrush( Colors.IndianRed ) ),
            new Category( Enum.GetName(typeof(Schedule_Type), Schedule_Type.holiday), new SolidColorBrush( Colors.CornflowerBlue ) ),
            new Category( Enum.GetName(typeof(Schedule_Type), Schedule_Type.Vacation), new SolidColorBrush( Colors.Gold ) ),
            new Category( Enum.GetName(typeof(Schedule_Type), Schedule_Type.leave), new SolidColorBrush( Colors.Salmon ) ),};

            RSView.CategoriesSource = Categories;
            RSView.CurrentDate = new DateTime(year, month, 1);
            Service1Client empService = new Service1Client();
            List<IMonthly_Schedule> list = empService.getMonthly_Schedule(emp.Id, year, month).ToList();
            foreach (var item in list)
            {
                for (DateTime day = item.Start_Date; day <= item.End_Date; day = day.AddDays(1))
                {
                    bool isFullDayAction = false;
                    string name = Enum.GetName(typeof(Schedule_Type), item.Type) + " " + new DateTime(day.Year, day.Month, day.Day, item.Attend_Start_Time.Value.Hours, 0, 0).ToString("hh:mm tt") + " -> " + new DateTime(day.Year, day.Month, day.Day, item.Attend_End_Time.Value.Hours, 0, 0).ToString("hh:mm tt");
                    if (item.Type == Schedule_Type.holiday || item.Type == Schedule_Type.Vacation || item.Type == Schedule_Type.Weekend)
                    {
                        isFullDayAction = true;
                        name = Enum.GetName(typeof(Schedule_Type), item.Type);
                    }
                    appoinments.Add(new CustomAppoinment()
                    {
                        Subject = name,
                        Type = item.Type,
                        Body = item.remarks,
                        Start = new DateTime(day.Year, day.Month, day.Day, item.Attend_Start_Time.Value.Hours, 0, 0),
                        End = new DateTime(day.Year, day.Month, day.Day, item.Attend_End_Time.Value.Hours, 0, 0),
                        IsAllDayEvent = isFullDayAction,
                        Category = Categories[Convert.ToInt32(item.Type) - 1]
                    });
                }
            }
            RSView.AppointmentsSource = appoinments;
        }

        private void RSView_AppointmentCreated(object sender, Telerik.Windows.Controls.AppointmentCreatedEventArgs e)
        {
            var x = ((CustomAppoinment)e.CreatedAppointment);
            x.Type = getScheduleFromString(x);
            string name = Enum.GetName(typeof(Schedule_Type), x.Type) + " " + x.Start.ToString("hh:mm tt") + " -> " + x.End.ToString("hh:mm tt");
            if (x.Type == Schedule_Type.holiday || x.Type == Schedule_Type.Vacation || x.Type == Schedule_Type.Weekend)
            {
                x.IsAllDayEvent = true;
                name = Enum.GetName(typeof(Schedule_Type), x.Type);
            }
            if (x.Type == Schedule_Type.holiday || x.Type == Schedule_Type.Vacation || x.Type == Schedule_Type.Weekend)
            {
                name = Enum.GetName(typeof(Schedule_Type), x.Type);
            }
            e.CreatedAppointment.Subject = name;

            Service1Client empService = new Service1Client();
            empService.newAttend(emp.Id, x.Start, x.End, x.Start.Hour, x.End.Hour, x.Type, x.Body);
            empService.Close();
        }

        private static Schedule_Type getScheduleFromString(CustomAppoinment x)
        {
            try
            {
                if (x.Category.CategoryName == "Attendance")
                {
                    return Schedule_Type.Attendance;
                }
                else if (x.Category.CategoryName == "Weekend")
                {
                    return Schedule_Type.Weekend;
                }
                else if (x.Category.CategoryName == "holiday")
                {
                    return Schedule_Type.holiday;
                }
                else if (x.Category.CategoryName == "Vacation")
                {
                    return Schedule_Type.Vacation;
                }
                else if (x.Category.CategoryName == "leave")
                {
                    return Schedule_Type.leave;
                }
                return Schedule_Type.Attendance;
            }
            catch (Exception)
            {
                return Schedule_Type.Attendance;
            }
        }

        private void RSView_KeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
        }
    }
}
