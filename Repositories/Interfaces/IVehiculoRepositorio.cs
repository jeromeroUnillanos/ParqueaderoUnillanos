using Parqueadero.Models;
using Parqueadero.Dtos;

namespace Parqueadero.Repositories.Interfaces;

public interface IVehiculoRepositorio : IGenericoRepositorio<Vehiculo>
{
    Task<Vehiculo?> ObtenerPorPlaca(string placa);
    IQueryable<Vehiculo> ObtenerPorUsuario(int usuarioId);
    Task<UbicacionVehiculoDto?> ObtenerUbicacionPorPlacaAsync(string placa);
}