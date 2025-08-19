using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace PasswordGenerator{

    public class PasswordValidator{

        public static PasswordStrength ValidatePassword(string password){
            
            var result = new PasswordStrength();

            // Verificar longitud mínima
            result.HasMinimumLength = password.Length >= 12;

            // Verificar presencia de caracteres requeridos
            result.HasUpperCase = password.Any(char.IsUpper);
            result.HasLowerCase = password.Any(char.IsLower);
            result.HasNumbers = password.Any(char.IsDigit);
            result.HasSpecialChars = password.Any(c => "!@#$%^&*()_+-=[]{}|;':\",./<>?".Contains(c));

            // Calcular puntuación de fortaleza
            result.Score = CalculateStrengthScore(password);
            result.Level = GetStrengthLevel(result.Score);
            
            // Verificar criterios adicionales de seguridad
            result.HasNoCommonPatterns = !ContainsCommonPatterns(password);
            result.HasNoRepeatingChars = !HasExcessiveRepeatingChars(password);

            result.IsValid = result.HasMinimumLength && 
                        result.HasUpperCase && 
                        result.HasLowerCase && 
                        result.HasNumbers && 
                        result.HasSpecialChars &&
                        result.HasNoCommonPatterns &&
                        result.HasNoRepeatingChars;

            return result;
        }

        private static int CalculateStrengthScore(string password){

            int score = 0;

            // Puntos por longitud
            score += Math.Min(password.Length * 2, 50);

            // Puntos por variedad de caracteres
            if (password.Any(char.IsLower)) score += 10;
            if (password.Any(char.IsUpper)) score += 10;
            if (password.Any(char.IsDigit)) score += 10;
            if (password.Any(c => "!@#$%^&*()_+-=[]{}|;':\",./<>?".Contains(c))) score += 15;

            // Puntos adicionales por complejidad
            if (password.Length > 16) score += 10;
            if (Regex.IsMatch(password, @"[!@#$%^&*()_+\-=\[\]{}|;':\\"",./<>?]")) score += 5;

            // Penalizaciones
            if (ContainsCommonPatterns(password)) score -= 20;
            if (HasExcessiveRepeatingChars(password)) score -= 15;

            return Math.Max(0, Math.Min(100, score));
        }

        private static StrengthLevel GetStrengthLevel(int score)
        {
            return score switch
            {
                >= 80 => StrengthLevel.VeryStrong,
                >= 60 => StrengthLevel.Strong,
                >= 40 => StrengthLevel.Medium,
                >= 20 => StrengthLevel.Weak,
                _ => StrengthLevel.VeryWeak
            };
        }

        private static bool ContainsCommonPatterns(string password)
        {
            var commonPatterns = new[] { "123", "abc", "qwe", "password", "admin" };
            return commonPatterns.Any(pattern => 
                password.ToLower().Contains(pattern));
        }

        private static bool HasExcessiveRepeatingChars(string password)
        {
            return Regex.IsMatch(password, @"(.)\1{2,}");
        }

        public static void DisplayValidationResults(PasswordStrength strength, string password)
        {
            Console.WriteLine("\n🔍 ANÁLISIS DE FORTALEZA DE CONTRASEÑA");
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine($"Contraseña: {password}");
            Console.WriteLine($"Longitud: {password.Length} caracteres");
            Console.WriteLine();

            // Mostrar criterios de validación
            Console.WriteLine("📋 Criterios de Validación:");
            Console.WriteLine($"   ✓ Longitud mínima (12+): {GetCheckMark(strength.HasMinimumLength)}");
            Console.WriteLine($"   ✓ Mayúsculas: {GetCheckMark(strength.HasUpperCase)}");
            Console.WriteLine($"   ✓ Minúsculas: {GetCheckMark(strength.HasLowerCase)}");
            Console.WriteLine($"   ✓ Números: {GetCheckMark(strength.HasNumbers)}");
            Console.WriteLine($"   ✓ Caracteres especiales: {GetCheckMark(strength.HasSpecialChars)}");
            Console.WriteLine($"   ✓ Sin patrones comunes: {GetCheckMark(strength.HasNoCommonPatterns)}");
            Console.WriteLine($"   ✓ Sin repeticiones excesivas: {GetCheckMark(strength.HasNoRepeatingChars)}");

            Console.WriteLine();
            Console.WriteLine($"📊 Puntuación: {strength.Score}/100");
            Console.WriteLine($"🎯 Nivel de Fortaleza: {GetStrengthDescription(strength.Level)}");
            Console.WriteLine($"🛡️ Estado: {(strength.IsValid ? "✅ VÁLIDA" : "❌ NO VÁLIDA")}");
        }

        private static string GetCheckMark(bool condition)
        {
            return condition ? "✅" : "❌";
        }

        private static string GetStrengthDescription(StrengthLevel level)
        {
            return level switch
            {
                StrengthLevel.VeryStrong => "🟢 MUY FUERTE",
                StrengthLevel.Strong => "🔵 FUERTE",
                StrengthLevel.Medium => "🟡 MEDIA",
                StrengthLevel.Weak => "🟠 DÉBIL",
                StrengthLevel.VeryWeak => "🔴 MUY DÉBIL",
                _ => "❓ DESCONOCIDA"
            };
        }
    }

    public class PasswordStrength
    {
        public bool HasMinimumLength { get; set; }
        public bool HasUpperCase { get; set; }
        public bool HasLowerCase { get; set; }
        public bool HasNumbers { get; set; }
        public bool HasSpecialChars { get; set; }
        public bool HasNoCommonPatterns { get; set; }
        public bool HasNoRepeatingChars { get; set; }
        public bool IsValid { get; set; }
        public int Score { get; set; }
        public StrengthLevel Level { get; set; }
    }

    public enum StrengthLevel
    {
        VeryWeak,
        Weak,
        Medium,
        Strong,
        VeryStrong
    }
}