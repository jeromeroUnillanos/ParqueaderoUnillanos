using Microsoft.EntityFrameworkCore;
using Parqueadero.Models;
using Parqueadero.Repositories.Interfaces;

namespace Parqueadero.Repositories;

public class OcrJobRepositorio : IOcrJobRepositorio
{
    private readonly ApplicationDbContext _context;

    public OcrJobRepositorio(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OcrJob> CreaAsync(OcrJob ocrJob)
    {
        _context.OcrJobs.Add(ocrJob);
        await _context.SaveChangesAsync();
        return ocrJob;
    }

    public async Task<OcrJob?> ObtenerPorIdAsync(int id)
    {
        return await _context.OcrJobs
            .Include(o => o.Reserva)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<IEnumerable<OcrJob>> ObtenerPendientesAsync()
    {
        return await _context.OcrJobs
            .Where(o => o.Estado == OcrJobStatus.Pendiente)
            .OrderBy(o => o.FechaCreacion)
            .ToListAsync();
    }

    public async Task<IEnumerable<OcrJob>> ObtenerPorEstadoAsync(OcrJobStatus estado)
    {
        return await _context.OcrJobs
            .Where(o => o.Estado == estado)
            .OrderBy(o => o.FechaCreacion)
            .ToListAsync();
    }

    public async Task ActualizarAsync(OcrJob ocrJob)
    {
        ocrJob.FechaActualizacion = DateTime.UtcNow;
        _context.OcrJobs.Update(ocrJob);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(int id)
    {
        var ocrJob = await _context.OcrJobs.FindAsync(id);
        if (ocrJob != null)
        {
            _context.OcrJobs.Remove(ocrJob);
            await _context.SaveChangesAsync();
        }
    }
}
