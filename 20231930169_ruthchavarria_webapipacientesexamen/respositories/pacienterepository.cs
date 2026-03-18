using models;
using data;
using Microsoft.EntityFrameworkCore;

namespace repositories;

public class pacienterepository
{
    private readonly appdbcontext _context;

    public pacienterepository(appdbcontext context)
    {
        _context = context;
    }

    public async Task<List<paciente>> obtenerall() => await _context.pacientes.ToListAsync();

    public async Task<paciente> obtenerporid(int id) => await _context.pacientes.FindAsync(id);

    public async Task<string> guardar(paciente p)
    {
        // validaciones del examen
        if (string.IsNullOrEmpty(p.nombrecompleto)) return "error: nombre no puede estar vacío.";
        if (p.numeroidentidad.Length != 13) return "error: identidad debe tener 13 caracteres.";
        if (p.telefono.Length < 8) return "error: el teléfono debe tener al menos 8 dígitos.";
        if (p.fechanacimiento > DateTime.Now) return "error: fecha de nacimiento no puede ser mayor a la actual.";

        _context.pacientes.Add(p);
        await _context.SaveChangesAsync();
        return "paciente guardado con éxito";
    }

    public async Task actualizar(paciente p)
    {
        _context.Entry(p).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task eliminar(int id)
    {
        var p = await _context.pacientes.FindAsync(id);
        if (p != null)
        {
            _context.pacientes.Remove(p);
            await _context.SaveChangesAsync();
        }
    }
}