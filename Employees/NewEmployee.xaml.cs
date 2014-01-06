using Employees.ServiceReference1;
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

namespace Employees
{
    /// <summary>
    /// Interaction logic for NewEmployee.xaml
    /// </summary>
    public partial class NewEmployee : Window
    {
        public string imagefileName = string.Empty;
        private DPFP.Capture.Capture Capturer;
        public NewEmployee()
        {
            InitializeComponent();
            Enroller = new DPFP.Processing.Enrollment();
        }

        private DPFP.Processing.Enrollment Enroller;
        void Instance_FingerprintScanned(object sender, FingerSannedEventArgs e)
        {
            BitmapSource ss = FingerprintCapturer.Process();
            Application.Current.Dispatcher.BeginInvoke(new Action(() => { scanedpic.Source = ss; }));
            if (FingerprintCapturer.Vertified)
            {
                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    neededtxt.Text = string.Format("you are already exists in database ...");
                }));
            }
            else
            {
                DPFP.FeatureSet features = FingerprintCapturer.ExtractFeatures(FingerprintCapturer.Sample, DPFP.Processing.DataPurpose.Enrollment);
                // Check quality of the sample and add to enroller if it's good
                if (features != null) try
                    {
                        //MakeReport("The fingerprint feature set was created.");
                        try
                        {
                            Enroller.AddFeatures(features);		// Add feature set to template.
                        }
                        catch (Exception)
                        {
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
                            neededtxt.Text = string.Format("Fingure Print Samples Needed {0}", Enroller.FeaturesNeeded);
                        }));
                        // Check if template has been created.
                        switch (Enroller.TemplateStatus)
                        {
                            case DPFP.Processing.Enrollment.Status.Ready:	// report success and stop capturing
                                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    neededtxt.Text = string.Format("Ready");
                                    addEmpBtn.IsEnabled = true;
                                }));
                                //OnTemplate(Enroller.Template);
                                //SetPrompt("Click Close, and then click Fingerprint Verification.");
                                //Stop();
                                break;

                            case DPFP.Processing.Enrollment.Status.Failed:	// report failure and restart capturing
                                //Enroller.Clear();
                                //Stop();
                                //UpdateStatus();
                                //OnTemplate(null);
                                //Start();
                                break;
                        }
                    }
            }
            //Check if this fingerpring is not existed in the db

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            empTypecb.ItemsSource = Enum.GetValues(typeof(Employee_Type));
            empTypecb.SelectedIndex = 0;
            Capturer = new DPFP.Capture.Capture();				// Create a capture operation.
            if (null != Capturer)
            {
                Capturer.EventHandler = FingerprintCapturer.Instance;
            }
            FingerprintCapturer.Instance.FingerprintScanned += new EventHandler<FingerSannedEventArgs>(Instance_FingerprintScanned);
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

        private void addEmpBtn_Click(object sender, RoutedEventArgs e)
        {
            byte[] temp = Enroller.Template.Bytes;
            byte[] prfileImage = null;
            if (imagefileName != string.Empty)
            {
                BitmapImage bmimg = new BitmapImage(new Uri(imagefileName));
                prfileImage = getByteArrayFromImage(bmimg);
            }
            try
            {
                Service1Client empService = new Service1Client();
                empService.Enroll(temp, firstNametb.Text, lastNametb.Text, emailtb.Text, DateTime.Now, true, DateTime.Now.AddYears(100), (Employee_Type)empTypecb.SelectedItem, Convert.ToInt32(0), false, prfileImage);
                empService.Close();
                MessageBox.Show("Saved");
            }
            catch (Exception)
            {
                MessageBox.Show("There is a problem with connection to the server please please check it and try again.");
            }
            //FingerprintCapturer.Enroll(temp, firstNametb.Text, lastNametb.Text, emailtb.Text, DateTime.Now, true, DateTime.Now.AddYears(100), (Employee_Type)empTypecb.SelectedItem, Convert.ToInt32(0), false, prfileImage);
            this.Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JPEG Files (*.jpeg)|*.jpeg|PNG Files (*.png)|*.png|JPG Files (*.jpg)|*.jpg|GIF Files (*.gif)|*.gif";
            dialog.Title = "Please select an image file to encrypt.";
            if (dialog.ShowDialog().Value == true)
            {
                imagefileName = dialog.FileName;
                empImage.Source = new BitmapImage(new Uri(imagefileName));
            }

        }
    } 
}
