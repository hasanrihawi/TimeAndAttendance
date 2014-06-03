using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;

namespace Lovatts.MouseBehaviours
{
    public class MouseBehaviour
    {
        #region KeyUp

        public static readonly DependencyProperty KeyUpCommandProperty =
            DependencyProperty.RegisterAttached("KeyUpCommand", typeof(ICommand), typeof(MouseBehaviour), new FrameworkPropertyMetadata(new PropertyChangedCallback(KeyUpCommandChanged)));

        private static void KeyUpCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            FrameworkElement element = (FrameworkElement)d;
            element.PreviewKeyUp += element_KeyUp;
        }

        private static void element_KeyUp(object sender, KeyEventArgs e)
        {
            FrameworkElement element = (FrameworkElement)sender;
            if (element != null)
            {
                ICommand command = GetKeyUpCommand((FrameworkElement)element);
                if (command != null)
                {
                    if (command != null)
                    {
                        if (((TextBox)sender).Name == "txtHour" && e.Key == Key.Up)
                        {
                            command.Execute("UpHour");
                        }
                        else if (((TextBox)sender).Name == "txtHour" && e.Key == Key.Down)
                        {
                            command.Execute("DownHour");
                        }
                        else if (((TextBox)sender).Name == "txtMin" && e.Key == Key.Up)
                        {
                            command.Execute("UpMin");
                        }
                        else if (((TextBox)sender).Name == "txtMin" && e.Key == Key.Down)
                        {
                            command.Execute("DownMin");
                        }
                    }
                }
            }
            e.Handled = true;
        }

        public static void SetKeyUpCommand(UIElement element, ICommand value)
        {
            element.SetValue(KeyUpCommandProperty, value);
        }

        public static ICommand GetKeyUpCommand(UIElement element)
        {
            return (ICommand)element.GetValue(KeyUpCommandProperty);
        }

        #endregion

        //#region KeyDown

        //public static readonly DependencyProperty KeyDownCommandProperty =
        //    DependencyProperty.RegisterAttached("KeyDownCommand", typeof(ICommand), typeof(MouseBehaviour), new FrameworkPropertyMetadata(new PropertyChangedCallback(KeyDownCommandChanged)));

        //private static void KeyDownCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        //{
        //    FrameworkElement element = (FrameworkElement)d;
        //    element.KeyDown += element_KeyDown;
        //    //element.KeyDown -= element_KeyDown;
        //}

        //private static void element_KeyDown(object sender, KeyEventArgs e)
        //{
        //    FrameworkElement element = (FrameworkElement)sender;
        //    if (element != null)
        //    {
        //        ICommand command = GetKeyDownCommand((FrameworkElement)element);
        //        command.Execute(e);
        //    }
        //    e.Handled = true;
        //}

        //public static void SetKeyDownCommand(UIElement element, ICommand value)
        //{
        //    element.SetValue(KeyDownCommandProperty, value);
        //}

        //public static ICommand GetKeyDownCommand(UIElement element)
        //{
        //    return (ICommand)element.GetValue(KeyDownCommandProperty);
        //}

        //#endregion

        //#region MouseWheel

        //public static readonly DependencyProperty MouseWheelCommandProperty =
        //    DependencyProperty.RegisterAttached("MouseWheelCommand", typeof(ICommand), typeof(MouseBehaviour), new FrameworkPropertyMetadata(new PropertyChangedCallback(MouseWheelCommandChanged)));

        //private static void MouseWheelCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        //{
        //    FrameworkElement element = (FrameworkElement)d;

        //    element.MouseWheel += new MouseWheelEventHandler(element_MouseWheel);
        //}

        //static void element_MouseWheel(object sender, MouseWheelEventArgs e)
        //{
        //    FrameworkElement element = (FrameworkElement)sender;
        //    if (element != null)
        //    {
        //        ICommand command = GetMouseWheelCommand((FrameworkElement)element);
        //        if (command != null)
        //        {
        //            command.Execute(e);
        //        }
        //    }
        //}

        //public static void SetMouseWheelCommand(UIElement element, ICommand value)
        //{
        //    element.SetValue(MouseWheelCommandProperty, value);
        //}

        //public static ICommand GetMouseWheelCommand(UIElement element)
        //{
        //    return (ICommand)element.GetValue(MouseWheelCommandProperty);
        //}

        //#endregion
    }
}