using Inmobiliaria.Domain.Entities;
using Inmobiliaria.Domain.Models;
using Inmobiliaria.Domain.Interfaces;
using Inmobiliaria.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inmobiliaria.Infrastructure.Repositories
{
    public class PropiedadRepository : IPropiedadRepository
    {
        private readonly ApplicationDbContext _context;

        public PropiedadRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Propiedad>> GetAllAsync()
        {
            return await _context.Propiedades
                                 .Include(p => p.Imagenes.OrderBy(i => i.Orden))
                                 .ToListAsync();
        }

        public async Task<Propiedad?> GetByIdAsync(int id)
        {
            return await _context.Propiedades
                                 .Include(p => p.Imagenes.OrderBy(i => i.Orden))
                                 .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<PropiedadListado>> GetListadoAsync()
        {
            // Proyección: la base solo devuelve los campos de la tarjeta y la primera foto
            return await _context.Propiedades
                .Where(p => p.Activa)
                .OrderByDescending(p => p.FechaCreacion)
                .Select(p => new PropiedadListado
                {
                    Id = p.Id,
                    Slug = p.Slug,
                    Titulo = p.Titulo,
                    Tipo = (int)p.Tipo,
                    EstadoOperacion = p.EstadoOperacion,
                    Precio = p.Precio,
                    Moneda = p.Moneda,
                    Direccion = p.Direccion,
                    Barrio = p.Barrio,
                    Ciudad = p.Ciudad,
                    Ambientes = p.Ambientes,
                    Dormitorios = p.Dormitorios,
                    Baños = p.Baños,
                    Cocheras = p.Cocheras,
                    SuperficieTotal = p.SuperficieTotal,
                    PagaExpensas = p.PagaExpensas,
                    PagaTasas = p.PagaTasas,
                    EsDestacada = p.EsDestacada,
                    FechaCreacion = p.FechaCreacion,
                    Imagenes = p.Imagenes.OrderBy(i => i.Orden).Take(1)
                        .Select(i => new ImagenListado { Id = i.Id, Url = i.Url, PropiedadId = i.PropiedadId })
                        .ToList()
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<Propiedad>> GetActivasAsync()
        {
            return await _context.Propiedades
                                 .Include(p => p.Imagenes.OrderBy(i => i.Orden))
                                 .Where(p => p.Activa == true)
                                 .OrderByDescending(p => p.FechaCreacion)
                                 .ToListAsync();
        }

        public async Task<Propiedad> AddAsync(Propiedad propiedad)
        {
            await _context.Propiedades.AddAsync(propiedad);
            await _context.SaveChangesAsync();
            return propiedad;
        }

        public async Task UpdateAsync(Propiedad propiedad)
        {
            _context.Propiedades.Update(propiedad);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var propiedad = await _context.Propiedades.FindAsync(id);
            if (propiedad != null)
            {
                _context.Propiedades.Remove(propiedad);
                await _context.SaveChangesAsync();
            }
        }

        public async Task AddImagenAsync(ImagenPropiedad imagen)
        {
            await _context.ImagenesPropiedades.AddAsync(imagen);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteImagenAsync(int imagenId)
        {
            var imagen = await _context.ImagenesPropiedades.FindAsync(imagenId);

            if (imagen != null)
            {
                _context.ImagenesPropiedades.Remove(imagen);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Propiedad?> GetBySlugAsync(string slug)
        {
            return await _context.Propiedades
                                 .Include(p => p.Imagenes.OrderBy(i => i.Orden))
                                 .FirstOrDefaultAsync(p => p.Slug == slug);
        }
    }
}