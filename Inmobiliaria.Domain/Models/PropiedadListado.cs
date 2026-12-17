namespace Inmobiliaria.Domain.Models
{
    /// <summary>Datos mínimos de una propiedad para los listados y tarjetas (sin la ficha completa).</summary>
    public class PropiedadListado
    {
        public int Id { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public int Tipo { get; set; }
        public string EstadoOperacion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public string Moneda { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Barrio { get; set; } = string.Empty;
        public string Ciudad { get; set; } = string.Empty;
        public int Ambientes { get; set; }
        public int Dormitorios { get; set; }
        public int Baños { get; set; }
        public int Cocheras { get; set; }
        public double SuperficieTotal { get; set; }
        public bool PagaExpensas { get; set; }
        public bool PagaTasas { get; set; }
        public bool EsDestacada { get; set; }
        public DateTime FechaCreacion { get; set; }

        /// <summary>Solo la primera foto (la que se muestra en la tarjeta).</summary>
        public List<ImagenListado> Imagenes { get; set; } = new();
    }

    public class ImagenListado
    {
        public int Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public int PropiedadId { get; set; }
    }
}
