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
        public string Role { get; set; }      // "user" | "assistant" | "typing"
        public string Content { get; set; }
        public string Time { get; set; }
    }

    // Selector: elige qué DataTemplate usar según Role
    public class MessageTemplateSelector : DataTemplateSelector
    {
        public DataTemplate UserTemplate { get; set; }
        public DataTemplate AssistantTemplate { get; set; }
        public DataTemplate TypingTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is ChatMessage msg)
            {
                return msg.Role switch
                {
                    "user" => UserTemplate,
                    "assistant" => AssistantTemplate,
                    "typing" => TypingTemplate,
                    _ => AssistantTemplate
                };
            }
            return base.SelectTemplate(item, container);
        }
    }
}
