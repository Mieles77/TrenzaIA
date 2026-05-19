using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TrenzaIA.Wpf
{
    /// <summary>
    /// Lógica de interacción para ChatPage.xaml
    /// </summary>
    public partial class ChatPage : Page
    {
        public ChatPage()
        {
            InitializeComponent();

            // Clear placeholder on focus
            InputBox.GotFocus += (s, e) =>
            {
                if (InputBox.Text == "Escribe tu pregunta...")
                {
                    InputBox.Text = "";
                    InputBox.Foreground = new SolidColorBrush(Color.FromRgb(17, 24, 39));
                }
            };

            InputBox.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(InputBox.Text))
                {
                    InputBox.Text = "Escribe tu pregunta...";
                    InputBox.Foreground = new SolidColorBrush(Color.FromRgb(156, 163, 175));
                }
            };

            // Send on Enter
            InputBox.KeyDown += (s, e) =>
            {
                if (e.Key == System.Windows.Input.Key.Enter)
                    SendMessage();
            };
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            SendMessage();
        }

        private void SendMessage()
        {
            var text = InputBox.Text.Trim();
            if (string.IsNullOrEmpty(text) || text == "Escribe tu pregunta...")
                return;

            // Reset input
            InputBox.Text = "";
            InputBox.Foreground = new SolidColorBrush(Color.FromRgb(17, 24, 39));

            // Here you would add the message bubble to the ScrollViewer's StackPanel
            // and call your AI backend. For now, this is the hook point.
            MessageBox.Show($"Mensaje enviado: {text}", "Chat", MessageBoxButton.OK,
                            MessageBoxImage.Information);
        }
    }
}