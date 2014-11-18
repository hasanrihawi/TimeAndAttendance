using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TAA;

namespace Employees
{
    /// <summary>
    /// Interaction logic for StandByScreen.xaml
    /// </summary>
    public partial class StandByScreen : UserControl
    {

        Storyboard initialAnimationBoard = new Storyboard();

        public bool isAnimationDone=false;
        System.Windows.Threading.DispatcherTimer dispatcherTimer = new System.Windows.Threading.DispatcherTimer();
        WatchClass watchClass;


        public StandByScreen()
        {
            InitializeComponent();
            StartInitialAnimation();
            watchClass = new WatchClass();
            this.DataContext = watchClass;
            dispatcherTimer.Tick += new EventHandler(dispatcherTimer_Tick);
            dispatcherTimer.Interval = new TimeSpan(0, 0, 1);
            dispatcherTimer.Start();
        }

        public void StartUnvertifedAnimation()
        {
            Storyboard unvertiviedAnimationBoard = new Storyboard();

            ColorAnimation redAnimation = new ColorAnimation((Color)ColorConverter.ConvertFromString("#24605b"), (Color)ColorConverter.ConvertFromString("#E84D65"), TimeSpan.FromSeconds(0.4));
            unvertiviedAnimationBoard.Children.Add(redAnimation);
            Storyboard.SetTarget(redAnimation, fingerPrint);
            Storyboard.SetTargetProperty(redAnimation, new PropertyPath("(Shape.Fill).(SolidColorBrush.Color)"));
            unvertiviedAnimationBoard.AutoReverse = true;
            unvertiviedAnimationBoard.Completed += unvertiviedAnimationBoard_Completed;
            unvertiviedAnimationBoard.Begin();
        }

        void unvertiviedAnimationBoard_Completed(object sender, EventArgs e)
        {
            StartInitialAnimation();
        }



        public void StartInitialAnimation()
        {
            initialAnimationBoard = new Storyboard();
            DoubleAnimation animHeight;
            DoubleAnimation animWidth;
            fingerPrint.Fill = (SolidColorBrush)(new BrushConverter().ConvertFrom("#ffffff"));
            animHeight = new DoubleAnimation(fingerPrint.Height, fingerPrint.Height + 50, TimeSpan.FromSeconds(1));

            animWidth = new DoubleAnimation(fingerPrint.Width, fingerPrint.Width + 50, TimeSpan.FromSeconds(1));

            initialAnimationBoard.Children.Add(animHeight);
            initialAnimationBoard.Children.Add(animWidth);

            Storyboard.SetTarget(animHeight, fingerPrint);
            Storyboard.SetTarget(animWidth, fingerPrint);
            Storyboard.SetTargetProperty(animHeight, new PropertyPath("(Height)"));
            Storyboard.SetTargetProperty(animWidth, new PropertyPath("(Width)"));
            initialAnimationBoard.RepeatBehavior = RepeatBehavior.Forever;
            initialAnimationBoard.AutoReverse = true;
            initialAnimationBoard.SpeedRatio = 1.2;

            initialAnimationBoard.Begin();    
        }

        public void StopInitialAnimation()
        {
            initialAnimationBoard.Stop();
        }

        public void StartPressedAnimation()
        {
            var standByAnimation = (Storyboard)TryFindResource("OnLoaded1");
            if (standByAnimation != null)
                standByAnimation.Begin();
        }

        public void StopPressedAnimation()
        {
            var standByAnimation = (Storyboard)TryFindResource("OnLoaded1");
            if (standByAnimation != null)
                standByAnimation.Stop();
        }

        private void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                watchClass.Date = DateTime.Now;
            }
            catch (Exception ex)
            {
                Log.Instance.ErrorException("dispatcherTimer_Tick", ex);
            }
        }
    }

    public class WatchClass : ViewModelBase
    {
        private DateTime date;
        public DateTime Date
        {
            get
            {
                return date;
            }
            set
            {
                date = value;
                raisePropertyChanged("Date");
                raisePropertyChanged("DayName");
                raisePropertyChanged("ShortDate");
                raisePropertyChanged("TimeString");
                raisePropertyChanged("TimeAmPm");
            }
        }

        public String DayName
        {
            get
            {
                return DateTime.Now.DayOfWeek.ToString();
            }
        }

        public string ShortDate
        {
            get
            {
                return string.Format("{0},{1}", DateTime.Now.Day, CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(DateTime.Now.Month));
            }
        }

        public string TimeString
        {
            get
            {
                return string.Format("{0:hh:mm:ss tt}", DateTime.Now).Split(' ')[0].Trim();
            }
        }

        public string TimeAmPm
        {
            get
            {
                return string.Format("{0:hh:mm:ss tt}", DateTime.Now).Split(' ')[1].Trim();
            }
        }

    }
}
