using System;
using System.Collections.Generic;
using System.Globalization;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Employees
{
    /// <summary>
    /// Interaction logic for mainHeader.xaml
    /// </summary>
    public partial class mainHeader : UserControl
    {
        public mainHeader()
        {
            InitializeComponent();
        }

        System.Windows.Threading.DispatcherTimer dispatcherTimer = new System.Windows.Threading.DispatcherTimer();
        private void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            txtDay.Text = DateTime.Now.DayOfWeek.ToString();
        }

        private void startTimer(int sec)
        {
            dispatcherTimer.Tick += new EventHandler(dispatcherTimer_Tick);
            dispatcherTimer.Interval = new TimeSpan(0, 0, sec);
            dispatcherTimer.Start();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            txtDay.Text = DateTime.Now.DayOfWeek.ToString();
            txtDate.Text = string.Format("{0},{1}", DateTime.Now.Day, CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(DateTime.Now.Month));
            startTimer(60);
        }
    }
}
