using Employees.ServiceReference1;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using TAA;

namespace Employees
{
    /// <summary>
    /// Interaction logic for employeeDetails.xaml
    /// </summary>
    public partial class employeeDetails : Window, DPFP.Capture.EventHandler, INotifyPropertyChanged
    {
        IEmployee emp;
        IEmployee loggedEmployee;
        public string imagefileName = string.Empty;
        private DPFP.Capture.Capture Capturer;
        DPFP.Sample sample;
        private DPFP.Processing.Enrollment Enroller;

        public employeeDetails(IEmployee _loggedEmployee, IEmployee _emp)
        {
            InitializeComponent();
            emp = _emp;
            loggedEmployee = _loggedEmployee;
            Enroller = new DPFP.Processing.Enrollment();
            Capturer = new DPFP.Capture.Capture();
            Capturer.EventHandler = this;
            Capturer.StartCapture();
        }

        protected void NotifyPropertyChanged(String propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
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
            //IEmployee emp = employee;
            firstNametb.Text = emp.First_Name;
            lastNametb.Text = emp.Last_Name;
            emailtb.Text = emp.Email;
            empTypecb.ItemsSource = Enum.GetValues(typeof(Employee_Type));
            empTypecb.SelectedItem = (Employee_Type)emp.Employee_Type;
            startDateDP.SelectedDate = emp.Start_Date;
            isActivechb.IsChecked = emp.Is_Active;
            isAdminchb.IsChecked = emp.Is_Admin;
            profileImage.Source = getImageFromBytearray(emp.Image);
            if (loggedEmployee.Is_Admin == true)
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

        public DPFP.FeatureSet ExtractFeatures(DPFP.Sample Sample, DPFP.Processing.DataPurpose Purpose)
        {
            try
            {
                DPFP.Processing.FeatureExtraction Extractor = new DPFP.Processing.FeatureExtraction();	// Create a feature extractor
                DPFP.Capture.CaptureFeedback feedback = DPFP.Capture.CaptureFeedback.None;
                DPFP.FeatureSet features = new DPFP.FeatureSet();
                Extractor.CreateFeatureSet(Sample, Purpose, ref feedback, ref features);			// TODO: return features as a result?
                if (feedback == DPFP.Capture.CaptureFeedback.Good)
                    return features;
                else
                    return null;
            }
            catch (Exception)
            {
                return null;
            }
        }
        private bool tryVertify()
        {
            DPFP.FeatureSet features = ExtractFeatures(sample, DPFP.Processing.DataPurpose.Verification);
            DPFP.Verification.Verification.Result result = new DPFP.Verification.Verification.Result();
            DPFP.Verification.Verification Verificator = new DPFP.Verification.Verification();
            try
            {
                Service1Client empService = new Service1Client();
                List<IEmployee> emps = empService.getEmployees().ToList();
                empService.Close();
                foreach (var emp in emps)
                {
                    using (MemoryStream fs = new MemoryStream(emp.FingurePrint))
                    {
                        DPFP.Template template = new DPFP.Template(fs);
                        Verificator.Verify(features, template, ref result);
                    }

                    if (result.Verified)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("NewEmployee_tryVertify", ex);
            }
            return false;
        }

        private void Instance_FingerprintScanned(object sender, FingerSannedEventArgs _sample)
        {


        }

        private void changeFingerPrintBtn_Click(object sender, RoutedEventArgs e)
        {
            if (changeFingerPrintBtn.IsChecked == true)
            {
                neededtxt.Visibility = Visibility.Visible;
                Enroller = new DPFP.Processing.Enrollment();
                Capturer = new DPFP.Capture.Capture();
                //MainWindow.FingerprintScanned += new EventHandler<FingerSannedEventArgs>(Instance_FingerprintScanned);
                //neededtxt.Text = string.Format("Finger Print Samples Needed {0}", Enroller.FeaturesNeeded);
            }
            else
            {
                neededtxt.Visibility = Visibility.Hidden;
                Enroller = new DPFP.Processing.Enrollment();
                neededtxt.Text = string.Format("Finger Print Samples Needed {0}", Enroller.FeaturesNeeded);
            }

        }

        private void btnUpdateEmployee_Click(object sender, RoutedEventArgs e)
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
                if (Enroller != null)
                {
                    try
                    {
                        byte[] fingerprint = Enroller.Template.Bytes;
                        empService.updateEmployeeInformation(emp.Id, firstNametb.Text, lastNametb.Text, emailtb.Text, startDateDP.SelectedDate.Value, isActivechb.IsChecked.Value, emp.Deactivate_Date, prfileImage, fingerprint, (Employee_Type)empTypecb.SelectedItem, emp.Salary, isAdminchb.IsChecked.Value);
                    }
                    catch (Exception)
                    {
                        empService.updateEmployeeInformation(emp.Id, firstNametb.Text, lastNametb.Text, emailtb.Text, startDateDP.SelectedDate.Value, isActivechb.IsChecked.Value, emp.Deactivate_Date, prfileImage, emp.FingurePrint, (Employee_Type)empTypecb.SelectedItem, emp.Salary, isAdminchb.IsChecked.Value);
                    }
                }
                else
                {
                    empService.updateEmployeeInformation(emp.Id, firstNametb.Text, lastNametb.Text, emailtb.Text, startDateDP.SelectedDate.Value, isActivechb.IsChecked.Value, emp.Deactivate_Date, prfileImage, emp.FingurePrint, (Employee_Type)empTypecb.SelectedItem, emp.Salary, isAdminchb.IsChecked.Value);

                }
                string message = string.Format("{0} {1} has updated.", emp.First_Name, emp.Last_Name);
                empService.Close();
                MessageBox.Show(message);
                this.Close();
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("employeeDetails_UpdateEmployee", ex);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public void OnComplete(object Capture, string ReaderSerialNumber, DPFP.Sample Sample)
        {
            sample = Sample;
            DPFP.FeatureSet features = ExtractFeatures(Sample, DPFP.Processing.DataPurpose.Enrollment);
            // Check quality of the sample and add to enroller if it's good
            if (features != null) try
                {
                    //MakeReport("The fingerprint feature set was created.");
                    try
                    {
                        Enroller.AddFeatures(features);		// Add feature set to template.
                    }
                    catch (Exception ex)
                    {
                        Log.Instance.ErrorException("NewEmployee_AddFeatures", ex);
                        Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            neededtxt.Text = string.Format("Scan the same fingre please ...");
                        }));
                    }
                }
                finally
                {
                    //UpdateStatus();
                    Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        neededtxt.Text = string.Format("Finger Print Samples Needed {0}", Enroller.FeaturesNeeded);
                    }));
                    // Check if template has been created.
                    switch (Enroller.TemplateStatus)
                    {
                        case DPFP.Processing.Enrollment.Status.Ready:	// report success and stop capturing
                            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                neededtxt.Text = string.Format("Ready");
                                btnUpdateEmployee.IsEnabled = true;
                                //CancelNewFingerPrintBtn.Visibility = Visibility.Visible;
                            }));
                            break;

                        case DPFP.Processing.Enrollment.Status.Failed:	// report failure and restart capturing
                            break;
                    }
                }
        }

        public void OnFingerGone(object Capture, string ReaderSerialNumber)
        {
        }

        public void OnFingerTouch(object Capture, string ReaderSerialNumber)
        {
        }

        public void OnReaderConnect(object Capture, string ReaderSerialNumber)
        {
        }

        public void OnReaderDisconnect(object Capture, string ReaderSerialNumber)
        {
        }

        public void OnSampleQuality(object Capture, string ReaderSerialNumber, DPFP.Capture.CaptureFeedback CaptureFeedback)
        {
        }
    }
}
