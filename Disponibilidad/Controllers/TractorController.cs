using Disponibilidad.Models;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.VisualBasic;
using System.Security.Cryptography.Pkcs;

namespace Disponibilidad.Controllers
{
    public class TractorController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IValidator<Tractor> _validador;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public TractorController(AppDbContext context, IValidator<Tractor> validador, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _validador = validador;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            TempData["Activos"] = "Tractores Activos";
            var datos = _context.Tractores.ToList();
            return View(datos);
        }

        [HttpGet]
        public IActionResult BuscarPorCodigo(string codigo)
        {
            if (!int.TryParse(codigo, out int codigoNumero))
            {
                return Json(new List<object>());
            }

            var tractores = _context.Tractores
                .Where(t => t.Codigo == codigoNumero)
                .Select(t => new
                {
                    tractorId = t.TractorId,
                    codigo = t.Codigo,
                    marca = t.Marca,
                    serie = t.Serie,
                    estado = t.Estado,
                    foto = t.Foto  
                })
                .ToList();

            return Json(tractores);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Crear(Tractor tractor, IFormFile? ArchivoFoto, string? OtraMarca)
        {
            // CORRECCIÓN: Validar si "Otro" fue seleccionado
            if (tractor.Marca == "Otro" && !string.IsNullOrEmpty(OtraMarca))
            {
                tractor.Marca = OtraMarca;
            }

            var resultado = await _validador.ValidateAsync(tractor);

            
            if (resultado.IsValid) 
            {
                try
                {
                    if (ArchivoFoto != null && ArchivoFoto.Length > 0)
                    {
                        var ExtensionPemitidas = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                        var extension = Path.GetExtension(ArchivoFoto.FileName).ToLowerInvariant();

                        if (!ExtensionPemitidas.Contains(extension))
                        {
                            ModelState.AddModelError("fotografia",
                               $"Formato no válido. Use: {string.Join(", ", ExtensionPemitidas)}");
                            return View(tractor);
                        }
                        if (ArchivoFoto.Length > 2 * 1024 * 1024)
                        {
                            ModelState.AddModelError("fotografia",
                               "El tamaño máximo permitido es de 2 MB.");
                            return View(tractor);
                        }

                        var carpetaImagenes = Path.Combine(_webHostEnvironment.WebRootPath, "Imagenes");
                        if (!Directory.Exists(carpetaImagenes))
                        {
                            Directory.CreateDirectory(carpetaImagenes);
                        }

                        var nombreArchivo = $"tractor_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid():N}{extension}";
                        var rutaCompleta = Path.Combine(carpetaImagenes, nombreArchivo);

                        using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                        {
                            await ArchivoFoto.CopyToAsync(stream);
                        }
                        tractor.Foto = nombreArchivo;
                    }
                    else
                    {
                        tractor.Foto = null;
                    }

                    tractor.Estado = true;

                    _context.Tractores.Add(tractor);
                    await _context.SaveChangesAsync();

                    TempData["Exito"] = "Tractor creado exitosamente.";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error al guardar: {ex.Message}");
                    return View(tractor);
                }
            }
            else
            {
                foreach (var error in resultado.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(tractor);
            }
        }
    }
}