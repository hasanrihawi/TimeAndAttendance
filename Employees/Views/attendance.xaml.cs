using Employees.ServiceReference1;
using System;
using System.Collections.Generic;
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

        private async void Window_Loaded(object sender, RoutedEventArgs e)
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
                emplist.ItemsSource = await empService.getDeveloperEmployeesAsync();
                empService.Close();
                foreach (var item in emplist.Items)
                {
                    emplist.ScrollIntoView(item);
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("attendance_Window_Loaded", ex);  
                MessageBox.Show("There is a problem with connection to the server please check it and try again.");
            }
        }

        private async void empTypeCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Employee_Type status;
            Enum.TryParse<Employee_Type>(empTypeCB.SelectedValue.ToString(), out status);
            try
            {
                if (status == Employee_Type.Developer)
                {
                    Service1Client empService = new Service1Client();
                    emplist.ItemsSource = await empService.getDeveloperEmployeesAsync();
                    empService.Close();
                    foreach (var item in emplist.Items)
                    {
                        emplist.ScrollIntoView(item);
                    }
                }
                else if (status == Employee_Type.Technical_Support)
                {
                    Service1Client empService = new Service1Client();
                    emplist.ItemsSource = await empService.getTechnical_SupportEmployeesAsync();
                    empService.Close();
                    foreach (var item in emplist.Items)
                    {
                        emplist.ScrollIntoView(item);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("attendance_empTypeCB_SelectionChanged", ex);   
                MessageBox.Show("There is a problem with connection to the server please check it and try again.");
            }
        }

        private childItem FindVisualChild<childItem>(DependencyObject obj) where childItem : DependencyObject
        {
            try
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                    if (child != null && child is childItem)
                        return (childItem)child;
                    else
                    {
                        childItem childOfChild = FindVisualChild<childItem>(child);
                        if (childOfChild != null)
                            return childOfChild;
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("attendance_FindVisualChild", ex);   
                return null;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int count = emplist.Items.Count;
                foreach (var item in emplist.Items)
                {
                    ListBoxItem myListBoxItem = (ListBoxItem)(emplist.ItemContainerGenerator.ContainerFromItem(item));
                    ContentPresenter myContentPresenter = FindVisualChild<ContentPresenter>(myListBoxItem);
                    DataTemplate myDataTemplate = myContentPresenter.ContentTemplate;
                    CheckBox target = (CheckBox)myDataTemplate.FindName("ckbEmp", myContentPresenter);
                    target.IsChecked = true;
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
                int count = emplist.Items.Count;
                foreach (var item in emplist.Items)
                {
                    ListBoxItem myListBoxItem = (ListBoxItem)(emplist.ItemContainerGenerator.ContainerFromItem(item));
                    ContentPresenter myContentPresenter = FindVisualChild<ContentPresenter>(myListBoxItem);
                    DataTemplate myDataTemplate = myContentPresenter.ContentTemplate;
                    CheckBox target = (CheckBox)myDataTemplate.FindName("ckbEmp", myContentPresenter);
                    target.IsChecked = false;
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
                int count = emplist.Items.Count;
                for (int i = 0; i < count; i++)
                {
                    ListBoxItem myListBoxItem = (ListBoxItem)(emplist.ItemContainerGenerator.ContainerFromIndex(i));
                    ContentPresenter myContentPresenter = FindVisualChild<ContentPresenter>(myListBoxItem);
                    DataTemplate myDataTemplate = myContentPresenter.ContentTemplate;
                    CheckBox target = (CheckBox)myDataTemplate.FindName("ckbEmp", myContentPresenter);
                    if (target.IsChecked == true)
                    {
                        IEmployee ss = (IEmployee)emplist.Items[i];
                        try
                        {
                            Service1Client empService = new Service1Client();
                            foreach (var rang in ranges)
                            {
                                empService.newAttend(ss.Id, rang.Start, rang.End, Convert.ToInt32(timeSart.Value), Convert.ToInt32(timeEnd.Value), status,string.Empty);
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
