# 🔐 Generador de Contraseñas Seguras (.NET)

Un algoritmo robusto y seguro para generar contraseñas criptográficamente seguras con validación avanzada de fortaleza, desarrollado en C# con .NET.

![.NET](https://img.shields.io/badge/.NET-6.0+-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-yellow.svg?style=for-the-badge)
![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20Linux%20%7C%20macOS-blue?style=for-the-badge)

## 📋 Tabla de Contenidos

- [Características](#-características)
- [Instalación](#-instalación)
- [Uso](#-uso)
- [Ejemplos](#-ejemplos)
- [Estructura del Proyecto](#-estructura-del-proyecto)
- [Algoritmo de Seguridad](#-algoritmo-de-seguridad)
- [API](#-api)
- [Contribuir](#-contribuir)
- [Licencia](#-licencia)

## 🚀 Características

### 🔐 **Generación Criptográficamente Segura**
- Utiliza `System.Security.Cryptography.RandomNumberGenerator` para máxima entropía
- Garantiza al menos un carácter de cada tipo requerido (mayúscula, minúscula, número, símbolo especial)
- Longitud mínima configurable (por defecto 12 caracteres)

### 🛡️ **Validaciones Avanzadas de Seguridad**
- **Prevención de patrones comunes**: Evita palabras del diccionario como "password", "admin", "123456"
- **Detección de secuencias**: Bloquea patrones secuenciales como "abc", "123", "qwerty"
- **Control de repetición**: Limita caracteres repetidos consecutivos
- **Análisis de fortaleza**: Sistema de puntuación de 0-100 con clasificación por niveles

### 🎯 **Interfaz Interactiva**
- Menú intuitivo en consola
- Generación de contraseñas individuales o múltiples
- Validación de contraseñas existentes
- Consejos de seguridad integrados
- Reportes detallados de análisis de fortaleza

### 📊 **Sistema de Métricas**
- **5 niveles de fortaleza**: Muy Débil, Débil, Media, Fuerte, Muy Fuerte
- **Puntuación detallada**: Basada en longitud, variedad y complejidad
- **Validación completa**: Verifica todos los criterios de seguridad estándar

## 💻 Instalación

### Prerrequisitos

- [.NET SDK 6.0+](https://dotnet.microsoft.com/download)
- Visual Studio Code (recomendado) o cualquier IDE compatible con .NET

### Clonar e Instalar

```bash
# Clonar el repositorio
git clone https://github.com/brodznodev/password-generator-net.git
cd password-generator-net

# Compilar el proyecto
dotnet build

# Ejecutar la aplicación
dotnet run
```

### Instalación Global (Opcional)

```bash
# Empaquetar como herramienta global
dotnet pack
dotnet tool install --global --add-source ./nupkg SecurePasswordGenerator
```

## 🎮 Uso

### Ejecución Básica

```bash
dotnet run
```

### Menú Interactivo

Una vez ejecutado, el programa ofrece las siguientes opciones:

```
🔐 GENERADOR DE CONTRASEÑAS SEGURAS
═══════════════════════════════════════

🎯 ¿Qué deseas hacer?
1. Generar una contraseña segura
2. Generar múltiples contraseñas
3. Validar una contraseña existente
4. Ver consejos de seguridad
5. Salir
```

### Uso Programático

```csharp
using SecurePasswordGenerator;

// Generar una contraseña de 16 caracteres
string password = PasswordGenerator.GenerateSecurePassword(16);
Console.WriteLine($"Contraseña generada: {password}");

// Validar una contraseña
var strength = PasswordValidator.ValidatePassword("MiContraseña123!");
Console.WriteLine($"¿Es válida? {strength.IsValid}");
Console.WriteLine($"Puntuación: {strength.Score}/100");
```

## 📸 Ejemplos

### Generación de Contraseña Única

```
🎉 Contraseña generada: K7@mP9#vQ2$nX8wR

🔍 ANÁLISIS DE FORTALEZA DE CONTRASEÑA
═══════════════════════════════════════
Contraseña: K7@mP9#vQ2$nX8wR
Longitud: 16 caracteres

📋 Criterios de Validación:
   ✓ Longitud mínima (12+): ✅
   ✓ Mayúsculas: ✅
   ✓ Minúsculas: ✅
   ✓ Números: ✅
   ✓ Caracteres especiales: ✅
   ✓ Sin patrones comunes: ✅
   ✓ Sin repeticiones excesivas: ✅

📊 Puntuación: 95/100
🎯 Nivel de Fortaleza: 🟢 MUY FUERTE
🛡️ Estado: ✅ VÁLIDA
```

### Generación Múltiple

```
🔐 Generando 5 contraseñas seguras de 14 caracteres:

┌─────┬────────────────────────────────────────┐
│ No. │ Contraseña                             │
├─────┼────────────────────────────────────────┤
│   1 │ M8@kL5#rT9$pN2                        │
│   2 │ V3!nH7%wQ4*mB6                        │
│   3 │ S1&jK9#uF2@xC8                        │
│   4 │ R4%dG6*lY1#eP3                        │
│   5 │ A7@bI9!sW5$oT2                        │
└─────┴────────────────────────────────────────┘
```

## 📁 Estructura del Proyecto

```
password-generator-net/
├── 📄 Program.cs                 # Archivo principal y menú interactivo
├── 🔐 PasswordGenerator.cs       # Lógica de generación segura
├── 🔍 PasswordValidator.cs       # Validación y análisis de fortaleza
├── 📋 password-generator-net.csproj  # Configuración del proyecto
├── 📖 README.md                  # Documentación
├── 📜 LICENSE                    # Licencia MIT
└── 📂 bin/                       # Archivos compilados
```

## 🔬 Algoritmo de Seguridad

### Proceso de Generación

1. **Inicialización Segura**: Utiliza `RandomNumberGenerator` para entropía criptográfica
2. **Garantía de Variedad**: Asegura al menos un carácter de cada tipo requerido
3. **Relleno Aleatorio**: Completa la longitud con caracteres aleatorios de todos los tipos
4. **Mezcla Criptográfica**: Aplica el algoritmo Fisher-Yates con RNG seguro
5. **Validación de Seguridad**: Verifica que no contenga patrones débiles

### Conjuntos de Caracteres

```csharp
Minúsculas:    abcdefghijklmnopqrstuvwxyz                    (26 caracteres)
Mayúsculas:    ABCDEFGHIJKLMNOPQRSTUVWXYZ                    (26 caracteres)
Números:       0123456789                                     (10 caracteres)
Especiales:    !@#$%^&*()_+-=[]{}|;':",./<>?                (30 caracteres)
                                                    Total: 92 caracteres únicos
```

### Patrones Bloqueados

- **Palabras comunes**: password, admin, 123456, qwerty, etc.
- **Secuencias**: abc, 123, qwe, asd, zxc, etc.
- **Repeticiones**: Más de 2 caracteres consecutivos idénticos
- **Patrones de teclado**: Secuencias de teclas adyacentes

### Cálculo de Puntuación

| Criterio | Puntos | Descripción |
|----------|--------|-------------|
| Longitud | 0-50 | 2 puntos por carácter (máx. 25 chars) |
| Minúsculas | +10 | Presencia de letras minúsculas |
| Mayúsculas | +10 | Presencia de letras mayúsculas |
| Números | +10 | Presencia de dígitos |
| Especiales | +15 | Presencia de símbolos especiales |
| Longitud extra | +10 | Si supera 16 caracteres |
| Complejidad | +5 | Patrones complejos detectados |
| Patrones comunes | -20 | Penalización por patrones débiles |
| Repeticiones | -15 | Penalización por caracteres repetidos |

## 📚 API

### Clase `PasswordGenerator`

```csharp
// Generar contraseña con longitud específica
public static string GenerateSecurePassword(int length = 12)

// Generar múltiples contraseñas con formato tabular
public static void GenerateMultiplePasswords(int count, int length = 12)
```

### Clase `PasswordValidator`

```csharp
// Validar y analizar fortaleza de contraseña
public static PasswordStrength ValidatePassword(string password)

// Mostrar resultados detallados de validación
public static void DisplayValidationResults(PasswordStrength strength, string password)
```

### Clase `PasswordStrength`

```csharp
public class PasswordStrength
{
    public bool HasMinimumLength { get; set; }      // ¿Cumple longitud mínima?
    public bool HasUpperCase { get; set; }          // ¿Contiene mayúsculas?
    public bool HasLowerCase { get; set; }          // ¿Contiene minúsculas?
    public bool HasNumbers { get; set; }            // ¿Contiene números?
    public bool HasSpecialChars { get; set; }       // ¿Contiene símbolos?
    public bool HasNoCommonPatterns { get; set; }   // ¿Sin patrones comunes?
    public bool HasNoRepeatingChars { get; set; }   // ¿Sin repeticiones?
    public bool IsValid { get; set; }               // ¿Es válida globalmente?
    public int Score { get; set; }                  // Puntuación 0-100
    public StrengthLevel Level { get; set; }        // Nivel de fortaleza
}
```

## 🤝 Contribuir

¡Las contribuciones son bienvenidas! Por favor, sigue estos pasos:

1. **Fork** el proyecto
2. **Crea** una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. **Commit** tus cambios (`git commit -m 'Add: Nueva característica increíble'`)
4. **Push** a la rama (`git push origin feature/AmazingFeature`)
5. **Abre** un Pull Request

### Estándares de Código

- Seguir las convenciones de C# y .NET
- Incluir comentarios XML para métodos públicos
- Agregar tests unitarios para nuevas funcionalidades
- Mantener la cobertura de código > 90%

### Reportar Bugs

Utiliza las [GitHub Issues](https://github.com/brodznodev/password-generator-net/issues) con la plantilla de bug report.

## 📄 Licencia

Este proyecto está licenciado bajo la Licencia MIT - ver el archivo [LICENSE](LICENSE) para más detalles.

```
MIT License

Copyright (c) 2025 Bayron Rodezno

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

---

## 🌟 Agradecimientos

- Inspirado en las mejores prácticas de seguridad de OWASP
- Algoritmos basados en recomendaciones de NIST
- Comunidad de desarrolladores de .NET

## 📊 Stats del Proyecto

![GitHub stars](https://img.shields.io/github/stars/brodznodev/password-generator-net?style=social)
![GitHub forks](https://img.shields.io/github/forks/brodznodev/password-generator-net?style=social)
![GitHub issues](https://img.shields.io/github/issues/brodznodev/password-generator-net)
![GitHub pull requests](https://img.shields.io/github/issues-pr/brodznodev/password-generator-net)

---

<div align="center">
  <p>Desarrollado con ❤️ y ☕ para la comunidad</p>
  <p>¿Te gusta el proyecto? ¡Deja una ⭐!</p>
</div>