using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Inmobiliaria.Domain.Entities;

namespace Inmobiliaria.Domain.Helpers
{
    public static class SlugHelper
    {
        // OJO: el sitio guarda y muestra el tipo con esta numeración (la misma que usa el frontend en
        // src/types/propiedad.ts), que NO coincide con el orden del enum TipoPropiedad.
        private static string EtiquetaTipo(int tipo) => tipo switch
        {
            0 => "casa",
            1 => "departamento",
            2 => "terreno",
            3 => "local",
            4 => "oficina",
            5 => "ph",
            6 => "galpon",
            7 => "campo",
            8 => "quinta",
            _ => "propiedad"
        };

        /// <summary>
        /// Formato: tipo-en-operacion-barrio-ciudad-ID, por ejemplo departamento-en-venta-centro-parana-024.
        /// El número final es el ID de la propiedad: es lo que identifica la ficha aunque el resto cambie.
        /// </summary>
        public static string GenerateSlug(Propiedad p)
        {
            var operacion = string.Equals(p.EstadoOperacion, "Alquiler", StringComparison.OrdinalIgnoreCase) ? "alquiler" : "venta";
            var barrio = Limpiar(p.Barrio);
            var ciudad = Limpiar(string.IsNullOrWhiteSpace(p.Ciudad) ? "parana" : p.Ciudad);

            var partes = new List<string> { EtiquetaTipo((int)p.Tipo), "en", operacion };
            if (barrio.Length > 0 && barrio != ciudad) partes.Add(barrio);
            partes.Add(ciudad);

            return $"{string.Join("-", partes)}-{p.Id:D3}";
        }

        /// <summary>Obtiene el ID del final de un slug (viejo o nuevo): "...-024" devuelve 24.</summary>
        public static int? ExtraerId(string slug)
        {
            var m = Regex.Match(slug ?? string.Empty, @"-(\d+)$");
            return m.Success && int.TryParse(m.Groups[1].Value, out var id) ? id : null;
        }

        private static string Limpiar(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return string.Empty;

            var normalizado = texto.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in normalizado)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            }

            var str = sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant().Trim();
            str = Regex.Replace(str, @"[^a-z0-9\s-]", "");
            str = Regex.Replace(str, @"\s+", "-");
            str = Regex.Replace(str, @"-+", "-").Trim('-');
            return str;
        }
    }
}
