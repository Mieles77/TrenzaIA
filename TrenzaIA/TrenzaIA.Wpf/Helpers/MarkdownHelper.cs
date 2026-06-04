using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace TrenzaIA.Wpf.Helpers
{
    public static class MarkdownHelper
    {
        public static readonly DependencyProperty MarkdownProperty =
            DependencyProperty.RegisterAttached(
                "Markdown",
                typeof(string),
                typeof(MarkdownHelper),
                new PropertyMetadata(string.Empty, OnMarkdownChanged));

        public static string GetMarkdown(DependencyObject obj)
        {
            return (string)obj.GetValue(MarkdownProperty);
        }

        public static void SetMarkdown(DependencyObject obj, string value)
        {
            obj.SetValue(MarkdownProperty, value);
        }

        private static void OnMarkdownChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBlock textBlock)
            {
                var text = e.NewValue as string;
                textBlock.Inlines.Clear();

                if (string.IsNullOrEmpty(text))
                    return;

                ParseMarkdown(text, textBlock);
            }
        }

        private static void ParseMarkdown(string text, TextBlock textBlock)
        {
            // Normalizar retornos de carro
            text = text.Replace("\r\n", "\n").Replace("\r", "\n");

            var lines = text.Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i];

                // Saltarse bloques de código formateados (por ejemplo, triples comillas ```)
                // O simplificar mostrándolos en un estilo Consolas distinguido.
                if (line.Trim().StartsWith("```"))
                {
                    continue;
                }

                // Check for Headers (# al inicio)
                var headerMatch = Regex.Match(line, @"^(#{1,6})\s+(.*)$");
                if (headerMatch.Success)
                {
                    int level = headerMatch.Groups[1].Length;
                    string content = headerMatch.Groups[2].Value;

                    if (textBlock.Inlines.Count > 0)
                        textBlock.Inlines.Add(new LineBreak());

                    // Encabezados llamativos con color violeta claro (#A78BFA)
                    ParseInlines(content, textBlock, run =>
                    {
                        run.FontWeight = FontWeights.Bold;
                        run.FontSize = textBlock.FontSize + (7 - level) * 1.2;
                        run.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A78BFA"));
                    });
                    
                    textBlock.Inlines.Add(new LineBreak());
                    continue;
                }

                // Check for Blockquote (> al inicio)
                if (line.StartsWith(">"))
                {
                    string content = line.Substring(1).Trim();
                    if (textBlock.Inlines.Count > 0)
                        textBlock.Inlines.Add(new LineBreak());

                    textBlock.Inlines.Add(new Run("┃ ") 
                    { 
                        FontWeight = FontWeights.Bold, 
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#7C3AED")) 
                    });

                    ParseInlines(content, textBlock, run =>
                    {
                        run.FontStyle = FontStyles.Italic;
                        run.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A5A1B8"));
                    });
                    continue;
                }

                // Check for list items (- o * al inicio)
                var listMatch = Regex.Match(line, @"^(\*|-|\+)\s+(.*)$");
                var orderedListMatch = Regex.Match(line, @"^(\d+)\.\s+(.*)$");

                if (listMatch.Success)
                {
                    string content = listMatch.Groups[2].Value;
                    if (textBlock.Inlines.Count > 0)
                        textBlock.Inlines.Add(new LineBreak());

                    // Viñeta indentada con tono violeta (#A78BFA)
                    textBlock.Inlines.Add(new Run("  •  ") 
                    { 
                        FontWeight = FontWeights.Bold, 
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A78BFA")) 
                    });
                    
                    ParseInlines(content, textBlock);
                    continue;
                }
                else if (orderedListMatch.Success)
                {
                    string num = orderedListMatch.Groups[1].Value;
                    string content = orderedListMatch.Groups[2].Value;
                    if (textBlock.Inlines.Count > 0)
                        textBlock.Inlines.Add(new LineBreak());

                    // Número de lista indentado
                    textBlock.Inlines.Add(new Run($"  {num}.  ") 
                    { 
                        FontWeight = FontWeights.Bold, 
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A78BFA")) 
                    });
                    
                    ParseInlines(content, textBlock);
                    continue;
                }

                // Si la línea está vacía, añade un salto de línea simulando párrafo
                if (string.IsNullOrWhiteSpace(line))
                {
                    if (textBlock.Inlines.Count > 0)
                    {
                        textBlock.Inlines.Add(new LineBreak());
                    }
                    continue;
                }

                // Línea normal
                if (textBlock.Inlines.Count > 0)
                {
                    textBlock.Inlines.Add(new LineBreak());
                }

                ParseInlines(line, textBlock);
            }
        }

        private static void ParseInlines(string text, TextBlock textBlock, Action<Run>? styleAction = null)
        {
            if (string.IsNullOrEmpty(text))
                return;

            // Expresión regular para buscar negritas (**), itálicas (*) o código en línea (`)
            var regex = new Regex(@"(\*\*.*?\*\*|\*.*?\*|`.*?`)", RegexOptions.Compiled);
            var matches = regex.Matches(text);

            int lastIndex = 0;
            foreach (Match match in matches)
            {
                // Texto antes de la coincidencia
                if (match.Index > lastIndex)
                {
                    var run = new Run(text.Substring(lastIndex, match.Index - lastIndex));
                    styleAction?.Invoke(run);
                    textBlock.Inlines.Add(run);
                }

                string value = match.Value;
                if (value.StartsWith("**") && value.EndsWith("**") && value.Length >= 4)
                {
                    string inner = value.Substring(2, value.Length - 4);
                    var run = new Run(inner) { FontWeight = FontWeights.Bold };
                    styleAction?.Invoke(run);
                    textBlock.Inlines.Add(run);
                }
                else if (value.StartsWith("*") && value.EndsWith("*") && value.Length >= 2)
                {
                    string inner = value.Substring(1, value.Length - 2);
                    var run = new Run(inner) { FontStyle = FontStyles.Italic };
                    styleAction?.Invoke(run);
                    textBlock.Inlines.Add(run);
                }
                else if (value.StartsWith("`") && value.EndsWith("`") && value.Length >= 2)
                {
                    string inner = value.Substring(1, value.Length - 2);
                    var run = new Run(inner)
                    {
                        FontFamily = new FontFamily("Consolas"),
                        // Fondo oscuro semi-transparente para destacar el código
                        Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2C204B")),
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFD8A8"))
                    };
                    styleAction?.Invoke(run);
                    textBlock.Inlines.Add(run);
                }
                else
                {
                    var run = new Run(value);
                    styleAction?.Invoke(run);
                    textBlock.Inlines.Add(run);
                }

                lastIndex = match.Index + match.Length;
            }

            // Agregar el texto final restante
            if (lastIndex < text.Length)
            {
                var run = new Run(text.Substring(lastIndex));
                styleAction?.Invoke(run);
                textBlock.Inlines.Add(run);
            }
        }
    }
}
