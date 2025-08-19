using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace PasswordGenerator
{
    public class PasswordGenerator
    {
        // Conjuntos de caracteres disponibles
        private static readonly string Lowercase = "abcdefghijklmnopqrstuvwxyz";
        private static readonly string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private static readonly string Numbers = "0123456789";
        private static readonly string SpecialCharacters = "!@#$%^&*()_+-=[]{}|;':\",./<>?";

        // Palabras comunes y patrones a evitar
        private static readonly HashSet<string> CommonPasswords = new HashSet<string>
        {
            "password", "123456", "qwerty", "admin", "letmein", "welcome",
            "monkey", "dragon", "password1", "123456789", "football",
            "iloveyou", "admin123", "master", "sunshine", "princess"
        };

        // Patrones secuenciales a evitar
        private static readonly string[] SequentialPatterns = 
        {
            "abc", "bcd", "cde", "def", "efg", "fgh", "ghi", "hij", "ijk",
            "123", "234", "345", "456", "567", "678", "789", "890",
            "qwe", "wer", "ert", "rty", "tyu", "yui", "uio", "iop",
            "asd", "sdf", "dfg", "fgh", "ghj", "hjk", "jkl",
            "zxc", "xcv", "cvb", "vbn", "bnm"
        };

        public static string GenerateSecurePassword(int length = 12)
        {
            if (length < 12)
                throw new ArgumentException("La longitud mínima de la contraseña debe ser 12 caracteres");

            const int maxAttempts = 1000;
            int attempts = 0;

            while (attempts < maxAttempts)
            {
                string password = CreateRandomPassword(length);
                
                if (IsPasswordSecure(password))
                    return password;
                
                attempts++;
            }

            throw new InvalidOperationException("No se pudo generar una contraseña segura después de múltiples intentos");
        }

        private static string CreateRandomPassword(int length)
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                var password = new StringBuilder();
                var allChars = Lowercase + Uppercase + Numbers + SpecialCharacters;

                // Asegurar que la contraseña tenga al menos un carácter de cada tipo
                password.Append(GetRandomCharFromString(Lowercase, rng));
                password.Append(GetRandomCharFromString(Uppercase, rng));
                password.Append(GetRandomCharFromString(Numbers, rng));
                password.Append(GetRandomCharFromString(SpecialCharacters, rng));

                // Llenar el resto de la contraseña con caracteres aleatorios
                for (int i = 4; i < length; i++)
                {
                    password.Append(GetRandomCharFromString(allChars, rng));
                }

                // Mezclar los caracteres para evitar patrones predecibles
                return ShuffleString(password.ToString(), rng);
            }
        }

        private static char GetRandomCharFromString(string chars, RandomNumberGenerator rng)
        {
            byte[] randomBytes = new byte[4];
            rng.GetBytes(randomBytes);
            int randomIndex = Math.Abs(BitConverter.ToInt32(randomBytes, 0)) % chars.Length;
            return chars[randomIndex];
        }

        private static string ShuffleString(string input, RandomNumberGenerator rng)
        {
            var chars = input.ToCharArray();
            
            for (int i = chars.Length - 1; i > 0; i--)
            {
                byte[] randomBytes = new byte[4];
                rng.GetBytes(randomBytes);
                int randomIndex = Math.Abs(BitConverter.ToInt32(randomBytes, 0)) % (i + 1);
                
                // Intercambiar caracteres
                (chars[i], chars[randomIndex]) = (chars[randomIndex], chars[i]);
            }
            
            return new string(chars);
        }

        private static bool IsPasswordSecure(string password)
        {
            // Verificar que no contenga palabras comunes
            if (ContainsCommonPasswords(password.ToLower()))
                return false;

            // Verificar que no contenga patrones secuenciales
            if (ContainsSequentialPatterns(password.ToLower()))
                return false;

            // Verificar que no tenga más de 2 caracteres repetidos consecutivos
            if (HasRepeatingCharacters(password, 3))
                return false;

            return true;
        }

        private static bool ContainsCommonPasswords(string password)
        {
            return CommonPasswords.Any(common => password.Contains(common));
        }

        private static bool ContainsSequentialPatterns(string password)
        {
            return SequentialPatterns.Any(pattern => password.Contains(pattern));
        }

        private static bool HasRepeatingCharacters(string password, int maxRepeats)
        {
            for (int i = 0; i <= password.Length - maxRepeats; i++)
            {
                char currentChar = password[i];
                int consecutiveCount = 1;

                for (int j = i + 1; j < password.Length; j++)
                {
                    if (password[j] == currentChar)
                    {
                        consecutiveCount++;
                        if (consecutiveCount >= maxRepeats)
                            return true;
                    }
                    else
                    {
                        break;
                    }
                }
            }
            return false;
        }

        public static void GenerateMultiplePasswords(int count, int length = 12)
        {
            Console.WriteLine($"\n🔐 Generando {count} contraseñas seguras de {length} caracteres:\n");
            Console.WriteLine("┌─────┬────────────────────────────────────────┐");
            Console.WriteLine("│ No. │ Contraseña                             │");
            Console.WriteLine("├─────┼────────────────────────────────────────┤");

            for (int i = 1; i <= count; i++)
            {
                try
                {
                    string password = GenerateSecurePassword(length);
                    Console.WriteLine($"│ {i,3} │ {password,-38} │");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"│ {i,3} │ Error: {ex.Message,-30} │");
                }
            }
            Console.WriteLine("└─────┴────────────────────────────────────────┘");
        }
    }
}