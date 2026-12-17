using Inmobiliaria.Domain.Entities;
using Inmobiliaria.Domain.Models;

namespace Inmobiliaria.Domain.Interfaces
{
    public interface IPropiedadRepository
    {
        Task<List<Propiedad>> GetAllAsync();
        Task<Propiedad?> GetByIdAsync(int id);
        Task<IEnumerable<Propiedad>> GetActivasAsync();
        Task<List<PropiedadListado>> GetListadoAsync();

        Task<Propiedad> AddAsync(Propiedad propiedad);
        Task UpdateAsync(Propiedad propiedad);
        Task DeleteAsync(int id);

        Task AddImagenAsync(ImagenPropiedad imagen);
        Task DeleteImagenAsync(int imagenId);

        Task<Propiedad?> GetBySlugAsync(string slug);
    }
}