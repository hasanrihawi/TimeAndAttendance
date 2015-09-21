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
using Employees.ServiceReference1;

namespace Employees
{
    /// <summary>
    /// Interaction logic for MagicLogIn.xaml
    /// </summary>
    public partial class MagicLogIn : Window
    {
        public Guid guid;
        public String Password;
        public MagicLogIn()
        {
            InitializeComponent();
            Service1Client empService = new Service1Client();
            List<IEmployee> emps = empService.getEmployees().ToList();
            empService.Close();
            cbEmp.DisplayMemberPath = "Last_Name";
            cbEmp.SelectedValuePath = "Id";
            cbEmp.ItemsSource = emps;
            IEmployee x = emps.Where(e => e.Email.ToUpper().Contains("h.rihawi".ToUpper())).FirstOrDefault();
            //cbEmp.SelectedValuePath = "First_Name";
            cbEmp.SelectedItem = x;
            txtPassword.Focus();
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            guid = (Guid)cbEmp.SelectedValue;
            Password = txtPassword.Password;
            this.DialogResult = true;
            this.Close();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
