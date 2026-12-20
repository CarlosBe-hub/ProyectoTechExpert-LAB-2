using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySql.Data.MySqlClient;
using ProyectoTechExpertWEB2.Models;
using ProyectoTechExpertWEB2.Repositories;

namespace ProyectoTechExpertWEB2.Controllers;

[Authorize]
public class EquiposController : Controller
{
    private static readonly string[] ExtensionesPermitidas = [".jpg", ".jpeg", ".png", ".webp"];
    private const long TamanoMaxBytes = 2 * 1024 * 1024; // 2 MB

    private readonly IRepositorioEquipo _repoEquipo;
    private readonly IRepositorioCliente _repoCliente;
    private readonly IRepositorioTipoEquipo _repoTipoEquipo;
    private readonly IRepositorioMarca _repoMarca;
    private readonly IWebHostEnvironment _env;

    public EquiposController(
        IRepositorioEquipo repoEquipo,
        IRepositorioCliente repoCliente,
        IRepositorioTipoEquipo repoTipoEquipo,
        IRepositorioMarca repoMarca,
        IWebHostEnvironment env)
    {
        _repoEquipo = repoEquipo;
        _repoCliente = repoCliente;
        _repoTipoEquipo = repoTipoEquipo;
        _repoMarca = repoMarca;
        _env = env;
    }

    [HttpGet]
    public IActionResult Index(string? q, int? idCliente, int? idTipoEquipo, int pagina = 1)
    {
        var resultado = _repoEquipo.ListarPaginado(q, idCliente, idTipoEquipo, pagina, tamanoPagina: 5);
        ViewData["Busqueda"] = q;
        ViewData["IdCliente"] = idCliente;
        ViewData["IdTipoEquipo"] = idTipoEquipo;
        CargarTextoCliente(idCliente, incluirInactivos: true);
        ViewBag.TiposFiltro = new SelectList(_repoTipoEquipo.ListarActivos(), "IdTipoEquipo", "Nombre", idTipoEquipo);
        return View(resultado);
    }

    [HttpGet]
    public IActionResult Buscar(string? q, int? idCliente, int? idTipoEquipo, int pagina = 1)
    {
        var resultado = _repoEquipo.ListarPaginado(q, idCliente, idTipoEquipo, pagina, tamanoPagina: 5);
        return Json(resultado);
    }

