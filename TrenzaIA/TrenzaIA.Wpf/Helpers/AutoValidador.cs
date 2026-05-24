using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace TrenzaIA.Wpf.Helpers
{
    public static class AutoValidador
    {
        // RFC 5322 simplificado — cubre el 99.9% de casos reales
        private static readonly Regex EmailRegex = new Regex(
            @"^[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,}$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            if (email.Length > 254) return false;          // límite RFC
            if (email.StartsWith(".") || email.EndsWith(".")) return false;
            if (email.Contains("..")) return false;        // doble punto
            return EmailRegex.IsMatch(email.Trim());
        }

        public static (bool IsValid, string Error) ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return (false, "La contraseña no puede estar vacía.");
            if (password.Length < 8)
                return (false, "Mínimo 8 caracteres.");
            if (!Regex.IsMatch(password, @"[A-Z]"))
                return (false, "Debe tener al menos una mayúscula.");
            if (!Regex.IsMatch(password, @"[0-9]"))
                return (false, "Debe tener al menos un número.");
            return (true, string.Empty);
        }
    }
}
