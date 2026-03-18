using Microsoft.AspNetCore.Mvc;
using models;
using repositories;

namespace controllers;

[ApiController]
[Route("api/[controller]")]
public class pacientescontroller : ControllerBase
{
    private readonly pacienterepository _repo;
    public pacientescontroller(pacienterepository repo) { _repo = repo; }

    [HttpGet]
    public async Task<ActionResult> GetAll() => Ok(await _repo.obtenerall());

    [HttpGet("{id}")]
    public async Task<ActionResult> GetById(int id) => Ok(await _repo.obtenerporid(id));

    [HttpPost]
    public async Task<ActionResult> Post(paciente p)
    {
        var res = await _repo.guardar(p);
        return res.Contains("error") ? BadRequest(res) : Ok(res);
    }

    [HttpPut]
    public async Task<ActionResult> Put(paciente p)
    {
        await _repo.actualizar(p);
        return Ok("actualizado");
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _repo.eliminar(id);
        return Ok("eliminado");
    }
}