using Employees.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

//using System.Windows.Media.Imaging;

namespace Employees
{
    public class FingerprintCapturer : DPFP.Capture.EventHandler
    {
        private static DPFP.Processing.Enrollment enroller;
        private static FingerprintCapturer instance;
        private static DPFP.Capture.Capture capturer;
        private static DPFP.Verification.Verification Verificator;
        private static DPFP.Sample sample;
        private static bool vertfied;
        private static IEmployee employee;
        private static bool connectionError = false;

        public static IEmployee CurrEmployee
        {
            get
            {
                return employee;
            }
        }
        public static bool ConnectionError
        {
            set
            {
                connectionError = value;
            }
            get
            {
                return connectionError;
            }
        }
        public static bool Vertified
        {
            set
            {
                vertfied = value;
            }
            get
            {
                return vertfied;
            }
        }
        public static FingerprintCapturer Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new FingerprintCapturer();
                }
                return instance;
            }
        }
        public static DPFP.Processing.Enrollment Enroller
        {
            set
            {
                enroller = value;
            }
            get
            {
                return enroller;
            }
        }
        public static DPFP.Capture.Capture Capturer
        {
            set
            {
                capturer = value;
            }
            get
            {
                return capturer;
            }
        }
        public static DPFP.Sample Sample
        {
            set
            {
                sample = value;
            }
            get
            {
                return sample;
            }
        }
        List<IEmployee> emps;
        System.Windows.Threading.DispatcherTimer dispatcherTimer = new System.Windows.Threading.DispatcherTimer();

        private void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            Service1Client empService = new Service1Client();
            emps = empService.getEmployees().ToList();
            empService.Close();
        }
        private void startTimer(int sec)
        {
            try
            {
                dispatcherTimer.Tick += new EventHandler(dispatcherTimer_Tick);
                dispatcherTimer.Interval = new TimeSpan(0, 0, sec);
                dispatcherTimer.Start();
            }
            catch (Exception)
            {
            }
        }

        public event EventHandler<FingerSannedEventArgs> FingerprintScanned;

        private FingerprintCapturer()
        {
            capturer = new DPFP.Capture.Capture();
            enroller = new DPFP.Processing.Enrollment();
            // Create an enrollment.
            capturer.EventHandler = this;
            capturer.StartCapture();
            //FingerprintCapturer.Instance.FingerprintScanned += new EventHandler<FingerSannedEventArgs>(Instance_FingerprintScanned);
        }

        public void Initialize()
        {
            startTimer(3 * 60);
        }

        private void Instance_FingerprintScanned(object sender, FingerSannedEventArgs e)
        {
            //throw new NotImplementedException();
        }
        protected static System.Drawing.Bitmap ConvertSampleToBitmap(DPFP.Sample Sample)
        {
            try
            {
                DPFP.Capture.SampleConversion Convertor = new DPFP.Capture.SampleConversion();	// Create a sample convertor.
                System.Drawing.Bitmap bitmap = null;												            // TODO: the size doesn't matter
                Convertor.ConvertToPicture(Sample, ref bitmap);									// TODO: return bitmap as a result
                return bitmap;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static BitmapSource Process()
        {
            // Draw fingerprint sample image.
            System.Drawing.Bitmap bitmap = ConvertSampleToBitmap(sample);
            BitmapSource ss = ToWpfBitmap(bitmap);
            return ss;
        }

        protected static BitmapSource ToWpfBitmap(System.Drawing.Bitmap bitmap)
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
                catch (Exception)
                {
                    return null;
                }
            }
        }

        public static DPFP.FeatureSet ExtractFeatures(DPFP.Sample Sample, DPFP.Processing.DataPurpose Purpose)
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
                employee = null;
                return null;
            }
        }

        public void OnComplete(object Capture, string ReaderSerialNumber, DPFP.Sample Sample)
        {
            employee = null;
            sample = Sample;
            if (FingerprintScanned != null)
            {
                DPFP.FeatureSet features = ExtractFeatures(Sample, DPFP.Processing.DataPurpose.Verification);
                DPFP.Verification.Verification.Result result = new DPFP.Verification.Verification.Result();
                Verificator = new DPFP.Verification.Verification();
                try
                {
                    if (emps == null)
                    {
                        Service1Client empService = new Service1Client();
                        emps = empService.getEmployees().ToList();
                        empService.Close();
                    }
                    connectionError = false;
                    foreach (var emp in emps)
                    {
                        using (MemoryStream fs = new MemoryStream(emp.FingurePrint))
                        {
                            DPFP.Template template = new DPFP.Template(fs);
                            Verificator.Verify(features, template, ref result);
                        }

                        if (result.Verified)
                        {
                            vertfied = true;
                            employee = emp;
                            break;
                            //VerificationForm
                        }
                        else
                        {
                            employee = null;
                            vertfied = false;
                        }
                    }
                    FingerprintScanned(this, new FingerSannedEventArgs() { Sample = Sample });
                }
                catch (Exception)
                {
                    connectionError = true;
                    employee = null;
                    FingerprintScanned(this, new FingerSannedEventArgs() { Sample = Sample });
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

    public class FingerSannedEventArgs : EventArgs
    {
        public DPFP.Sample Sample { get; set; }
    }
}
