using System.Text.RegularExpressions;
using Inmobiliaria.Domain.Helpers;
using Inmobiliaria.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inmobiliaria.API.Data
{
    /// <summary>
    /// Pasa los slugs que todavía tienen el formato viejo al formato tipo-en-operacion-zona-ID.
    /// Corre al iniciar la API. Solo toca el campo Slug y solo de las propiedades que no cumplen el
    /// formato nuevo, así que si ya están normalizadas no cambia nada (y no vuelve a modificar las URLs
    /// de las que se editaron después). Los enlaces viejos siguen funcionando: la ficha se resuelve por el ID final.
    /// </summary>
    public static class SlugMigracion
    {
        private static readonly Regex FormatoNuevo = new(
            @"^(casa|departamento|terreno|local|oficina|ph|galpon|campo|quinta|propiedad)-en-(venta|alquiler)-[a-z0-9-]+-\d{3,}$",
            RegexOptions.Compiled);

        public static async Task NormalizarAsync(ApplicationDbContext context)
        {
            var propiedades = await context.Propiedades.ToListAsync();
            var cambiadas = 0;

            foreach (var propiedad in propiedades)
            {
                if (!string.IsNullOrEmpty(propiedad.Slug) && FormatoNuevo.IsMatch(propiedad.Slug)) continue;
                propiedad.Slug = SlugHelper.GenerateSlug(propiedad);
                cambiadas++;
            }

            if (cambiadas > 0) await context.SaveChangesAsync();
            Console.WriteLine($"Slugs normalizados: {cambiadas} de {propiedades.Count}");
        }
    }
}
