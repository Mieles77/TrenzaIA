using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TrenzaIA.Wpf.Views;

namespace TrenzaIA.Wpf
{
    public partial class ChatPage : Page
    {
        // ── Colección de mensajes ligada al ItemsControl ──────────────────
        private readonly ObservableCollection<ChatMessage> _messages = new();

        // ── Servicio HTTP para Claude ─────────────────────────────────────
        private readonly ClaudeService _claude = new();

        public ChatPage()
        {
            InitializeComponent();
            MessagesPanel.ItemsSource = _messages;
        }

        // ─────────────────────────────────────────────────────────────────
        // ENTER en el TextBox → enviar
        // ─────────────────────────────────────────────────────────────────
        private void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                SendButton_Click(sender, e);
        }

        // ─────────────────────────────────────────────────────────────────
        // CHIPS → poner texto en el input y enviar
        // ─────────────────────────────────────────────────────────────────
        private void ChipButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
                InputBox.Text = btn.Tag?.ToString() ?? btn.Content?.ToString() ?? "";

            SendButton_Click(sender, e);
        }

        // ─────────────────────────────────────────────────────────────────
        // ENVIAR mensaje
        // ─────────────────────────────────────────────────────────────────
        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            var text = InputBox.Text.Trim();
            if (string.IsNullOrEmpty(text)) return;

            // Ocultar estado vacío
            EmptyState.Visibility = Visibility.Collapsed;

            // Limpiar input y deshabilitar botón
            InputBox.Text = "";
            SendBtn.IsEnabled = false;

            // Agregar mensaje del usuario
            _messages.Add(new ChatMessage
            {
                Role = "user",
                Content = text,
                Time = DateTime.Now.ToString("hh:mm tt")
            });
            ScrollToBottom();

            // Mostrar indicador de escritura
            var typing = new ChatMessage { Role = "typing" };
            _messages.Add(typing);
            ScrollToBottom();

            try
            {
                // Historial para enviar a Claude (sin el "typing")
                var history = _messages
                    .Where(m => m.Role == "user" || m.Role == "assistant")
                    .Select(m => new ApiMessage { role = m.Role, content = m.Content })
                    .ToList();

                var reply = await _claude.SendMessageAsync(history);

                _messages.Remove(typing);
                _messages.Add(new ChatMessage
                {
                    Role = "assistant",
                    Content = reply,
                    Time = DateTime.Now.ToString("hh:mm tt")
                });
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
                SendBtn.IsEnabled = true;
                ScrollToBottom();
            }
        }

        private void ScrollToBottom()
        {
            MessagesScroll.UpdateLayout();
            MessagesScroll.ScrollToBottom();
        }
    }

    // ═════════════════════════════════════════════════════════════════════
    // SERVICIO CLAUDE  (puedes moverlo a ClaudeService.cs si prefieres)
    // ═════════════════════════════════════════════════════════════════════
    public class ClaudeService
    {
        private readonly HttpClient _http = new();

        private const string ApiKey = "sk-ant-TU_API_KEY_AQUI";   // <── pon tu key
        private const string Model = "claude-sonnet-4-20250514";

        private const string SystemPrompt =
            """
            Eres un tutor experto de Matemáticas para el examen ICFES Saber 11 de Colombia.
            Explica temas con claridad, resuelve ejercicios paso a paso y prepara al estudiante
            con preguntas tipo ICFES. Responde siempre en español, de forma amigable y pedagógica.
            Usa emojis ocasionalmente para hacer la experiencia más dinámica.
            """;

        public async System.Threading.Tasks.Task<string> SendMessageAsync(List<ApiMessage> history)
        {
            var requestBody = new
            {
                model = Model,
                max_tokens = 1024,
                system = SystemPrompt,
                messages = history
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.anthropic.com/v1/messages");
            request.Headers.Add("x-api-key", ApiKey);
            request.Headers.Add("anthropic-version", "2023-06-01");
            request.Content = JsonContent.Create(requestBody);

            var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"API error {response.StatusCode}: {json}");

            using var doc = JsonDocument.Parse(json);
            return doc.RootElement
                       .GetProperty("content")[0]
                       .GetProperty("text")
                       .GetString() ?? "Sin respuesta.";
        }
    }

    // Modelo simple para serializar el historial a la API
    public class ApiMessage
    {
        public string role { get; set; }
        public string content { get; set; }
    }
}