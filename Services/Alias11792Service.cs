using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Api11792.Services;

public class Alias11792Service
{
    private int _counter = 0; // contador incremental por request/ejecución

    public List<string> GenerarAliases(List<string> nombres)
    {
        if (nombres == null || nombres.Count == 0)
            throw new ArgumentException("El arreglo 'nombres' no puede estar vacío.");

        var resultado = new List<string>(nombres.Count);

        foreach (var nombreCompleto in nombres)
        {
            // Validación: al menos 2 palabras
            var tokens = Regex.Split((nombreCompleto ?? string.Empty).Trim(), @"\s+")
                              .Where(t => !string.IsNullOrWhiteSpace(t))
                              .ToArray();

            if (tokens.Length < 2)
                throw new ArgumentException($"Cada nombre debe tener al menos 2 palabras. Error en: '{nombreCompleto}'.");

            var primerNombre = tokens[0];
            var primerApellido = tokens[^1]; // último token como "primer apellido" (como en el ejemplo)

            // Normalizar: minúsculas, sin acentos, solo letras
            var inicial = Normalizar(primerNombre).FirstOrDefault();
            var apellido = Normalizar(primerApellido);

            if (inicial == default(char) || string.IsNullOrEmpty(apellido))
                throw new ArgumentException($"Nombre inválido: '{nombreCompleto}'.");

            // Incremental global de 3 dígitos
            var num = System.Threading.Interlocked.Increment(ref _counter);
            var alias = $"{inicial}{apellido}{num:D3}";

            resultado.Add(alias);
        }

        return resultado;
    }

    private static string Normalizar(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return string.Empty;

        // Quitar acentos
        var formD = texto.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var ch in formD)
        {
            var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (uc != UnicodeCategory.NonSpacingMark)
                sb.Append(ch);
        }
        var sinAcentos = sb.ToString().Normalize(NormalizationForm.FormC);

        // Minúsculas y solo letras
        var limpio = new string(sinAcentos
            .ToLowerInvariant()
            .Where(c => char.IsLetter(c))
            .ToArray());

        return limpio;
    }
}
