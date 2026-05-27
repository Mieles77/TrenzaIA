using System.IdentityModel.Tokens.Jwt;

namespace TrenzaIA.Wpf.Models.Entities
{
    public static class TokenStorage
    {
        public static string Token { get; set; }
        public static string RefreshToken { get; set; }
        public static DateTime Expiration { get; set; }

        public static int UsuarioId { get; private set; }

        public static void SetFromToken(string token)
        {
            Token = token;

            var handler = new JwtSecurityTokenHandler();
            if (handler.CanReadToken(token))
            {
                var jwt = handler.ReadJwtToken(token);
                var sub = jwt.Subject;
                if (int.TryParse(sub, out var id))
                    UsuarioId = id;
            }
        }
    }
}