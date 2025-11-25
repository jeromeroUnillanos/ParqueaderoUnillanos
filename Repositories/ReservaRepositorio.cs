using Microsoft.EntityFrameworkCore;
using Parqueadero.Models;
using Parqueadero.Repositories.Interfaces;

namespace Parqueadero.Repositories;

public class ReservaRepositorio : GenericoRepositorio<Reserva>, IReservaRepositorio
{
    public ReservaRepositorio(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Reserva?> ObtenerPorPlacaConEstadoActivo(string placa)
    {
#pragma warning disable CS8602
        return await Entities
            .Include(r => r.Vehiculo)
            .Where(r => r.Vehiculo != null && r.Vehiculo.Placa == placa && r.Estado == EstadoReserva.Activa)
            .FirstOrDefaultAsync();
#pragma warning restore CS8602
    }

    public override IQueryable<Reserva> ObtenerTodo()
        => Entities
            .Include(r => r.Vehiculo)
            .Include(r => r.Zona)
            .Include(r => r.Usuario);

    public override async Task<Reserva?> ObtenerPorId(int id)
    {
#pragma warning disable CS8602
        return await Entities
            .Include(r => r.Vehiculo)
            .Include(r => r.Zona)
            .Include(r => r.Usuario)
                .ThenInclude(u => u.PlanEspecial)
            .FirstOrDefaultAsync(r => r.Id == id);
#pragma warning restore CS8602
    }

    public async Task<bool> CancelarReserva(int id)
    {
        var reserva = await ObtenerPorId(id);
        if (reserva == null)
        {
            throw new Exception("Reserva no encontrada");
        }
        reserva.Estado = EstadoReserva.Cancelada;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> FinalizarReserva(int id)
    {
        var reserva = await ObtenerPorId(id);
        if (reserva == null)
        {
            throw new Exception("Reserva no encontrada");
        }
        reserva.Estado = EstadoReserva.Finalizada;
        reserva.HoraSalida = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public IQueryable<Reserva> ObtenerReservasActivasPorZona(int zonaId)
    {
        #pragma warning disable CS8602
        return Entities
            .Include(r => r.Vehiculo)
            .Include(r => r.Usuario)
            .Include(r => r.Zona)
            .ThenInclude(z => z.Piso)
            .Where(r => r.ZonaId == zonaId && r.Estado == EstadoReserva.Activa);
        #pragma warning restore CS8602
    }

    public IQueryable<Reserva> ObtenerReservasActivasPorParqueadero(int parqueaderoId)
    {
        #pragma warning disable CS8602
        return Entities
            .Include(r => r.Vehiculo)
            .Include(r => r.Usuario)
            .Include(r => r.Zona)
            .ThenInclude(z => z.Piso)
            .Where(r => r.Zona != null && r.Zona.Piso != null && r.Zona.Piso.ParqueaderoId == parqueaderoId && r.Estado == EstadoReserva.Activa);
        #pragma warning restore CS8602
    }
}