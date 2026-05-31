using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace TrenzaIA.Wpf.Views
{
    // Modelo de mensaje — ponlo en su propio archivo si prefieres
    public class ChatMessage
    {
        private static readonly System.Text.RegularExpressions.Regex YouTubeUrlRegex = new(
            @"(https?://)?(www\.)?(youtube\.com/watch\?v=|youtu\.be/|youtube\.com/embed/|youtube\.com/shorts/)([a-zA-Z0-9_-]{11})[^\s]*",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Compiled);

        public string Role { get; set; } = string.Empty;      // "user" | "assistant" | "typing"
        public string Content { get; set; } = string.Empty;
        public string Time { get; set; } = string.Empty;

        public string DisplayContent
        {
            get
            {
                if (string.IsNullOrEmpty(Content)) return string.Empty;
                var cleaned = YouTubeUrlRegex.Replace(Content, "").Trim();
                cleaned = System.Text.RegularExpressions.Regex.Replace(cleaned, @"\s+", " ");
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
                    _ => AssistantTemplate
                };
            }
            return base.SelectTemplate(item, container);
        }
    }
}
