using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace Employees
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App() :base()
        {
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(AppDispatcherUnhandledException);
        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            //this.DispatcherUnhandledException += new DispatcherUnhandledExceptionEventHandler(AppDispatcherUnhandledException);
        }

        private void AppDispatcherUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            ShowUnhandeledException(e);
            Log.Instance.ErrorException("AppDispatcherUnhandledException", (Exception)e.ExceptionObject);  
        }

        void ShowUnhandeledException(UnhandledExceptionEventArgs e)
        {
            //e.Handled = true;
            //string errorMessage = string.Format("An application error occurred.",
            //e.Exception.Message + (e.Exception.InnerException != null ? "\n" +
            //e.Exception.InnerException.Message : null));
            //MessageBox.Show("Application Error {0}", ((Exception)e.ExceptionObject).Message);
            Application.Current.Shutdown();
        }
    }
}
