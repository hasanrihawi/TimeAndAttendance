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

namespace Employees
{
    /// <summary>
    /// Interaction logic for attendance.xaml
    /// </summary>
    public partial class attendance : Window
    {
        public attendance()
        {
            InitializeComponent();
        }

        EmployeeListViewModel employeeListViewModel = new EmployeeListViewModel();

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            empTypeCB.ItemsSource = Enum.GetValues(typeof(Employee_Type));
            empTypeCB.SelectedItem = Employee_Type.Developer;
            //var obj = Enum.GetValues(typeof());
            ScheduleTypeCB.Items.Add(Schedule_Type.Attendance);
            ScheduleTypeCB.Items.Add(Schedule_Type.Weekend);
            ScheduleTypeCB.SelectedItem = Schedule_Type.Attendance;
            //Employee_Type status;
            //Enum.TryParse<Employee_Type>(cbStatus.SelectedValue.ToString(), out status); 
            try
            {
                Service1Client empService = new Service1Client();
                employeeListViewModel.EmployeeList = mapEmployees(empService.getDeveloperEmployees());
                emplistNew.DataContext = employeeListViewModel.EmployeeList;
                empService.Close();
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("attendance_Window_Loaded", ex);
                MessageBox.Show("There is a problem with connection to the server please check it and try again.");
            }
        }

        private EmployeeList mapEmployees(IEmployee[] employee)
        {
            EmployeeList output = new EmployeeList();
            foreach (var item in employee)
            {
                output.Add(new EmployeeDetail() { Id = item.Id, First_Name = item.First_Name, Last_Name = item.Last_Name, Image = item.Image });
            }
            return output;
        }

        private void empTypeCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Employee_Type status;
            Enum.TryParse<Employee_Type>(empTypeCB.SelectedValue.ToString(), out status);
            try
            {
                if (status == Employee_Type.Developer)
                {
                    Service1Client empService = new Service1Client();
                    employeeListViewModel.EmployeeList = mapEmployees(empService.getDeveloperEmployees());
                    emplistNew.DataContext = employeeListViewModel.EmployeeList;
                    empService.Close();
                }
                else if (status == Employee_Type.Technical_Support)
                {
                    Service1Client empService = new Service1Client();
                    employeeListViewModel.EmployeeList = mapEmployees(empService.getTechnical_SupportEmployees());
                    emplistNew.DataContext = employeeListViewModel.EmployeeList;
                    empService.Close();
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("attendance_empTypeCB_SelectionChanged", ex);
                MessageBox.Show("There is a problem with connection to the server please check it and try again.");
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                foreach (var item in employeeListViewModel.EmployeeList)
                {
                    item.IsIncluded = true;
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("attendance_checkAll", ex);
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                foreach (var item in employeeListViewModel.EmployeeList)
                {
                    item.IsIncluded = false;
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("attendance_unCheckAll", ex);
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            try
            {
                List<range> ranges = new List<range>();
                Schedule_Type status;
                Enum.TryParse<Schedule_Type>(ScheduleTypeCB.SelectedValue.ToString(), out status);
                #region get Selected dates as ranges
                int countdel = 0;
                DateTime tempStart;
                DateTime tempEnd;
                var selectedList = calender.SelectedDates.ToList();
                selectedList.Sort((a, b) => a.Date.CompareTo(b.Date));

                while (selectedList.Count != 0)
                {
                    tempStart = selectedList.First();
                    tempEnd = selectedList.First();
                    selectedList.RemoveAt(0);


                    for (int i = 0; i < selectedList.Count; i++)
                    {
                        if (selectedList[i] == tempStart.AddDays(i + 1))
                        {
                            tempEnd = selectedList[i];
                            countdel++;
                        }
                        else
                        {
                            break;
                        }
                    }
                    ranges.Add(new range(tempStart, tempEnd));
                    selectedList.RemoveRange(0, countdel);
                    countdel = 0;
                }
                #endregion
                #region get checked employees and for each one set the schedule ranges
                foreach (var item in employeeListViewModel.EmployeeList)
                {
                    if (item.IsIncluded)
                    {
                        try
                        {
                            Service1Client empService = new Service1Client();
                            foreach (var rang in ranges)
                            {
                                if (rang.Start == rang.End)
                                    empService.newAttend(item.Id, rang.Start.Date, rang.End.Date, Convert.ToInt32(timeSart.Value), Convert.ToInt32(timeEnd.Value), status, string.Empty);
                                else
                                    empService.newAttend(item.Id, rang.Start, rang.End, Convert.ToInt32(timeSart.Value), Convert.ToInt32(timeEnd.Value), status, string.Empty);
                            }
                            empService.Close();
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("There is a problem with connection to the server please check it and try again.");
                        }
                    }
                }
                #endregion
                MessageBox.Show("Saved");
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("attendance_Add_Attendance", ex);
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ScheduleTypeCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                Schedule_Type status;
                Enum.TryParse<Schedule_Type>(ScheduleTypeCB.SelectedValue.ToString(), out status);
                if (status == Schedule_Type.Weekend)
                {
                    spTime.Visibility = Visibility.Hidden;
                }
                else
                {
                    spTime.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("attendance_SelectionChanged", ex);
            }
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {

        }
    }

    public class EmployeeListViewModel : ViewModelBase
    {
        private EmployeeList employeeList;
        public EmployeeList EmployeeList
        {
            get { return employeeList; }
            set
            {
                employeeList = value;
                raisePropertyChanged("EmployeeList");
            }
        }
    }

    public class EmployeeList : ObservableCollection<EmployeeDetail>
    {

    }

    public class EmployeeDetail : ViewModelBase
    {
        private Guid id;
        public Guid Id
        {
            get
            {
                return id;
            }
            set
            {
                id = value;
                raisePropertyChanged("Id");
            }
        }
        private string first_Name;
        public string First_Name
        {
            get
            {
                return first_Name;
            }
            set
            {
                first_Name = value;
                raisePropertyChanged("First_Name");
            }
        }
        private string last_Name;
        public string Last_Name
        {
            get
            {
                return last_Name;
            }
            set
            {
                last_Name = value;
                raisePropertyChanged("Last_Name");
            }
        }

        private byte[] image;
        public byte[] Image
        {
            get
            {
                return image;
            }
            set
            {
                image = value;
                raisePropertyChanged("Image");
            }
        }

        private bool isIncluded;
        public bool IsIncluded
        {
            get
            {
                return isIncluded;
            }
            set
            {
                isIncluded = value;
                raisePropertyChanged("IsIncluded");
            }
        }
    }

    class range
    {
        public DateTime Start
        {
            set
            {
                _start = value;
            }
            get
            {
                return _start;
            }
        }
        public DateTime End
        {
            set
            {
                _end = value;
            }
            get
            {
                return _end;
            }
        }
        public range(DateTime start, DateTime end)
        {
            _start = start;
            _end = end;
        }
        DateTime _start;
        DateTime _end;
    }
}
