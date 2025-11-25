using Microsoft.EntityFrameworkCore;
using Parqueadero.Models;
using Parqueadero.Repositories.Interfaces;
using Parqueadero.Dtos;

namespace Parqueadero.Repositories;

public class ParqueaderoRepositorio : GenericoRepositorio<Models.Parqueadero>, IParqueaderoRepositorio
{
    private readonly IPisosRepositorio _pisosRepositorio;
    public ParqueaderoRepositorio(ApplicationDbContext context, IPisosRepositorio pisosRepositorio) : base(context)
    {
        _pisosRepositorio = pisosRepositorio;
    }

    public override async Task<Models.Parqueadero?> ObtenerPorId(int id)
    {
        return await _context.Parqueaderos
            .Include(p => p.Empresa)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public override IQueryable<Models.Parqueadero> ObtenerTodo()
    {
        return _context.Parqueaderos
            .Include(p => p.Empresa);
    }

    public IQueryable<Models.Parqueadero> ObtenerTodoPorEmpresa(int empresaId)
    {
        return _context.Parqueaderos
            .Include(p => p.Empresa)
            .Where(p => p.EmpresaId == empresaId);
    }

    public IQueryable<Models.Parqueadero> ObtenerParqueaderosPorEmpresa(int empresaId)
    {
        return _context.Parqueaderos
            .Include(p => p.Empresa)
            .Where(p => p.EmpresaId == empresaId);
    }
    
    public async Task<DisponibilidadDto?> ObtenerDisponibilidadAsync(int parqueaderoId)
    {
        var parqueadero = await _context.Parqueaderos
            .Where(p => p.Id == parqueaderoId)
            .Select(p => new { p.Id, p.Nombre })
            .FirstOrDefaultAsync();

        if (parqueadero == null)
            return null;

        var pisos = await _context.Pisos
            .Where(pi => pi.ParqueaderoId == parqueaderoId)
            .Select(pi => new PisoDisponibilidadDto
            {
                PisoId = pi.Id,
                Numero = pi.Numero,
                TotalZonas = pi.Zonas.Count(),
                Libres = pi.Zonas.Count(z => z.Estado == EstadoPlaza.Libre),
                Ocupadas = pi.Zonas.Count(z => z.Estado == EstadoPlaza.Ocupada),
                Reservadas = pi.Zonas.Count(z => z.Estado == EstadoPlaza.Reservada)
            })
            .ToListAsync();

        return new DisponibilidadDto
        {
            ParqueaderoId = parqueadero.Id,
            Nombre = parqueadero.Nombre,
            Pisos = pisos
        };
    }
    
}