using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using TrenzaIA.Wpf.Views;

namespace TrenzaIA.Wpf.Helpers
{
    public static class ChatHistoryStore
    {
        private static readonly string FolderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TrenzaIA"
        );
        private static readonly string FilePath = Path.Combine(FolderPath, "chat_history.txt");

        public static List<ChatMessage> LoadHistory()
        {
            var messages = new List<ChatMessage>();
            if (!File.Exists(FilePath)) return messages;

            try
            {
                var lines = File.ReadAllLines(FilePath, Encoding.UTF8);
                ChatMessage? currentMessage = null;

                foreach (var line in lines)
                {
                    if (line.StartsWith("[") && line.Contains("] "))
                    {
                        var closeBracketIndex = line.IndexOf(']');
                        if (closeBracketIndex > 0)
                        {
                            var dateStr = line.Substring(1, closeBracketIndex - 1);
                            var remaining = line.Substring(closeBracketIndex + 2); // Skip "] "
                            
                            string? role = null;
                            string? content = null;

                            if (remaining.StartsWith("Usuario: "))
                            {
                                role = "user";
                                content = remaining.Substring("Usuario: ".Length);
                            }
                            else if (remaining.StartsWith("Bot: "))
                            {
                                role = "assistant";
                                content = remaining.Substring("Bot: ".Length);
                            }

                            // Verificar que tenga el formato de fecha correcto y un rol válido
                            if (role != null && DateTime.TryParseExact(dateStr, "dd/MM/yyyy HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out var parsedDate))
                            {
                                currentMessage = new ChatMessage
                                {
                                    Role = role,
                                    Content = content ?? string.Empty,
                                    Time = parsedDate.ToString("hh:mm tt"),
                                    Timestamp = parsedDate
                                };
                                messages.Add(currentMessage);
                                continue;
                            }
                        }
                    }

                    // Si no es una línea de cabecera, se añade como continuación del mensaje actual
                    if (currentMessage != null)
                    {
                        if (string.IsNullOrEmpty(currentMessage.Content))
                        {
                            currentMessage.Content = line;
                        }
                        else
                        {
                            currentMessage.Content += Environment.NewLine + line;
                        }
                    }
                }
            }
            catch
            {
                // Falla silenciosa para evitar caídas en producción si el archivo está bloqueado o corrupto
            }

            return messages;
        }

        public static void SaveMessage(string role, string content, DateTime timestamp)
        {
            try
            {
                if (!Directory.Exists(FolderPath))
                {
                    Directory.CreateDirectory(FolderPath);
                }

                var prefix = role == "user" ? "Usuario: " : "Bot: ";
                var header = $"[{timestamp:dd/MM/yyyy HH:mm:ss}] {prefix}";
                
                var textToAppend = $"{header}{content}{Environment.NewLine}";
                File.AppendAllText(FilePath, textToAppend, Encoding.UTF8);
            }
            catch
            {
                // Falla silenciosa
            }
        }

        public static void SaveAllHistory(System.Collections.Generic.IEnumerable<ChatMessage> messages)
        {
            try
            {
                if (!Directory.Exists(FolderPath))
                {
                    Directory.CreateDirectory(FolderPath);
                }

                var sb = new StringBuilder();
                foreach (var msg in messages)
                {
                    if (msg.Role == "typing") continue;

                    var prefix = msg.Role == "user" ? "Usuario: " : "Bot: ";
                    var header = $"[{msg.Timestamp:dd/MM/yyyy HH:mm:ss}] {prefix}";
                    sb.AppendLine($"{header}{msg.Content}");
                }

                File.WriteAllText(FilePath, sb.ToString(), Encoding.UTF8);
            }
            catch
            {
                // Falla silenciosa
            }
        }
    }
}
