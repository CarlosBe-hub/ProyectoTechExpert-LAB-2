using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoTechExpertWEB2.Models;
using ProyectoTechExpertWEB2.Repositories;

namespace ProyectoTechExpertWEB2.Controllers;

[Authorize]
public class StockController : Controller
{
    private static readonly string[] ExtensionesPermitidas = [".jpg", ".jpeg", ".png", ".webp"];
    private const long TamanoMaxBytes = 2 * 1024 * 1024; // 2 MB

    private readonly IRepositorioStock _repoStock;
    private readonly IWebHostEnvironment _env;

    public StockController(IRepositorioStock repoStock, IWebHostEnvironment env)
    {
        _repoStock = repoStock;
        _env = env;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Listar(string? q, string? categoria, string? estado, bool soloStockBajo = false, int pagina = 1)
    {
        var resultado = _repoStock.ListarPaginado(q, categoria, estado, soloStockBajo, pagina, tamanoPagina: 5);
        return Json(resultado);
    }

    [HttpGet]
    public IActionResult Buscar(string? q, int pagina = 1)
    {
        var resultado = _repoStock.ListarPaginado(q, pagina: pagina, tamanoPagina: 5);
        return Json(resultado);
    }

    [HttpGet]
    public IActionResult Categorias()
    {
        return Json(_repoStock.ListarCategorias());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear([FromForm] Stock model, IFormFile? imagenArchivo)
    {
        var errorImg = ValidarImagen(imagenArchivo);
        if (errorImg != null)
            ModelState.AddModelError("imagenArchivo", errorImg);

        if (!ModelState.IsValid)
            return BadRequest(new { errores = ExtraerErrores() });

        if (imagenArchivo != null && imagenArchivo.Length > 0)
            model.Imagen = await GuardarImagenAsync(imagenArchivo);

        var id = _repoStock.Crear(model);
        var creado = _repoStock.ObtenerPorId(id);
        return Ok(creado);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, [FromForm] Stock model, IFormFile? imagenArchivo, bool quitarImagen = false)
    {
        if (id != model.IdStock)
            return BadRequest(new { error = "Identificador inválido." });

        var actual = _repoStock.ObtenerPorId(id);
        if (actual == null)
            return NotFound(new { error = "El ítem no existe o fue dado de baja." });

        var errorImg = ValidarImagen(imagenArchivo);
        if (errorImg != null)
            ModelState.AddModelError("imagenArchivo", errorImg);

        if (!ModelState.IsValid)
            return BadRequest(new { errores = ExtraerErrores() });

        model.Imagen = actual.Imagen;
        string? imagenAnteriorABorrar = null;

        if (imagenArchivo != null && imagenArchivo.Length > 0)
        {
            imagenAnteriorABorrar = actual.Imagen;
            model.Imagen = await GuardarImagenAsync(imagenArchivo);
        }
        else if (quitarImagen)
        {
            imagenAnteriorABorrar = actual.Imagen;
            model.Imagen = null;
        }

        _repoStock.Actualizar(model);
        if (imagenAnteriorABorrar != null)
            EliminarArchivoImagen(imagenAnteriorABorrar);

        return Ok(_repoStock.ObtenerPorId(id));
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Eliminar(int id)
    {
        var filas = _repoStock.BajaLogica(id);
        if (filas == 0)
            return NotFound(new { error = "No se encontró el ítem." });

        return Ok(new { ok = true });
    }

    private Dictionary<string, string> ExtraerErrores()
    {
        var dic = new Dictionary<string, string>();
        foreach (var kv in ModelState)
        {
            var err = kv.Value.Errors.FirstOrDefault()?.ErrorMessage;
            if (!string.IsNullOrEmpty(err))
                dic[kv.Key] = err;
        }
        return dic;
    }

    private static string? ValidarImagen(IFormFile? archivo)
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

    private async Task<string> GuardarImagenAsync(IFormFile archivo)
    {
        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        var carpeta = Path.Combine(_env.WebRootPath, "uploads", "stock");
        Directory.CreateDirectory(carpeta);

        var nombreArchivo = $"{Guid.NewGuid()}{extension}";
        var rutaFisica = Path.Combine(carpeta, nombreArchivo);

        await using (var stream = new FileStream(rutaFisica, FileMode.Create))
        {
            await archivo.CopyToAsync(stream);
        }

        return $"/uploads/stock/{nombreArchivo}";
    }

    private void EliminarArchivoImagen(string? rutaImagen)
    {
        if (string.IsNullOrEmpty(rutaImagen) || !rutaImagen.StartsWith("/uploads/stock/"))
            return;

        var rutaFisica = Path.Combine(_env.WebRootPath, rutaImagen.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (System.IO.File.Exists(rutaFisica))
            System.IO.File.Delete(rutaFisica);
    }
}