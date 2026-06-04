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

        // ── Configuraciones locales de Groq ───────────────────────────────
        private GroqSettings _settings = new();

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
                    AddMessageOrSplit(msg.Role, msg.Content, msg.Time, msg.Timestamp);
                }
            }
            catch (Exception)
            {
                // Falla silenciosa
            }
        }

        private void AddMessageOrSplit(string role, string content, string time, DateTime? timestamp = null)
        {
            var actualTimestamp = timestamp ?? DateTime.Now;

            if (role == "assistant")
            {
                int startIndex = content.IndexOf("[SIMULADOR_PREGUNTA]");
                int endIndex = content.IndexOf("[/SIMULADOR_PREGUNTA]");
                if (startIndex >= 0 && endIndex > startIndex)
                {
                    var prefix = content.Substring(0, startIndex).Trim();
                    var block = content.Substring(startIndex, endIndex + "[/SIMULADOR_PREGUNTA]".Length - startIndex);
                    var suffix = content.Substring(endIndex + "[/SIMULADOR_PREGUNTA]".Length).Trim();

                    if (!string.IsNullOrWhiteSpace(prefix))
                    {
                        _messages.Add(new ChatMessage
                        {
                            Role = "assistant",
                            Content = prefix,
                            Time = time,
                            Timestamp = actualTimestamp
                        });
                    }

                    var simulatorMsg = ChatMessage.ParseSimulatorBlock(block, time, actualTimestamp);
                    simulatorMsg.AnswerSelected += (m) =>
                    {
                        ChatHistoryStore.SaveAllHistory(_messages);
                    };
                    _messages.Add(simulatorMsg);

                    if (!string.IsNullOrWhiteSpace(suffix))
                    {
                        _messages.Add(new ChatMessage
                        {
                            Role = "assistant",
                            Content = suffix,
                            Time = time,
                            Timestamp = actualTimestamp
                        });
                    }
                    return;
                }

                var tempMsg = new ChatMessage { Role = role, Content = content, Time = time, Timestamp = actualTimestamp };
                if (tempMsg.HasVideo)
                {
                    var match = System.Text.RegularExpressions.Regex.Match(content, 
                        @"(https?://)?(www\.)?(youtube\.com/watch\?v=|youtu\.be/|youtube\.com/embed/|youtube\.com/shorts/)([a-zA-Z0-9_-]{11})[^\s]*",
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    
                    var youtubeUrl = match.Success ? match.Value : content;
                    var displayContent = tempMsg.DisplayContent;

                    if (!string.IsNullOrWhiteSpace(displayContent) && displayContent != "Aquí tienes un video explicativo:")
                    {
                        _messages.Add(new ChatMessage
                        {
                            Role = "assistant",
                            Content = displayContent,
                            Time = time,
                            Timestamp = actualTimestamp
                        });
                    }

                    _messages.Add(new ChatMessage
                    {
                        Role = "video",
                        Content = youtubeUrl,
                        Time = time,
                        Timestamp = actualTimestamp
                    });
                    return;
                }
            }

            var newMsg = new ChatMessage
            {
                Role = role,
                Content = content,
                Time = time,
                Timestamp = actualTimestamp
            };

            if (role == "question_simulator")
            {
                newMsg.AnswerSelected += (m) =>
                {
                    ChatHistoryStore.SaveAllHistory(_messages);
                };
            }

            _messages.Add(newMsg);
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
            _settings = GroqService.Load();
            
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
                Time = userTimestamp.ToString("hh:mm tt"),
                Timestamp = userTimestamp
            });
            ChatHistoryStore.SaveMessage("user", text, userTimestamp);

            // Mostrar indicador de escritura
            var typing = new ChatMessage { Role = "typing", Timestamp = DateTime.Now };
            _messages.Add(typing);

            try
            {
                // Historial para enviar a Gemini (sin el "typing", incluyendo video y simulador)
                var history = _messages
                    .Where(m => m.Role == "user" || m.Role == "assistant" || m.Role == "video" || m.Role == "question_simulator")
                    .Select(m => new ApiMessage 
                    { 
                        role = m.Role == "user" ? "user" : "assistant", 
                        content = m.Content 
                    })
                    .ToList();

                var reply = await _openRouter.SendMessageAsync(history);

                // Integración de la API de YouTube para reemplazar videos alucinados por reales
                var youtubeRegex = new System.Text.RegularExpressions.Regex(
                    @"(https?://)?(www\.)?(youtube\.com/watch\?v=|youtu\.be/|youtube\.com/embed/|youtube\.com/shorts/)([a-zA-Z0-9_-]{11})[^\s]*",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                if (youtubeRegex.IsMatch(reply))
                {
                    try
                    {
                        var extractedTopic = await _openRouter.ExtractTopicAsync(text, reply);
                        if (!string.IsNullOrWhiteSpace(extractedTopic))
                        {
                            var searchQuery = extractedTopic;
                            var realVideoUrl = await YouTubeService.SearchVideoAsync(searchQuery, _settings.YouTubeApiKey);
                            if (!string.IsNullOrEmpty(realVideoUrl))
                            {
                                reply = youtubeRegex.Replace(reply, realVideoUrl);
                            }
                        }
                    }
                    catch (Exception ytEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"[ChatViewModel] Error al procesar búsqueda de YouTube: {ytEx.Message}");
                    }
                }

                _messages.Remove(typing);

                // Agregar y guardar respuesta del asistente (bot)
                var replyTimestamp = DateTime.Now;
                var replyTime = replyTimestamp.ToString("hh:mm tt");

                AddMessageOrSplit("assistant", reply, replyTime, replyTimestamp);
                ChatHistoryStore.SaveMessage("assistant", reply, replyTimestamp);
            }
            catch (Exception ex)
            {
                _messages.Remove(typing);
                _messages.Add(new ChatMessage
                {
                    Role = "assistant",
                    Content = $"⚠️ Error al conectar: {ex.Message}",
                    Time = DateTime.Now.ToString("hh:mm tt"),
                    Timestamp = DateTime.Now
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