    [HttpGet]
    public IActionResult Crear(int? idCliente = null)
    {
        var model = new Equipo { IdCliente = idCliente ?? 0 };
        CargarTextoCliente(idCliente, incluirInactivos: false);
        CargarCatalogosViewBag(null, null);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Equipo model, IFormFile? fotoArchivo)
    {
        if (model.IdCliente > 0 && _repoCliente.ObtenerPorId(model.IdCliente) == null)
            ModelState.AddModelError(nameof(model.IdCliente), "El cliente seleccionado no existe o está inactivo.");

        if (model.IdTipoEquipo > 0 && _repoTipoEquipo.ObtenerPorId(model.IdTipoEquipo) == null)
            ModelState.AddModelError(nameof(model.IdTipoEquipo), "El tipo de equipo seleccionado no existe o está inactivo.");

        if (model.IdMarca > 0 && _repoMarca.ObtenerPorId(model.IdMarca) == null)
            ModelState.AddModelError(nameof(model.IdMarca), "La marca seleccionada no existe o está inactiva.");

        var errorFoto = ValidarFoto(fotoArchivo);
        if (errorFoto != null)
            ModelState.AddModelError("fotoArchivo", errorFoto);

        if (!ModelState.IsValid)
        {
            CargarTextoCliente(model.IdCliente > 0 ? model.IdCliente : null, incluirInactivos: false);
            CargarCatalogosViewBag(model.IdTipoEquipo, model.IdMarca);
            return View(model);
        }

        if (fotoArchivo != null && fotoArchivo.Length > 0)
            model.Foto = await GuardarFotoAsync(fotoArchivo);

        _repoEquipo.Crear(model);
        TempData["Exito"] = "Equipo registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Editar(int id)
    {
        var equipo = _repoEquipo.ObtenerPorId(id);
        if (equipo == null) return NotFound();

        CargarTextoCliente(equipo.IdCliente, incluirInactivos: true);
        CargarCatalogosViewBag(equipo.IdTipoEquipo, equipo.IdMarca, equipo.IdTipoEquipo, equipo.IdMarca);
        return View(equipo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, Equipo model, IFormFile? fotoArchivo, bool quitarFoto = false)
    {
        if (id != model.IdEquipo) return BadRequest();

        var actual = _repoEquipo.ObtenerPorId(id);
        if (actual == null) return NotFound();

        var permitirClienteInactivo = model.IdCliente == actual.IdCliente;
        if (model.IdCliente > 0 && _repoCliente.ObtenerPorId(model.IdCliente, incluirInactivos: permitirClienteInactivo) == null)
            ModelState.AddModelError(nameof(model.IdCliente), "El cliente seleccionado no existe o está inactivo.");

        var permitirTipoInactivo = model.IdTipoEquipo == actual.IdTipoEquipo;
        if (model.IdTipoEquipo > 0 && _repoTipoEquipo.ObtenerPorId(model.IdTipoEquipo, incluirInactivos: permitirTipoInactivo) == null)
            ModelState.AddModelError(nameof(model.IdTipoEquipo), "El tipo de equipo seleccionado no existe o está inactivo.");

        var permitirMarcaInactivo = model.IdMarca == actual.IdMarca;
        if (model.IdMarca > 0 && _repoMarca.ObtenerPorId(model.IdMarca, incluirInactivos: permitirMarcaInactivo) == null)
            ModelState.AddModelError(nameof(model.IdMarca), "La marca seleccionada no existe o está inactiva.");

        var errorFoto = ValidarFoto(fotoArchivo);
        if (errorFoto != null)
            ModelState.AddModelError("fotoArchivo", errorFoto);

        if (!ModelState.IsValid)
        {
            model.Foto = actual.Foto;
            CargarTextoCliente(model.IdCliente > 0 ? model.IdCliente : null, incluirInactivos: permitirClienteInactivo);
            CargarCatalogosViewBag(model.IdTipoEquipo, model.IdMarca, actual.IdTipoEquipo, actual.IdMarca);
            return View(model);
        }

        model.Foto = actual.Foto;
        string? fotoAnteriorABorrar = null;

        if (fotoArchivo != null && fotoArchivo.Length > 0)
        {
            fotoAnteriorABorrar = actual.Foto;
            model.Foto = await GuardarFotoAsync(fotoArchivo);
        }
        else if (quitarFoto)
        {
            fotoAnteriorABorrar = actual.Foto;
            model.Foto = null;
        }

        _repoEquipo.Actualizar(model);
        if (fotoAnteriorABorrar != null)
            EliminarArchivoFoto(fotoAnteriorABorrar);

        TempData["Exito"] = "Equipo actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CrearMarca(string? nombre)
    {
        var limpio = nombre?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(limpio))
            return BadRequest(new { error = "Ingresá el nombre de la marca." });

        if (limpio.Length > 60)
            return BadRequest(new { error = "El nombre no puede superar los 60 caracteres." });

        try
        {
            var idMarca = _repoMarca.Crear(new Marca { Nombre = limpio });
            return Ok(new { idMarca, nombre = limpio });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            var existente = _repoMarca.ObtenerPorNombre(limpio);
            if (existente != null && !existente.Activo)
                return Conflict(new { error = $"La marca \"{existente.Nombre}\" ya existe pero está dada de baja." });

            return Conflict(new { error = $"La marca \"{existente?.Nombre ?? limpio}\" ya existe en la lista." });
        }
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Eliminar(int id)
    {
        var filas = _repoEquipo.BajaLogica(id);
        TempData[filas > 0 ? "Exito" : "Error"] = filas > 0
            ? "Equipo dado de baja correctamente."
            : "No se encontró el equipo.";
        return RedirectToAction(nameof(Index));
    }

    private void CargarCatalogosViewBag(
        int? idTipoSeleccionado,
        int? idMarcaSeleccionada,
        int? incluirTipoInactivoId = null,
        int? incluirMarcaInactivoId = null)
    {
        var tipos = _repoTipoEquipo.ListarActivos();
        if (incluirTipoInactivoId.HasValue && tipos.All(t => t.IdTipoEquipo != incluirTipoInactivoId.Value))
        {
            var inactivo = _repoTipoEquipo.ObtenerPorId(incluirTipoInactivoId.Value, incluirInactivos: true);
            if (inactivo != null) tipos.Add(inactivo);
        }

        var marcas = _repoMarca.ListarActivos();
        if (incluirMarcaInactivoId.HasValue && marcas.All(m => m.IdMarca != incluirMarcaInactivoId.Value))
        {
            var inactiva = _repoMarca.ObtenerPorId(incluirMarcaInactivoId.Value, incluirInactivos: true);
            if (inactiva != null) marcas.Add(inactiva);
        }

        ViewBag.Tipos = new SelectList(
            tipos.Select(t => new { t.IdTipoEquipo, Texto = t.Activo ? t.Nombre : $"{t.Nombre} [Inactivo]" }),
            "IdTipoEquipo", "Texto", idTipoSeleccionado);

        ViewBag.Marcas = new SelectList(
            marcas.Select(m => new { m.IdMarca, Texto = m.Activo ? m.Nombre : $"{m.Nombre} [Inactivo]" }),
            "IdMarca", "Texto", idMarcaSeleccionada);
    }

    private void CargarTextoCliente(int? idCliente, bool incluirInactivos)
    {
        if (!idCliente.HasValue || idCliente.Value <= 0)
        {
            ViewData["ClienteTexto"] = "";
            return;
        }

        var cliente = _repoCliente.ObtenerPorId(idCliente.Value, incluirInactivos);
        ViewData["ClienteTexto"] = cliente == null
            ? ""
            : cliente.Activo
                ? $"{cliente.NombreCompleto} (DNI: {cliente.DNI})"
                : $"{cliente.NombreCompleto} (DNI: {cliente.DNI}) [Inactivo]";
    }

    private static string? ValidarFoto(IFormFile? archivo)
    {
        if (archivo == null || archivo.Length == 0)
            return null;

        if (archivo.Length > TamanoMaxBytes)
            return "La imagen no puede superar los 2 MB.";

        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        return ExtensionesPermitidas.Contains(extension)
            ? null
            : "Formato no permitido. Usá JPG, PNG o WEBP.";
    }

    private async Task<string> GuardarFotoAsync(IFormFile archivo)
    {
        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        var carpeta = Path.Combine(_env.WebRootPath, "uploads", "equipos");
        Directory.CreateDirectory(carpeta);

        var nombreArchivo = $"{Guid.NewGuid()}{extension}";
        var rutaFisica = Path.Combine(carpeta, nombreArchivo);

        await using (var stream = new FileStream(rutaFisica, FileMode.Create))
        {
            await archivo.CopyToAsync(stream);
        }

        return $"/uploads/equipos/{nombreArchivo}";
    }

    private void EliminarArchivoFoto(string? rutaFoto)
    {
        if (string.IsNullOrEmpty(rutaFoto) || !rutaFoto.StartsWith("/uploads/equipos/"))
            return;

        var rutaFisica = Path.Combine(_env.WebRootPath, rutaFoto.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (System.IO.File.Exists(rutaFisica))
            System.IO.File.Delete(rutaFisica);
    }
}