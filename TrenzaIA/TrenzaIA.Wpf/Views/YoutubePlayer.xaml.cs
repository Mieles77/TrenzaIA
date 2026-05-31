using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;


namespace TrenzaIA.Wpf.Views
{
    /// <summary>
    /// Lógica de interacción para YoutubePlayer.xaml
    /// </summary>
    public partial class YoutubePlayer : UserControl
    {
        private static readonly Regex YouTubeUrlRegex = new(
            @"(https?://)?(www\.)?(youtube\.com/watch\?v=|youtu\.be/|youtube\.com/embed/|youtube\.com/shorts/)([a-zA-Z0-9_-]{11})[^\s]*",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private string? _originalVideoUrl;
        private static readonly System.Net.Http.HttpClient HttpClient = new();

        public YoutubePlayer()
        {
            InitializeComponent();
            Loaded += YoutubePlayer_Loaded;
        }

        private async void YoutubePlayer_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Obtener la URL del video desde el DataContext (ChatMessage con Role="video")
                string? youtubeUrl = null;

                if (DataContext is ChatMessage msg)
                {
                    youtubeUrl = msg.Content;
                }
                else if (DataContext is string s)
                {
                    youtubeUrl = s;
                }

                if (string.IsNullOrWhiteSpace(youtubeUrl)) return;

                _originalVideoUrl = youtubeUrl;

                // Extraer el video ID con regex
                var match = YouTubeUrlRegex.Match(youtubeUrl);
                if (!match.Success)
                {
                    ShowFallback();
                    return;
                }

                var videoId = match.Groups[4].Value;

                // Bloquear Rickrolls (vídeos no educativos usados como comodín de fallback por el LLM)
                if (videoId == "dQw4w9WgXcQ")
                {
                    ShowFallback();
                    return;
                }

                // Verificar de forma asincrónica si el video de YouTube existe y es accesible
                bool videoExists = await CheckVideoExistsAsync(videoId);
                if (!videoExists)
                {
                    ShowFallback();
                    return;
                }

                // Ocultar la pantalla de error y mostrar el reproductor
                FallbackGrid.Visibility = Visibility.Collapsed;
                PlayerWebView.Visibility = Visibility.Visible;

                // 1. Crear el directorio "web" en AppData si no existe para almacenar el reproductor local
                var appDataFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "TrenzaIA",
                    "web"
                );

                if (!Directory.Exists(appDataFolder))
                {
                    Directory.CreateDirectory(appDataFolder);
                }

                // 2. Escribir el archivo HTML del reproductor que servirá como origen HTTPS válido
                var htmlFilePath = Path.Combine(appDataFolder, "player.html");
                if (!File.Exists(htmlFilePath))
                {
                    var htmlContent = """
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <meta charset="utf-8" />
                        <meta name="referrer" content="strict-origin-when-cross-origin">
                        <style>
                            html, body {
                                margin: 0;
                                padding: 0;
                                width: 100%;
                                height: 100%;
                                overflow: hidden;
                                background-color: black;
                            }
                            iframe {
                                width: 100%;
                                height: 100%;
                                border: 0;
                            }
                        </style>
                    </head>
                    <body>
                        <iframe id="player" referrerpolicy="strict-origin-when-cross-origin" allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture" allowfullscreen></iframe>
                        <script>
                            const urlParams = new URLSearchParams(window.location.search);
                            const videoId = urlParams.get('v');
                            if (videoId) {
                                document.getElementById('player').src = `https://www.youtube-nocookie.com/embed/${videoId}?rel=0&autoplay=0`;
                            }
                        </script>
                    </body>
                    </html>
                    """;
                    File.WriteAllText(htmlFilePath, htmlContent);
                }

                // 3. Inicializar WebView2 de forma asíncrona ANTES de configurar el mapeo
                await PlayerWebView.EnsureCoreWebView2Async();

                // 4. Mapear el host virtual a la carpeta de AppData para simular un origen HTTPS real
                PlayerWebView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                    "trenzaia.local",
                    appDataFolder,
                    Microsoft.Web.WebView2.Core.CoreWebView2HostResourceAccessKind.Allow
                );

                // 5. Navegar a la URL del host virtual pasando el ID del video como parámetro
                PlayerWebView.CoreWebView2.Navigate($"https://trenzaia.local/player.html?v={videoId}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[YoutubePlayer] Error al cargar video: {ex.Message}");
                ShowFallback();
            }
        }

        private async Task<bool> CheckVideoExistsAsync(string videoId)
        {
            try
            {
                var oembedUrl = $"https://www.youtube.com/oembed?format=json&url=https://www.youtube.com/watch?v={videoId}";
                var response = await HttpClient.GetAsync(oembedUrl);
                return response.StatusCode == System.Net.HttpStatusCode.OK;
            }
            catch
            {
                return false;
            }
        }

        private void ShowFallback()
        {
            PlayerWebView.Visibility = Visibility.Collapsed;
            FallbackGrid.Visibility = Visibility.Visible;
        }

        private void OpenOriginal_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(_originalVideoUrl))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = _originalVideoUrl,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[YoutubePlayer] Error al abrir enlace original: {ex.Message}");
            }
        }

        private void SearchYoutube_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://www.youtube.com/results?search_query=Saber+Pro+Colombia+ICFES",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[YoutubePlayer] Error al buscar en YouTube: {ex.Message}");
            }
        }
    }
}
