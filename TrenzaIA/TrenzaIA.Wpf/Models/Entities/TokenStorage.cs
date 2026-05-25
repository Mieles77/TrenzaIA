

namespace TrenzaIA.Wpf.Models.Entities
{
    public static class TokenStorage
    {
        public static string Token { get; set; }
        public static string RefreshToken { get; set; }
        public static DateTime Expiration { get; set; }
    }
}