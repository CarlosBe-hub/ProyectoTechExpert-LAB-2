using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoTechExpertWEB2.Models;
using ProyectoTechExpertWEB2.Repositories;

namespace ProyectoTechExpertWEB2.Controllers;

public class AuthController : Controller
{
    private static readonly string[] ExtensionesPermitidas = [".jpg", ".jpeg", ".png", ".webp"];
    private const long TamanoMaxBytes = 2 * 1024 * 1024; // 2 MB

    private readonly IRepositorioUsuario _repoUsuario;
    private readonly IWebHostEnvironment _env;

    public AuthController(IRepositorioUsuario repoUsuario, IWebHostEnvironment env)
    {
        _repoUsuario = repoUsuario;
        _env = env;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var usuario = _repoUsuario.ObtenerPorEmailOUsername(model.UsuarioOEmail.Trim());
        if (usuario == null ||
            usuario.PasswordHash.StartsWith("REEMPLAZAR_HASH_") ||
            !BCrypt.Net.BCrypt.Verify(model.Password, usuario.PasswordHash))
        {
            ModelState.AddModelError(string.Empty, "Usuario/email o contraseña incorrectos.");
            return View(model);
        }

        await IniciarSesionCookieAsync(usuario, model.Recordarme);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccesoDenegado()
    {
        return View();
    }

    [Authorize]
    [HttpGet]
    public IActionResult Perfil()
    {
        var idUsuario = ObtenerIdUsuarioActual();
        if (idUsuario == null) return RedirectToAction(nameof(Login));

        var usuario = _repoUsuario.ObtenerPorId(idUsuario.Value);
        if (usuario == null) return NotFound();

        return View(usuario);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarAvatar(IFormFile? archivo)
    {
        var idUsuario = ObtenerIdUsuarioActual();
        if (idUsuario == null) return RedirectToAction(nameof(Login));

        if (archivo == null || archivo.Length == 0)
        {
            TempData["Error"] = "Seleccioná una imagen antes de guardar.";
            return RedirectToAction(nameof(Perfil));
        }

        if (archivo.Length > TamanoMaxBytes)
        {
            TempData["Error"] = "La imagen no puede superar los 2 MB.";
            return RedirectToAction(nameof(Perfil));
        }

        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        if (!ExtensionesPermitidas.Contains(extension))
        {
            TempData["Error"] = "Formato no permitido. Usá JPG, PNG o WEBP.";
            return RedirectToAction(nameof(Perfil));
        }

        var usuario = _repoUsuario.ObtenerPorId(idUsuario.Value);
        if (usuario == null) return NotFound();

        var carpetaAvatares = Path.Combine(_env.WebRootPath, "uploads", "avatares");
        Directory.CreateDirectory(carpetaAvatares);

        var nombreArchivo = $"{Guid.NewGuid()}{extension}";
        var rutaFisica = Path.Combine(carpetaAvatares, nombreArchivo);

        await using (var stream = new FileStream(rutaFisica, FileMode.Create))
        {
            await archivo.CopyToAsync(stream);
        }

        if (!string.IsNullOrEmpty(usuario.Avatar) && usuario.Avatar.StartsWith("/uploads/avatares/"))
        {
            var anterior = Path.Combine(_env.WebRootPath, usuario.Avatar.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(anterior))
            {
                System.IO.File.Delete(anterior);
            }
        }

        var nuevaRuta = $"/uploads/avatares/{nombreArchivo}";
        _repoUsuario.ActualizarAvatar(usuario.IdUsuario, nuevaRuta);
        usuario.Avatar = nuevaRuta;

        await IniciarSesionCookieAsync(usuario, recordarme: false);

        TempData["Exito"] = "Avatar actualizado correctamente.";
        return RedirectToAction(nameof(Perfil));
    }

    private async Task IniciarSesionCookieAsync(Usuario usuario, bool recordarme)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new(ClaimTypes.Name, usuario.NombreUsuario),
            new(ClaimTypes.Email, usuario.Email),
            new(ClaimTypes.Role, usuario.Rol),
            new("Avatar", usuario.Avatar ?? string.Empty)
        };

        if (usuario.IdTecnico.HasValue)
        {
            claims.Add(new("IdTecnico", usuario.IdTecnico.Value.ToString()));
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var props = new AuthenticationProperties { IsPersistent = recordarme };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            props);
    }

    private int? ObtenerIdUsuarioActual()
    {
        var valor = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(valor, out var id) ? id : null;
    }
}
