using Employees.ServiceReference1;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Interaction logic for employeeDetails.xaml
    /// </summary>
    public partial class employeeDetails : Window
    {
        IEmployee emp;
        public employeeDetails(IEmployee ss)
        {
            InitializeComponent();
            emp = ss;
        }

        public BitmapImage getImageFromBytearray(byte[] imageData)
        {

            if (imageData == null)
                return null;
            MemoryStream strm = new MemoryStream();
            strm.Write(imageData, 0, imageData.Length);
            strm.Position = 0;
            System.Drawing.Image img = System.Drawing.Image.FromStream(strm);

            BitmapImage bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            MemoryStream memoryStream = new MemoryStream();
            img.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Bmp);
            memoryStream.Seek(0, SeekOrigin.Begin);
            bitmapImage.StreamSource = memoryStream;
            bitmapImage.EndInit();

            return bitmapImage;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //IEmployee emp = FingerprintCapturer.CurrEmployee;
            firstNametb.Text = emp.First_Name;
            lastNametb.Text = emp.Last_Name;
            emailtb.Text = emp.Email;
            empTypecb.ItemsSource = Enum.GetValues(typeof(Employee_Type));
            empTypecb.SelectedItem = (Employee_Type)emp.Employee_Type;
            startDateDP.SelectedDate = emp.Start_Date;
            isActivechb.IsChecked = emp.Is_Active;
            deactiveDateDP.SelectedDate = emp.Deactivate_Date;
            salarytb.Text = emp.Salary.ToString();
            isAdminchb.IsChecked = emp.Is_Admin;
            profileImage.Source = getImageFromBytearray(emp.Image);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
