using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using ProyectoTechExpertWEB2.Models;
using ProyectoTechExpertWEB2.Repositories;

namespace ProyectoTechExpertWEB2.Controllers;

[Authorize]
public class ClientesController : Controller
{
    private readonly IRepositorioCliente _repoCliente;

    public ClientesController(IRepositorioCliente repoCliente)
    {
        _repoCliente = repoCliente;
    }

    [HttpGet]
    public IActionResult Index(string? q, int pagina = 1)
    {
        var resultado = _repoCliente.ListarPaginado(q, pagina, tamanoPagina: 5);
        ViewData["Busqueda"] = q;
        return View(resultado);
    }

    [HttpGet]
    public IActionResult Buscar(string? q, int pagina = 1)
    {
        var resultado = _repoCliente.ListarPaginado(q, pagina, tamanoPagina: 5);
        return Json(resultado);
    }

    [HttpGet]
    public IActionResult Crear()
    {
        return View(new Cliente());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(Cliente model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            _repoCliente.Crear(model);
            TempData["Exito"] = "Cliente registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            ModelState.AddModelError(nameof(model.DNI), "Ya existe un cliente registrado con ese DNI (activo o dado de baja).");
            return View(model);
        }
    }

    [HttpGet]
    public IActionResult Editar(int id)
    {
        var cliente = _repoCliente.ObtenerPorId(id);
        if (cliente == null) return NotFound();

        return View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(int id, Cliente model)
    {
        if (id != model.IdCliente) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        try
        {
            var filas = _repoCliente.Actualizar(model);
            if (filas == 0) return NotFound();

            TempData["Exito"] = "Cliente actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            ModelState.AddModelError(nameof(model.DNI), "Ya existe otro cliente registrado con ese DNI.");
            return View(model);
        }
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Eliminar(int id)
    {
        var filas = _repoCliente.BajaLogica(id);
        TempData[filas > 0 ? "Exito" : "Error"] = filas > 0
            ? "Cliente dado de baja correctamente."
            : "No se encontró el cliente.";
        return RedirectToAction(nameof(Index));
    }
}