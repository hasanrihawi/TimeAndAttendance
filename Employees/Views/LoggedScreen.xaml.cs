using Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TAA
{
    /// <summary>
    /// Interaction logic for LoggedScreen.xaml
    /// </summary>
    public partial class LoggedScreen : UserControl
    {
        MainWindowViewModel MainVM;
        Window mainWindow;
        public LoggedScreen(Window _mainWindow, MainWindowViewModel _MainVM)
        {
            InitializeComponent();
            MainVM = _MainVM;
            mainWindow = _mainWindow;
            this.DataContext = MainVM;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
             StandByScreen stUC = new StandByScreen();
             mainWindow.Content = stUC;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }
    }
}
