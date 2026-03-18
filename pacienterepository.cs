namespace repositories;

using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

public class pacienterepository
{
    private readonly appdbcontext _context;

    public pacienterepository(appdbcontext context)
    {
        _context = context;
    }

    // esto es para ver todos los pacientes que metimos en sql
    public async Task<List<paciente>> obtenerall()
    {
        return await _context.pacientes.ToListAsync();
    }

    // aquí es donde validamos lo que pide el examen
    public async Task<string> guardar(paciente p)
    {
        // validación: identidad debe tener 13 caracteres
        if (p.numeroidentidad.Length != 13)
        {
            return "error: la identidad debe tener exactamente 13 caracteres.";
        }

        // validación: teléfono debe tener 8 caracteres
        if (p.telefono.Length != 8)
        {
            return "error: el teléfono debe tener exactamente 8 caracteres.";
        }

        _context.pacientes.Add(p);
        await _context.SaveChangesAsync();
        return "paciente guardado con éxito";
    }
}