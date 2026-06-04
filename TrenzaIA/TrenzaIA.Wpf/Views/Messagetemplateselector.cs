using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace TrenzaIA.Wpf.Views
{
    // Modelo de mensaje interactivo
    public class ChatMessage : ViewModels.BaseViewModel
    {
        private static readonly System.Text.RegularExpressions.Regex YouTubeUrlRegex = new(
            @"(https?://)?(www\.)?(youtube\.com/watch\?v=|youtu\.be/|youtube\.com/embed/|youtube\.com/shorts/)([a-zA-Z0-9_-]{11})[^\s]*",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Compiled);

        public event Action<ChatMessage>? AnswerSelected;

        private string _role = string.Empty;
        private string _content = string.Empty;
        private string _time = string.Empty;
        private DateTime _timestamp = DateTime.Now;

        public string Role { get => _role; set => SetField(ref _role, value); }
        public string Content { get => _content; set => SetField(ref _content, value); }
        public string Time { get => _time; set => SetField(ref _time, value); }
        public DateTime Timestamp { get => _timestamp; set => SetField(ref _timestamp, value); }

        // Propiedades específicas del simulador de preguntas
        private string? _header;
        private string? _question;
        private string? _optionA;
        private string? _optionB;
        private string? _optionC;
        private string? _optionD;
        private string? _correctAnswer;
        private string? _explanation;
        private string? _selectedAnswer;
        private bool _isAnswered;
        private bool _isCorrect;

        public string? Header { get => _header; set => SetField(ref _header, value); }
        public string? Question { get => _question; set => SetField(ref _question, value); }
        public string? OptionA { get => _optionA; set => SetField(ref _optionA, value); }
        public string? OptionB { get => _optionB; set => SetField(ref _optionB, value); }
        public string? OptionC { get => _optionC; set => SetField(ref _optionC, value); }
        public string? OptionD { get => _optionD; set => SetField(ref _optionD, value); }
        public string? CorrectAnswer { get => _correctAnswer; set => SetField(ref _correctAnswer, value); }
        public string? Explanation { get => _explanation; set => SetField(ref _explanation, value); }

        public string? SelectedAnswer
        {
            get => _selectedAnswer;
            set
            {
                if (SetField(ref _selectedAnswer, value))
                {
                    IsAnswered = !string.IsNullOrEmpty(value);
                    IsCorrect = value == CorrectAnswer;
                    OnPropertyChanged(nameof(IsOptionASelected));
                    OnPropertyChanged(nameof(IsOptionBSelected));
                    OnPropertyChanged(nameof(IsOptionCSelected));
                    OnPropertyChanged(nameof(IsOptionDSelected));
                    OnPropertyChanged(nameof(IsOptionACorrect));
                    OnPropertyChanged(nameof(IsOptionBCorrect));
                    OnPropertyChanged(nameof(IsOptionCCorrect));
                    OnPropertyChanged(nameof(IsOptionDCorrect));
                    OnPropertyChanged(nameof(IsOptionAIncorrect));
                    OnPropertyChanged(nameof(IsOptionBIncorrect));
                    OnPropertyChanged(nameof(IsOptionCIncorrect));
                    OnPropertyChanged(nameof(IsOptionDIncorrect));
                    RebuildContent();
                }
            }
        }

        public bool IsAnswered { get => _isAnswered; set => SetField(ref _isAnswered, value); }
        public bool IsCorrect { get => _isCorrect; set => SetField(ref _isCorrect, value); }

        // Bindeos visuales para el estado de las opciones de respuesta
        public bool IsOptionASelected => SelectedAnswer == "A";
        public bool IsOptionBSelected => SelectedAnswer == "B";
        public bool IsOptionCSelected => SelectedAnswer == "C";
        public bool IsOptionDSelected => SelectedAnswer == "D";

        public bool IsOptionACorrect => IsAnswered && CorrectAnswer == "A";
        public bool IsOptionBCorrect => IsAnswered && CorrectAnswer == "B";
        public bool IsOptionCCorrect => IsAnswered && CorrectAnswer == "C";
        public bool IsOptionDCorrect => IsAnswered && CorrectAnswer == "D";

        public bool IsOptionAIncorrect => IsAnswered && SelectedAnswer == "A" && CorrectAnswer != "A";
        public bool IsOptionBIncorrect => IsAnswered && SelectedAnswer == "B" && CorrectAnswer != "B";
        public bool IsOptionCIncorrect => IsAnswered && SelectedAnswer == "C" && CorrectAnswer != "C";
        public bool IsOptionDIncorrect => IsAnswered && SelectedAnswer == "D" && CorrectAnswer != "D";

        public ICommand SelectAnswerCommand { get; }

        public ChatMessage()
        {
            SelectAnswerCommand = new Commands.RelayCommand(ExecuteSelectAnswer);
        }

        private void ExecuteSelectAnswer(object? parameter)
        {
            if (IsAnswered) return;
            if (parameter is string ans)
            {
                SelectedAnswer = ans;
                AnswerSelected?.Invoke(this);
            }
        }

        private void RebuildContent()
        {
            var sb = new StringBuilder();
            sb.AppendLine("[SIMULADOR_PREGUNTA]");
            if (!string.IsNullOrEmpty(Header)) sb.AppendLine($"Encabezado: {Header}");
            if (!string.IsNullOrEmpty(Question)) sb.AppendLine($"Pregunta: {Question}");
            if (!string.IsNullOrEmpty(OptionA)) sb.AppendLine($"A: {OptionA}");
            if (!string.IsNullOrEmpty(OptionB)) sb.AppendLine($"B: {OptionB}");
            if (!string.IsNullOrEmpty(OptionC)) sb.AppendLine($"C: {OptionC}");
            if (!string.IsNullOrEmpty(OptionD)) sb.AppendLine($"D: {OptionD}");
            if (!string.IsNullOrEmpty(CorrectAnswer)) sb.AppendLine($"RespuestaCorrecta: {CorrectAnswer}");
            if (!string.IsNullOrEmpty(Explanation)) sb.AppendLine($"Explicacion: {Explanation}");
            if (!string.IsNullOrEmpty(SelectedAnswer)) sb.AppendLine($"RespuestaSeleccionada: {SelectedAnswer}");
            sb.Append("[/SIMULADOR_PREGUNTA]");
            
            // Usar asignación directa al campo para evitar recursion en Setter
            _content = sb.ToString();
            OnPropertyChanged(nameof(Content));
        }

        public static ChatMessage ParseSimulatorBlock(string blockContent, string time, DateTime timestamp)
        {
            var msg = new ChatMessage
            {
                Role = "question_simulator",
                Content = blockContent,
                Time = time,
                Timestamp = timestamp
            };

            var lines = blockContent.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            string currentKey = "";
            var fieldValues = new Dictionary<string, StringBuilder>(StringComparer.OrdinalIgnoreCase);

            var separators = new char[] { ':', '.', ')', '-' };

            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (trimmed.StartsWith("[SIMULADOR_PREGUNTA]") || trimmed.StartsWith("[/SIMULADOR_PREGUNTA]"))
                    continue;

                // Encontrar el primer separador de clave
                int firstSeparatorIndex = -1;
                foreach (var sep in separators)
                {
                    int idx = line.IndexOf(sep);
                    if (idx > 0 && (firstSeparatorIndex == -1 || idx < firstSeparatorIndex))
                    {
                        firstSeparatorIndex = idx;
                    }
                }

                bool isNewKey = false;
                string key = "";
                string val = "";

                if (firstSeparatorIndex > 0)
                {
                    var potentialKey = line.Substring(0, firstSeparatorIndex).Trim();
                    var canonicalKey = GetCanonicalKey(potentialKey);
                    if (canonicalKey != null)
                    {
                        isNewKey = true;
                        key = canonicalKey;
                        val = line.Substring(firstSeparatorIndex + 1).Trim();
                    }
                }

                if (isNewKey)
                {
                    currentKey = key;
                    if (!fieldValues.ContainsKey(currentKey))
                    {
                        fieldValues[currentKey] = new StringBuilder();
                    }
                    fieldValues[currentKey].Append(val);
                }
                else
                {
                    if (!string.IsNullOrEmpty(currentKey))
                    {
                        fieldValues[currentKey].AppendLine().Append(line);
                    }
                }
            }

            if (fieldValues.TryGetValue("header", out var h)) msg.Header = h.ToString().Trim();
            if (fieldValues.TryGetValue("question", out var q)) msg.Question = q.ToString().Trim();
            if (fieldValues.TryGetValue("a", out var a)) msg.OptionA = a.ToString().Trim();
            if (fieldValues.TryGetValue("b", out var b)) msg.OptionB = b.ToString().Trim();
            if (fieldValues.TryGetValue("c", out var c)) msg.OptionC = c.ToString().Trim();
            if (fieldValues.TryGetValue("d", out var d)) msg.OptionD = d.ToString().Trim();

            if (fieldValues.TryGetValue("correctanswer", out var rc)) msg.CorrectAnswer = rc.ToString().Trim().ToUpperInvariant();
            if (fieldValues.TryGetValue("explanation", out var ex)) msg.Explanation = ex.ToString().Trim();
            if (fieldValues.TryGetValue("selectedanswer", out var rs)) msg.SelectedAnswer = rs.ToString().Trim().ToUpperInvariant();

            return msg;
        }

        private static string? GetCanonicalKey(string rawKey)
        {
            if (string.IsNullOrWhiteSpace(rawKey)) return null;

            // Normalizar eliminando espacios y caracteres especiales para comparar
            var cleanKey = new string(rawKey.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();

            return cleanKey switch
            {
                "encabezado" or "header" => "header",
                "pregunta" or "question" => "question",
                "a" => "a",
                "b" => "b",
                "c" => "c",
                "d" => "d",
                "respuestacorrecta" or "correctanswer" or "correcta" or "correct" or "answer" => "correctanswer",
                "explicacion" or "explanation" => "explanation",
                "respuestaseleccionada" or "selectedanswer" or "seleccionada" or "selected" => "selectedanswer",
                _ => null
            };
        }

        public string DisplayContent
        {
            get
            {
                if (string.IsNullOrEmpty(Content)) return string.Empty;
                var cleaned = YouTubeUrlRegex.Replace(Content, "").Trim();
                // Normalizar saltos de línea a \n para consistencia
                cleaned = cleaned.Replace("\r\n", "\n").Replace("\r", "\n");
                // Reemplazar múltiples espacios/tabulaciones consecutivas por un solo espacio
                cleaned = System.Text.RegularExpressions.Regex.Replace(cleaned, @"[ \t]+", " ");
                // Evitar más de dos saltos de línea consecutivos
                cleaned = System.Text.RegularExpressions.Regex.Replace(cleaned, @"\n\s*\n\s*\n+", "\n\n");
                return string.IsNullOrEmpty(cleaned) ? "Aquí tienes un video explicativo:" : cleaned;
            }
        }

        public Uri? YouTubeEmbedUri
        {
            get
            {
                if (string.IsNullOrEmpty(Content)) return null;
                var match = YouTubeUrlRegex.Match(Content);
                if (match.Success)
                {
                    var videoId = match.Groups[4].Value;
                    return new Uri($"https://www.youtube-nocookie.com/embed/{videoId}");
                }
                return null;
            }
        }

        public bool HasVideo => YouTubeEmbedUri != null;
    }

    // Selector: elige qué DataTemplate usar según Role
    public class MessageTemplateSelector : DataTemplateSelector
    {
        public DataTemplate UserTemplate { get; set; } = null!;
        public DataTemplate AssistantTemplate { get; set; } = null!;
        public DataTemplate TypingTemplate { get; set; } = null!;
        public DataTemplate VideoTemplate { get; set; } = null!;
        public DataTemplate QuestionSimulatorTemplate { get; set; } = null!;

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is ChatMessage msg)
            {
                return msg.Role switch
                {
                    "user" => UserTemplate,
                    "assistant" => AssistantTemplate,
                    "typing" => TypingTemplate,
                    "video" => VideoTemplate,
                    "question_simulator" => QuestionSimulatorTemplate,
                    _ => AssistantTemplate
                };
            }
            return base.SelectTemplate(item, container);
        }
    }
}
