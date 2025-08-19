using System;

namespace PasswordGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("🔐 GENERADOR DE CONTRASEÑAS SEGURAS");
            Console.WriteLine("═══════════════════════════════════════");

            while (true)
            {
                ShowMenu();
                string? option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        GenerateSinglePassword();
                        break;
                    case "2":
                        GenerateMultiplePasswords();
                        break;
                    case "3":
                        ValidateExistingPassword();
                        break;
                    case "4":
                        ShowSecurityTips();
                        break;
                    case "5":
                        Console.WriteLine("\n¡Gracias por usar el generador de contraseñas seguras! 👋");
                        return;
                    default:
                        Console.WriteLine("\n❌ Opción no válida. Intenta nuevamente.");
                        break;
                }

                Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("\n🎯 ¿Qué deseas hacer?");
            Console.WriteLine("1. Generar una contraseña segura");
            Console.WriteLine("2. Generar múltiples contraseñas");
            Console.WriteLine("3. Validar una contraseña existente");
            Console.WriteLine("4. Ver consejos de seguridad");
            Console.WriteLine("5. Salir");
            Console.Write("\nSelecciona una opción (1-5): ");
        }

        static void GenerateSinglePassword()
        {
            Console.Write("\nIngresa la longitud deseada (mínimo 12): ");
            if (int.TryParse(Console.ReadLine(), out int length) && length >= 12)
            {
                try
                {
                    string password = PasswordGenerator.GenerateSecurePassword(length);
                    Console.WriteLine($"\n🎉 Contraseña generada: {password}");
                    
                    var strength = PasswordValidator.ValidatePassword(password);
                    PasswordValidator.DisplayValidationResults(strength, password);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n❌ Error: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("\n❌ Por favor, ingresa una longitud válida (mínimo 12).");
            }
        }

        static void GenerateMultiplePasswords()
        {
            Console.Write("¿Cuántas contraseñas deseas generar? ");
            if (int.TryParse(Console.ReadLine(), out int count) && count > 0 && count <= 50)
            {
                Console.Write("Ingresa la longitud deseada (mínimo 12): ");
                if (int.TryParse(Console.ReadLine(), out int length) && length >= 12)
                {
                    PasswordGenerator.GenerateMultiplePasswords(count, length);
                }
                else
                {
                    Console.WriteLine("\n❌ Longitud no válida. Usando longitud por defecto de 12 caracteres.");
                    PasswordGenerator.GenerateMultiplePasswords(count);
                }
            }
            else
            {
                Console.WriteLine("\n❌ Por favor, ingresa un número válido entre 1 y 50.");
            }
        }

        static void ValidateExistingPassword()
        {
            Console.Write("\nIngresa la contraseña a validar: ");
            string? password = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(password))
            {
                var strength = PasswordValidator.ValidatePassword(password);
                PasswordValidator.DisplayValidationResults(strength, password);

                if (!strength.IsValid)
                {
                    Console.WriteLine("\n💡 Sugerencia: Genera una nueva contraseña más segura usando la opción 1.");
                }
            }
            else
            {
                Console.WriteLine("\n❌ Por favor, ingresa una contraseña válida.");
            }
        }

        static void ShowSecurityTips()
        {
            Console.WriteLine("\n🛡️ CONSEJOS DE SEGURIDAD PARA CONTRASEÑAS");
            Console.WriteLine("═════════════════════════════════════════");
            Console.WriteLine("✅ Usa al menos 12 caracteres (preferiblemente 16+)");
            Console.WriteLine("✅ Incluye mayúsculas, minúsculas, números y símbolos");
            Console.WriteLine("✅ Evita información personal (nombres, fechas, etc.)");
            Console.WriteLine("✅ No uses la misma contraseña para múltiples cuentas");
            Console.WriteLine("✅ Cambia las contraseñas regularmente");
            Console.WriteLine("✅ Usa un gestor de contraseñas confiable");
            Console.WriteLine("✅ Habilita autenticación de dos factores cuando sea posible");
            Console.WriteLine("❌ Nunca compartas tus contraseñas");
            Console.WriteLine("❌ Evita usar contraseñas comunes como '123456' o 'password'");
            Console.WriteLine("❌ No uses patrones de teclado como 'qwerty' o '123abc'");
        }
    }
}