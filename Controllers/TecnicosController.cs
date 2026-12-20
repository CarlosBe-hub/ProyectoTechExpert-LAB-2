using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using ProyectoTechExpertWEB2.Models;
using ProyectoTechExpertWEB2.Repositories;

namespace ProyectoTechExpertWEB2.Controllers;

[Authorize(Roles = "Administrador")]
public class TecnicosController : Controller
{
    private readonly IRepositorioTecnico _repoTecnico;

    public TecnicosController(IRepositorioTecnico repoTecnico)
    {
        _repoTecnico = repoTecnico;
    }

    [HttpGet]
    public IActionResult Index(string? q, int pagina = 1)
    {
        var resultado = _repoTecnico.ListarPaginado(q, pagina, tamanoPagina: 5);
        ViewData["Busqueda"] = q;
        return View(resultado);
    }

    [HttpGet]
    public IActionResult Buscar(string? q, int pagina = 1)
    {
        var resultado = _repoTecnico.ListarPaginado(q, pagina, tamanoPagina: 5);
        return Json(resultado);
    }

    [HttpGet]
    public IActionResult Crear()
    {
        return View(new Tecnico());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(Tecnico model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            _repoTecnico.Crear(model);
            TempData["Exito"] = "Técnico creado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            ModelState.AddModelError(nameof(model.Email), "Ya existe un técnico registrado con ese email (activo o dado de baja).");
            return View(model);
        }
    }

    [HttpGet]
    public IActionResult Editar(int id)
    {
        var tecnico = _repoTecnico.ObtenerPorId(id);
        if (tecnico == null) return NotFound();

        return View(tecnico);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(int id, Tecnico model)
    {
        if (id != model.IdTecnico) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        try
        {
            var filas = _repoTecnico.Actualizar(model);
            if (filas == 0) return NotFound();

            TempData["Exito"] = "Técnico actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            ModelState.AddModelError(nameof(model.Email), "Ya existe otro técnico registrado con ese email.");
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Eliminar(int id)
    {
        var filas = _repoTecnico.BajaLogica(id);
        TempData[filas > 0 ? "Exito" : "Error"] = filas > 0
            ? "Técnico dado de baja correctamente."
            : "No se encontró el técnico.";
        return RedirectToAction(nameof(Index));
    }
}