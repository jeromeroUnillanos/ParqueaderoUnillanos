using Microsoft.EntityFrameworkCore;
using Parqueadero.Models;
using Parqueadero.Repositories.Interfaces;
using Parqueadero.Dtos;

namespace Parqueadero.Repositories;

public class VehiculoRepositorio : GenericoRepositorio<Vehiculo>, IVehiculoRepositorio
{
    public VehiculoRepositorio(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Vehiculo?> ObtenerPorPlaca(string placa) 
        => await Entities
            .FirstOrDefaultAsync(v => v.Placa.ToUpper() == (placa ?? string.Empty).Trim().ToUpper());

    public IQueryable<Vehiculo> ObtenerPorUsuario(int usuarioId) 
        => Entities.Where(v => v.UsuarioId == usuarioId);

    public override IQueryable<Vehiculo> ObtenerTodo() 
        => Entities
        .Include(v => v.Usuario);

    public async Task<UbicacionVehiculoDto?> ObtenerUbicacionPorPlacaAsync(string placa)
    {
        var reservaActiva = await _context.Reservas
            .Where(r => r.Vehiculo!.Placa == placa && r.Estado == EstadoReserva.Activa)
            .OrderByDescending(r => r.HoraEntrada)
            .FirstOrDefaultAsync();

        if (reservaActiva == null)
            return null;

        var vehiculo = reservaActiva.Vehiculo;
        var zona = reservaActiva.Zona;
        var piso = zona?.Piso;
        var parqueadero = piso?.Parqueadero;

        return new UbicacionVehiculoDto
        {
            VehiculoId = vehiculo!.Id,
            Placa = vehiculo.Placa,
            TipoVehiculo = vehiculo.TipoVehiculo.ToString(),
            ParqueaderoId = parqueadero?.Id,
            ParqueaderoNombre = parqueadero?.Nombre,
            Direccion = parqueadero?.Direccion,
            Latitud = parqueadero?.Latitud,
            Longitud = parqueadero?.Longitud,
            PisoNumero = piso?.Numero,
            ZonaId = zona?.Id,
            ZonaCodigo = zona?.Codigo,
            ZonaNombre = zona?.Nombre,
            EstadoZona = zona?.Estado.ToString(),
            HoraEntrada = reservaActiva.HoraEntrada
        };
    }
}
