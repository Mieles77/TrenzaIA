using System.Windows.Controls;
using System.Windows.Input;
using TrenzaIA.Wpf.ViewModels;

namespace TrenzaIA.Wpf
{
    public partial class ChatPage : Page
    {
        public ChatPage()
        {
            InitializeComponent();
            var vm = new ChatViewModel();
            DataContext = vm;

            // Automatizar scroll al final al recibir nuevos mensajes (responsabilidad de la vista)
            vm.Messages.CollectionChanged += (s, e) => ScrollToBottom();
        }

        private void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                var vm = DataContext as ChatViewModel;
                if (vm != null && vm.SendCommand.CanExecute(null))
                {
                    vm.SendCommand.Execute(null);
                }
            }
        }

        private void ScrollToBottom()
        {
            MessagesScroll.UpdateLayout();
            MessagesScroll.ScrollToBottom();
        }
    }
}