using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace Inmobiliaria.API.Filters
{
    public static class CacheKeys
    {
        public const string ListadoPropiedades = "propiedades-listado";
    }

    /// <summary>
    /// Después de cualquier acción que modifica datos (POST, PUT, DELETE) borra el caché del listado,
    /// así lo que se edita en el panel aparece enseguida en el sitio.
    /// </summary>
    public class InvalidarListadoFilter : IActionFilter
    {
        private readonly IMemoryCache _cache;
        public InvalidarListadoFilter(IMemoryCache cache) => _cache = cache;

        public void OnActionExecuting(ActionExecutingContext context) { }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            if (!HttpMethods.IsGet(context.HttpContext.Request.Method))
                _cache.Remove(CacheKeys.ListadoPropiedades);
        }
    }
}
