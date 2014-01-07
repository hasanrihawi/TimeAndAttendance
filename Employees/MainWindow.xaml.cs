using Employees.ServiceReference1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security;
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
using WpfAnimatedGif;

namespace Employees
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        TimeSpan workedHours = new TimeSpan();
        TimeSpan breakHours = new TimeSpan();

        System.Windows.Threading.DispatcherTimer dispatcherTimer = new System.Windows.Threading.DispatcherTimer();
        private void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            // code goes here
            btnClose.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            dispatcherTimer.Stop();
        }

        private DPFP.Capture.Capture Capturer;

        void Instance_FingerprintScanned(object sender, FingerSannedEventArgs e)
        {
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    var controller = ImageBehavior.GetAnimationController(fingurePrint);
                    controller.Play();
                }
                catch (Exception)
                {
                    tryVertify();
                }
            }));
        }

        private void tryVertify()
        {
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                startTimer(20);
                BitmapSource ss = FingerprintCapturer.Process();
                if (FingerprintCapturer.Vertified)
                {
                    Vertify();
                    Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        //fingurePrint.Source = ss;
                        DockPanel.SetDock(spScanFingre, Dock.Left);
                    }));
                }
                else if (FingerprintCapturer.ConnectionError == true)
                {
                    MessageBox.Show("There is a problem with connection to the server please please check it and try again.");
                }
                else
                {
                    Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        mainLabel.Text = string.Format("Please Try Again ...");
                        var uri = new Uri("pack://application:,,,/images/finger_reader.gif");
                        var bitmap = new BitmapImage(uri);
                        ImageBehavior.SetAnimatedSource(fingurePrint, bitmap);
                        UnVertify();
                    }));
                }
                //Check if this fingerpring is not existed in the db
            }));
        }

        private void AnimationCompleted(object sender, RoutedEventArgs e)
        {
            tryVertify();
        }

        void calculateWorkHours()
        {
            workedHours = new TimeSpan();
            breakHours = new TimeSpan();
            IAttendance_Transaction checkedIn;
            IAttendance_Transaction checkedOut;
            IAttendance_Transaction stepIn = new IAttendance_Transaction();
            IAttendance_Transaction stepOut = new IAttendance_Transaction();
            IAttendance_Transaction lastItem = new IAttendance_Transaction();
            

            #region get the first checkIn today

            Service1Client empService = new Service1Client();
            List<IAttendance_Transaction> trans = empService.getAttendance_TransactionByNameDate(FingerprintCapturer.CurrEmployee.Id, DateTime.Now).ToList();
            List<IAttendance_Transaction> temp = trans.Where(s => s.Transaction_Type == Transaction_Type.Check_In).ToList();
            temp.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));
            checkedIn = temp.FirstOrDefault();
            lastItem = checkedIn;

            #endregion
            if (checkedIn != null)
            {
                #region get all trans after first chech in and sort thenm

                List<IAttendance_Transaction> nowtrans = trans.Where(s => s.Transaction_Date > checkedIn.Transaction_Date).ToList();
                nowtrans.Sort((a, b) => a.Transaction_Date.CompareTo(b.Transaction_Date));

                #endregion
                #region handle all today actions

                foreach (var item in nowtrans)
                {
                    if (item.Transaction_Type == Transaction_Type.Step_Out)
                    {
                        stepOut = item;
                        workedHours += stepOut.Transaction_Date - lastItem.Transaction_Date;
                        lastItem = item;
                    }
                    else if (item.Transaction_Type == Transaction_Type.Step_In)
                    {
                        stepIn = item;
                        breakHours += stepIn.Transaction_Date - lastItem.Transaction_Date;
                        lastItem = item;
                    }
                    else if (item.Transaction_Type == Transaction_Type.Check_Out)
                    {
                        checkedOut = item;
                        workedHours += checkedOut.Transaction_Date - lastItem.Transaction_Date;
                        lastItem = item;
                    }
                    else if (item.Transaction_Type == Transaction_Type.Check_In)
                    {
                        checkedIn = item;
                        //breakHours += checkedIn.Transaction_Date - lastItem.Transaction_Date;
                        lastItem = item;
                    }
                }

                #endregion
                if (lastItem != null && (lastItem.Transaction_Type != Transaction_Type.Check_Out))
                {
                    if (lastItem.Transaction_Type == Transaction_Type.Step_In || lastItem.Transaction_Type == Transaction_Type.Check_In)
                    {
                        workedHours += DateTime.Now - lastItem.Transaction_Date;
                    }
                    else if (lastItem.Transaction_Type == Transaction_Type.Step_Out)
                    {
                        breakHours += DateTime.Now - lastItem.Transaction_Date;
                    }
                }
            }
        }

        private void Vertify()
        {

            #region calculateWorkHours
            calculateWorkHours();
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    Service1Client empService = new Service1Client();
                    ststusDG.ItemsSource = empService.getAttendance_TransactionByNameDate(FingerprintCapturer.CurrEmployee.Id, DateTime.Now);
                    empService.Close();
                    txtWorkH.Text = string.Format("{0} Hours {1} Minutes {2} Seconds", workedHours.Hours, workedHours.Minutes, workedHours.Seconds);
                    txtBreakH.Text = string.Format("{0} Hours {1} Minutes {2} Seconds", breakHours.Hours, breakHours.Minutes, breakHours.Seconds);
                }
                catch (Exception)
                {
                }
            }));
            #endregion

            //Attendance_Transaction stepIn;
            //Attendance_Transaction stepOut;
            int chechedIn = 0;
            int chechedOut = 0;
            int countStepIn = 0;
            int countStepOut = 0;
            IAttendance_Transaction lastAction = null;
            try
            {
                Service1Client empService = new Service1Client();
                lastAction = empService.getLastAction(FingerprintCapturer.CurrEmployee.Id);
                chechedIn = empService.getCheckedIN(FingerprintCapturer.CurrEmployee.Id);
                chechedOut = empService.getCheckedOUT(FingerprintCapturer.CurrEmployee.Id);
                countStepIn = empService.getStepedINCount(FingerprintCapturer.CurrEmployee.Id);
                countStepOut = empService.getStepedOUTCount(FingerprintCapturer.CurrEmployee.Id);
                empService.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("There is a problem in connection to the server...");
            }


            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                mainLabel.Text = string.Format("{0} {1}", FingerprintCapturer.CurrEmployee.First_Name, FingerprintCapturer.CurrEmployee.Last_Name);
                //fingurePrint.Source = getImageFromBytearray(FingerprintCapturer.CurrEmployee.Image);
                if (FingerprintCapturer.CurrEmployee.Image != null)
                {
                    ImageBehavior.SetAnimatedSource(fingurePrint, getImageFromBytearray(FingerprintCapturer.CurrEmployee.Image));
                }
                else
                {
                    var uri = new Uri("pack://application:,,,/images/unknown-person.jpg");
                    var bitmap = new BitmapImage(uri);
                    ImageBehavior.SetAnimatedSource(fingurePrint, bitmap);
                }
                if (FingerprintCapturer.CurrEmployee.Is_Admin == true)
                {
                    adminMI.IsEnabled = true;
                    btnEmps.IsEnabled = true;
                }
                else
                {

                    adminMI.IsEnabled = false;
                    btnEmps.IsEnabled = true;
                }
                if (lastAction ==null || lastAction.Transaction_Type == Transaction_Type.Check_Out)
                {
                    btnCheckIn.Visibility = Visibility.Visible;
                    btnCheckOut.Visibility = Visibility.Hidden;
                    btnStepOut.Visibility = Visibility.Hidden;
                    btnStepIn.Visibility = Visibility.Hidden;
                }
                else if (lastAction.Transaction_Type == Transaction_Type.Check_In)
                {
                    btnCheckIn.Visibility = Visibility.Hidden;
                    btnCheckOut.Visibility = Visibility.Visible;
                    btnStepOut.Visibility = Visibility.Visible;
                    btnStepIn.Visibility = Visibility.Hidden;
                }
                else if (lastAction.Transaction_Type == Transaction_Type.Step_Out)
                {
                    btnCheckIn.Visibility = Visibility.Hidden;
                    btnCheckOut.Visibility = Visibility.Hidden;
                    btnStepOut.Visibility = Visibility.Hidden;
                    btnStepIn.Visibility = Visibility.Visible;
                }
                else if (lastAction.Transaction_Type == Transaction_Type.Step_In)
                {
                    btnCheckIn.Visibility = Visibility.Hidden;
                    btnCheckOut.Visibility = Visibility.Visible;
                    btnStepOut.Visibility = Visibility.Visible;
                    btnStepIn.Visibility = Visibility.Hidden;
                }
                spActions.Visibility = Visibility.Visible;
                infoSP.Visibility = Visibility.Visible;
            }));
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

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtDate.Text = DateTime.Now.ToLongDateString();
            Capturer = new DPFP.Capture.Capture();				// Create a capture operation.
            //adminMI.IsEnabled = false;
            if (null != Capturer)
            {
                Capturer.EventHandler = FingerprintCapturer.Instance;
            }
            FingerprintCapturer.Instance.FingerprintScanned += new EventHandler<FingerSannedEventArgs>(Instance_FingerprintScanned);
            UnVertify();
            try
            {
                Service1Client empService = new Service1Client();
                await empService.getEmployeesAsync();
                empService.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("There is a problem with connection to the server please please check it and try again.");
            }
        }

        private void UnVertify()
        {
            infoSP.Visibility = Visibility.Hidden;
            spActions.Visibility = Visibility.Hidden;
            //spProfile.Visibility = Visibility.Hidden;
            DockPanel.SetDock(spScanFingre, Dock.Top);
            adminMI.IsEnabled = false;
            btnEmps.IsEnabled = false;
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            dispatcherTimer.Stop();
            NewEmployee ne = new NewEmployee();
            ne.ShowDialog();
            startTimer(20);
        }

        private void btnCheckIn_Click(object sender, RoutedEventArgs e)
        {
            Service1Client empService = new Service1Client();
            empService.checkIn(FingerprintCapturer.CurrEmployee.Id);
            Vertify();
            empService.Close();
            startTimer(5);
            sendEmail(Transaction_Type.Check_In);
        }

        public static SecureString GetPassword(string clearPass = "REDACTED")
        {
            SecureString pass = new SecureString();
            for (int i = 0; i < clearPass.Length; i += 2)
            {
                pass.AppendChar(clearPass[i]);
            }
            return pass;
        }

        private void startTimer(int sec)
        {
            dispatcherTimer.Tick += new EventHandler(dispatcherTimer_Tick);
            dispatcherTimer.Interval = new TimeSpan(0, 0, sec);
            dispatcherTimer.Start();
        }

        private void btnCheckOut_Click(object sender, RoutedEventArgs e)
        {
            Service1Client empService = new Service1Client();
            empService.checkOut(FingerprintCapturer.CurrEmployee.Id);
            Vertify();
            empService.Close();
            startTimer(5);
            sendEmail(Transaction_Type.Check_Out);
        }

        private void btnStepOut_Click(object sender, RoutedEventArgs e)
        {
            Service1Client empService = new Service1Client();
            empService.stepOut(FingerprintCapturer.CurrEmployee.Id);
            Vertify();
            empService.Close();
            startTimer(5);
            sendEmail(Transaction_Type.Step_Out);
        }

        private void btnStepIn_Click(object sender, RoutedEventArgs e)
        {
            Service1Client empService = new Service1Client();
            empService.stepIn(FingerprintCapturer.CurrEmployee.Id);
            Vertify();
            empService.Close();
            startTimer(5);
            sendEmail(Transaction_Type.Step_In);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                mainLabel.Text = string.Format("Please Scan your fingure ...");
                var uri = new Uri("pack://application:,,,/images/finger_reader.gif");
                var bitmap = new BitmapImage(uri);
                ImageBehavior.SetAnimatedSource(fingurePrint, bitmap);
                UnVertify();
            }));
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            dispatcherTimer.Stop();
            attendance at = new attendance();
            at.ShowDialog();
            startTimer(20);
        }

        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            dispatcherTimer.Stop();
            EmployeesActions emps = new EmployeesActions();
            emps.ShowDialog();
            startTimer(20);
        }

        private void MenuItem_Click_3(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void MenuItem_Click_4(object sender, RoutedEventArgs e)
        {
            dispatcherTimer.Stop();
            fixAnAction fa = new fixAnAction();
            fa.ShowDialog();
            Vertify();
            startTimer(20);
        }

        private void btnExtend_Click(object sender, RoutedEventArgs e)
        {
        }

        private void sendEmail(Transaction_Type type)
        {
            System.Net.NetworkCredential SMTPUserInfo = new System.Net.NetworkCredential("REDACTED", GetPassword());
            string message = string.Format("{0} {1} had {2} at {3}", FingerprintCapturer.CurrEmployee.First_Name.ToUpper(), FingerprintCapturer.CurrEmployee.Last_Name.ToUpper(),type.ToString(), DateTime.Now);
            MailMessage mail = new MailMessage("REDACTED", FingerprintCapturer.CurrEmployee.Email, type.ToString(), message);
            //NetworkCredential auth = new NetworkCredential("REDACTED",secur
            SmtpClient client = new SmtpClient("mail.messagingengine.com", 587);
            client.EnableSsl = true;
            mail.IsBodyHtml = true;
            client.Credentials = SMTPUserInfo;
            client.Send(mail);
        }

        //public DataTable ConvertToDataTable<T>(IList<T> data)
        //{
        //    PropertyDescriptorCollection properties =
        //       TypeDescriptor.GetProperties(typeof(T));
        //    DataTable table = new DataTable();
        //    foreach (PropertyDescriptor prop in properties)
        //        table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
        //    foreach (T item in data)
        //    {
        //        DataRow row = table.NewRow();
        //        foreach (PropertyDescriptor prop in properties)
        //            row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
        //        table.Rows.Add(row);
        //    }
        //    return table;

        //}
    }
}
