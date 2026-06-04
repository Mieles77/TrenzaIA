using System.Windows;

namespace TrenzaIA.Wpf.Views
{
    public partial class TrenzaMessageBox : Window
    {
        public TrenzaMessageBox(string message, string title, bool showCancelButton)
        {
            InitializeComponent();
            TxtMessage.Text = message;
            TxtTitle.Text = title;
            if (showCancelButton)
            {
                BtnCancel.Visibility = Visibility.Visible;
                BtnOk.Content = "Sí";
                BtnCancel.Content = "No";
            }
            else
            {
                BtnCancel.Visibility = Visibility.Collapsed;
                BtnOk.Content = "Aceptar";
            }

            // Allow dragging the window from any point
            MouseLeftButtonDown += (s, e) => {
                if (e.ButtonState == System.Windows.Input.MouseButtonState.Pressed)
                    DragMove();
            };
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        public static bool Show(Window? owner, string message, string title = "TrenzaIA", bool confirmMode = false)
        {
            var msgBox = new TrenzaMessageBox(message, title, confirmMode);
            if (owner != null && owner.IsVisible)
            {
                msgBox.Owner = owner;
            }
            else if (Application.Current.MainWindow != null && Application.Current.MainWindow.IsVisible)
            {
                msgBox.Owner = Application.Current.MainWindow;
            }

            var result = msgBox.ShowDialog();
            return result == true;
        }
    }
}
