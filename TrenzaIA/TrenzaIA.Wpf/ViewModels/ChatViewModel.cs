using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using TrenzaIA.Wpf.Commands;
using TrenzaIA.Wpf.Helpers;
using TrenzaIA.Wpf.Views;

namespace TrenzaIA.Wpf.ViewModels
{
    public class ChatViewModel : BaseViewModel
    {
        // ── Colección de mensajes ligada al ItemsControl ──────────────────
        private readonly ObservableCollection<ChatMessage> _messages = new();

        // ── Servicio HTTP para OpenRouter ─────────────────────────────────
        private readonly OpenRouterService _openRouter = new();

        // ── Configuraciones locales de Gemini ─────────────────────────────
        private GeminiSettings _settings = new();

        private string _inputText = string.Empty;
        private bool _isSending;
        private bool _isNoApiKeyOverlayVisible;

        public ChatViewModel()
        {
            SendCommand = new RelayCommand(ExecuteSend, CanExecuteSend);
            SendSuggestedMessageCommand = new RelayCommand(ExecuteSendSuggested);

            // Escuchar cambios en la lista de mensajes para actualizar IsEmptyStateVisible
            _messages.CollectionChanged += (s, e) => OnPropertyChanged(nameof(IsEmptyStateVisible));

            LoadSettings();
            LoadChatHistory();
        }

        private void LoadChatHistory()
        {
            try
            {
                var history = ChatHistoryStore.LoadHistory();
                foreach (var msg in history)
                {
                    _messages.Add(msg);
                }
            }
            catch (Exception)
            {
                // Falla silenciosa
            }
        }

        public ObservableCollection<ChatMessage> Messages => _messages;

        public string InputText
        {
            get => _inputText;
            set
            {
                if (SetField(ref _inputText, value))
                {
                    // Forzar reevaluación del estado de los comandos cuando cambie el texto
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public bool IsSending
        {
            get => _isSending;
            set
            {
                if (SetField(ref _isSending, value))
                {
                    OnPropertyChanged(nameof(IsSendEnabled));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public bool IsNoApiKeyOverlayVisible
        {
            get => _isNoApiKeyOverlayVisible;
            set
            {
                if (SetField(ref _isNoApiKeyOverlayVisible, value))
                {
                    OnPropertyChanged(nameof(IsSendEnabled));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public bool IsEmptyStateVisible => _messages.Count == 0;

        public bool IsSendEnabled => !_isSending && !_isNoApiKeyOverlayVisible;

        public ICommand SendCommand { get; }

        public ICommand SendSuggestedMessageCommand { get; }

        private void LoadSettings()
        {
            _settings = GeminiSettingsStore.Load();
            
            // Configurar el servicio con la configuración activa
            _openRouter.Configure(_settings.ApiKey, _settings.Model, _settings.SystemPrompt);

            // Mostrar el overlay de advertencia si la clave API está vacía
            IsNoApiKeyOverlayVisible = string.IsNullOrWhiteSpace(_settings.ApiKey);
        }

        private bool CanExecuteSend(object? parameter)
        {
            return !string.IsNullOrWhiteSpace(InputText) && IsSendEnabled;
        }

        private async void ExecuteSend(object? parameter)
        {
            var text = InputText.Trim();
            if (string.IsNullOrEmpty(text)) return;

            // Limpiar input y establecer estado de envío
            InputText = string.Empty;
            IsSending = true;

            // Agregar y guardar mensaje del usuario
            var userTimestamp = DateTime.Now;
            _messages.Add(new ChatMessage
            {
                Role = "user",
                Content = text,
                Time = userTimestamp.ToString("hh:mm tt")
            });
            ChatHistoryStore.SaveMessage("user", text, userTimestamp);

            // Mostrar indicador de escritura
            var typing = new ChatMessage { Role = "typing" };
            _messages.Add(typing);

            try
            {
                // Historial para enviar a Gemini (sin el "typing")
                var history = _messages
                    .Where(m => m.Role == "user" || m.Role == "assistant")
                    .Select(m => new ApiMessage { role = m.Role, content = m.Content })
                    .ToList();

                var reply = await _openRouter.SendMessageAsync(history);

                _messages.Remove(typing);

                // Agregar y guardar respuesta del asistente (bot)
                var replyTimestamp = DateTime.Now;
                _messages.Add(new ChatMessage
                {
                    Role = "assistant",
                    Content = reply,
                    Time = replyTimestamp.ToString("hh:mm tt")
                });
                ChatHistoryStore.SaveMessage("assistant", reply, replyTimestamp);
            }
            catch (Exception ex)
            {
                _messages.Remove(typing);
                _messages.Add(new ChatMessage
                {
                    Role = "assistant",
                    Content = $"⚠️ Error al conectar: {ex.Message}",
                    Time = DateTime.Now.ToString("hh:mm tt")
                });
            }
            finally
            {
                IsSending = false;
            }
        }

        private void ExecuteSendSuggested(object? parameter)
        {
            if (parameter is string suggestedText && !string.IsNullOrWhiteSpace(suggestedText))
            {
                InputText = suggestedText;
                if (CanExecuteSend(null))
                {
                    ExecuteSend(null);
                }
            }
        }
    }
}
