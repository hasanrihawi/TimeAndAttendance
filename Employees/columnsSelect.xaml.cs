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
    /// Interaction logic for columnsSelect.xaml
    /// </summary>
    public partial class columnsSelect : Window
    {
        string[] columns;
        public bool[] columnsState;
        public columnsSelect(string[] _columns,bool[] _columnsState)
        {
            InitializeComponent();
            columns = _columns;
            columnsState = _columnsState;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            int i = 0;
            foreach (var item in columns)
            {
                CheckBox checkBox = new CheckBox();
                checkBox.Content = item;
                checkBox.IsChecked = columnsState[i];
                spColumns.Children.Add(checkBox);
                i++;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            int i = 0;
            foreach (var item in spColumns.Children)
            {
                columnsState[i] = ((CheckBox)item).IsChecked.Value;
                i++;
            }
            DialogResult = true;
            this.Close();
        }
        
    }
}
