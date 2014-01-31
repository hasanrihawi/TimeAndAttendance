using Microsoft.Win32;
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
using TimeAndAttendanceReports.ServiceReference1;

namespace Employees
{
    /// <summary>
    /// Interaction logic for employeeDetails.xaml
    /// </summary>
    public partial class employeeDetails : Window
    {
        IEmployee emp;
        public string imagefileName = string.Empty;
        public employeeDetails(int empID)
        {
            InitializeComponent();
            Service1Client empService = new Service1Client();
            emp = empService.getEmployee(empID);
        }

        public byte[] getByteArrayFromImage(BitmapImage imageC)
        {
            MemoryStream memStream = new MemoryStream();
            JpegBitmapEncoder encoder = new JpegBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(imageC));
            encoder.Save(memStream);
            return memStream.GetBuffer();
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
            isAdminchb.IsChecked = emp.Is_Admin;
            profileImage.Source = getImageFromBytearray(emp.Image);
            if (FingerprintCapturer.CurrEmployee.Is_Admin == true)
            {
                firstNametb.IsEnabled = true;
                lastNametb.IsEnabled = true;
                emailtb.IsEnabled = true;
                empTypecb.IsEnabled = true;
                empTypecb.IsEnabled = true;
                startDateDP.IsEnabled = true;
                isActivechb.IsEnabled = true;
                isAdminchb.IsEnabled = true;
            }
            else
            {
                firstNametb.IsEnabled = false;
                lastNametb.IsEnabled = false;
                emailtb.IsEnabled = false;
                empTypecb.IsEnabled = false;
                empTypecb.IsEnabled = false;
                startDateDP.IsEnabled = false;
                isActivechb.IsEnabled = false;
                isAdminchb.IsEnabled = false;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Images (*.jpg, *.jpeg, *.png, *.gif)|*.jpg;*.jpeg;*.png;*.gif";
            dialog.Title = "Please select an image file to encrypt.";
            if (dialog.ShowDialog().Value == true)
            {
                imagefileName = dialog.FileName;
                profileImage.Source = new BitmapImage(new Uri(imagefileName));
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            byte[] prfileImage = null;
            if (imagefileName != string.Empty)
            {
                BitmapImage bmimg = new BitmapImage(new Uri(imagefileName));
                prfileImage = getByteArrayFromImage(bmimg);
            }
            try
            {
                Service1Client empService = new Service1Client();
                empService.updateEmployeeInformation(emp.Id, firstNametb.Text, lastNametb.Text, emailtb.Text, startDateDP.SelectedDate.Value, isActivechb.IsChecked.Value, emp.Deactivate_Date, prfileImage, (Employee_Type)empTypecb.SelectedItem, emp.Salary, isAdminchb.IsChecked.Value);
                string message = string.Format("{0} {1} has updated.", emp.First_Name, emp.Last_Name);
                empService.Close();
                MessageBox.Show(message);
                this.Close();
            }
            catch (Exception)
            {
            }
        }
    }
}
