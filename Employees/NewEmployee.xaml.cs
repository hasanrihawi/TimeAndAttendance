using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Imaging;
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
using Employees.ServiceReference1;
using TAA;

namespace Employees
{
    /// <summary>
    /// Interaction logic for NewEmployee.xaml
    /// </summary>
    public partial class NewEmployee : Window, DPFP.Capture.EventHandler, INotifyPropertyChanged
    {
        public string imagefileName = string.Empty;
        public DPFP.Capture.Capture Capturer;
        DPFP.Sample sample;
        private DPFP.Processing.Enrollment Enroller;

        protected void NotifyPropertyChanged(String propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        public NewEmployee(NewEmployeeViewModel _viewModel)
        {
            InitializeComponent();
            Enroller = new DPFP.Processing.Enrollment();
            Capturer = new DPFP.Capture.Capture();
            Capturer.EventHandler = this;
            Capturer.StartCapture();
        }

        private bool ready = false;
        public bool Ready
        {
            get
            {
                return ready;
            }
            set
            {
                ready = value;
                NotifyPropertyChanged("Ready");
            }
        }

        private int neededSamples = 4;
        public int NeededSamples
        {
            get
            {
                return this.neededSamples;
            }
            set
            {
                if (value != this.neededSamples)
                {
                    this.neededSamples = value;
                    NotifyPropertyChanged("NeededSamples");
                }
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



        protected BitmapSource ToWpfBitmap(System.Drawing.Bitmap bitmap)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                try
                {
                    bitmap.Save(stream, ImageFormat.Bmp);
                    stream.Position = 0;
                    BitmapImage result = new BitmapImage();
                    result.BeginInit();
                    // According to MSDN, "The default OnDemand cache option retains access to the stream until the image is needed."
                    // Force the bitmap to load right now so we can dispose the stream.
                    result.CacheOption = BitmapCacheOption.OnLoad;
                    result.StreamSource = stream;
                    result.EndInit();
                    result.Freeze();
                    return result;
                }
                catch (Exception ex)
                {
                    Log.Instance.ErrorException("NewEmployee_ToWpfBitmap", ex);
                    return null;
                }
            }
        }
        protected System.Drawing.Bitmap ConvertSampleToBitmap(DPFP.Sample Sample)
        {
            try
            {
                DPFP.Capture.SampleConversion Convertor = new DPFP.Capture.SampleConversion();	// Create a sample convertor.
                System.Drawing.Bitmap bitmap = null;												            // TODO: the size doesn't matter
                Convertor.ConvertToPicture(Sample, ref bitmap);									// TODO: return bitmap as a result
                return bitmap;
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("NewEmployee_ConvertSampleToBitmap", ex);
                return null;
            }
        }

        public BitmapSource Process()
        {
            // Draw fingerprint sample image.
            System.Drawing.Bitmap bitmap = ConvertSampleToBitmap(sample);
            BitmapSource ss = ToWpfBitmap(bitmap);
            return ss;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            empTypecb.ItemsSource = Enum.GetValues(typeof(Employee_Type));
            empTypecb.SelectedIndex = 0;
            Capturer = new DPFP.Capture.Capture();				// Create a capture operation.
            //MainWindow scanOperation = new MainWindow();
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
            try
            {
                byte[] temp = Enroller.Template.Bytes;
                byte[] prfileImage = null;
                if (imagefileName != string.Empty)
                {
                    BitmapImage bmimg = new BitmapImage(new Uri(imagefileName));
                    prfileImage = getByteArrayFromImage(bmimg);
                }
                Service1Client empService = new Service1Client();
                empService.Enroll(temp, firstNametb.Text, lastNametb.Text, emailtb.Text, DateTime.Now, true, DateTime.Now.AddYears(100), (Employee_Type)empTypecb.SelectedItem, Convert.ToInt32(0), false, prfileImage);
                empService.Close();
                MessageBox.Show("successfully registered.");
                this.Close();
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("NewEmployee_addEmpBtn_Click", ex);
                MessageBox.Show("There was a problem please try again.");
            }
            //FingerprintCapturer.Enroll(temp, firstNametb.Text, lastNametb.Text, emailtb.Text, DateTime.Now, true, DateTime.Now.AddYears(100), (Employee_Type)empTypecb.SelectedItem, Convert.ToInt32(0), false, prfileImage);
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
                empImage.Source = new BitmapImage(new Uri(imagefileName));
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;

        public void OnComplete(object Capture, string ReaderSerialNumber, DPFP.Sample Sample)
        {
            sample = Sample;
            BitmapSource ss = Process();
            //Application.Current.Dispatcher.BeginInvoke(new Action(() => { scanedpic.Source = ss; }));
            if (tryVertify())
            {
                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    Samplestxt.Text = string.Format("you are already exists in database ...");
                }));
            }
            else
            {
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
                                Samplestxt.Text = string.Format("Scan the same fingre please ...");
                            }));
                        }
                    }
                    finally
                    {
                        //UpdateStatus();
                        Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            NeededSamples = Convert.ToInt32(Enroller.FeaturesNeeded);
                            Samplestxt.Text = "Finger Print Samples Needed:";
                        }));
                        // Check if template has been created.
                        switch (Enroller.TemplateStatus)
                        {
                            case DPFP.Processing.Enrollment.Status.Ready:	// report success and stop capturing
                                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    Samplestxt.Text = string.Empty;
                                    btnaddAttend.IsEnabled = true;
                                }));
                                break;

                            case DPFP.Processing.Enrollment.Status.Failed:	// report failure and restart capturing
                                break;
                        }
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
