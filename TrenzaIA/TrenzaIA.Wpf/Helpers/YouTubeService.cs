using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace TrenzaIA.Wpf.Helpers
{
    public static class YouTubeService
    {
        private static readonly HttpClient HttpClient = new();

        public static async Task<string?> SearchVideoAsync(string query, string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                System.Diagnostics.Debug.WriteLine("[YouTubeService] API Key no configurada.");
                return null;
            }

            try
            {
                var encodedQuery = Uri.EscapeDataString(query);
                var url = $"https://www.googleapis.com/youtube/v3/search?part=snippet&maxResults=1&q={encodedQuery}&type=video&key={apiKey}";

                var response = await HttpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    var errorMsg = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"[YouTubeService] Error de API: {errorMsg}");
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("items", out var items) && items.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in items.EnumerateArray())
                    {
                        if (item.TryGetProperty("id", out var idProp) && idProp.TryGetProperty("videoId", out var videoIdProp))
                        {
                            var videoId = videoIdProp.GetString();
                            if (!string.IsNullOrEmpty(videoId))
                            {
                                return $"https://www.youtube.com/watch?v={videoId}";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[YouTubeService] Excepción al buscar en YouTube: {ex.Message}");
            }

            return null;
        }
    }
}
