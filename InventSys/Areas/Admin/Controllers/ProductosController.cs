using InventSys.AccesoDatos.Repositorio.IRepositorio;
using InventSys.Modelos.ViewModels;
using InventSys.Utilerias;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.IO;

namespace InventSys.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductosController : Controller
    {
        private readonly IUnidadTrabajo _unidadTrabajo;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductosController(IUnidadTrabajo unidadTrabajo, IWebHostEnvironment webHostEnvironment)
        {
            _unidadTrabajo = unidadTrabajo;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            return View();
        }

        #region API
        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var productos = await _unidadTrabajo.Productos.ObtenerConRelaciones();
            return Json(new { data = productos });
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var productoDb = await _unidadTrabajo.Productos.Obtener(id);
            if (productoDb == null)
            {
                return Json(new { success = false, message = "Error al borrar producto" });
            }

            if (!string.IsNullOrEmpty(productoDb.ImagenUrl))
            {
                var rutaImagen = Path.Combine(_webHostEnvironment.WebRootPath, productoDb.ImagenUrl.TrimStart('/'));
                if (System.IO.File.Exists(rutaImagen))
                {
                    System.IO.File.Delete(rutaImagen);
                }
            }

            _unidadTrabajo.Productos.Remover(productoDb);
            await _unidadTrabajo.Guardar();
            return Json(new { success = true, message = "Producto borrado correctamente" });
        }

        [ActionName("ValidarProducto")]
        public async Task<IActionResult> ValidarProducto(string numserie, int id = 0)
        {
            bool valor = false;
            var lista = await _unidadTrabajo.Productos.ObtenerTodos();
            if (id == 0)
            {
                valor = lista.Any(u => u.NumSerie.ToLower().Trim() == numserie.ToLower().Trim());
            }
            else
            {
                valor = lista.Any(u => u.NumSerie.ToLower().Trim() == numserie.ToLower().Trim() && u.Id != id);
            }

            return Json(new { data = valor });
        }

        #endregion

        #region Actualizar

        public async Task<IActionResult> Actualizar(int? id)
        {
            MdProducto producto = new MdProducto();
            // Inicializar las listas desde el inicio
            producto.Categorias = new List<MdCategorias>();
            producto.Almacenes = new List<MdAlmacen>();
            producto.Marcas = new List<MdMarcas>();

            if (id == null)
            {
                producto.Estado = true;
                await CargarSelectLists(producto);
                return View(producto);
            }

            producto = await _unidadTrabajo.Productos.Obtener(id.GetValueOrDefault());

            if (producto == null)
            {
                return NotFound();
            }
            await CargarSelectLists(producto);
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actualizar(MdProducto producto, IFormFile archivo)
        {
            var erroresValidacion = new System.Text.StringBuilder();
            if (!ModelState.IsValid)
            {
                foreach (var modelState in ModelState.Values)
                {
                    foreach (var error in modelState.Errors)
                    {
                        erroresValidacion.AppendLine(error.ErrorMessage);
                    }
                }
                TempData[DS.Fallida] = $"Errores: {erroresValidacion.ToString()}";
                await CargarSelectLists(producto);
                return View(producto);
            }

            if (ModelState.IsValid)
            {
                // Procesar imagen si se subió
                if (archivo != null && archivo.Length > 0)
                {
                    string extension = Path.GetExtension(archivo.FileName).ToLower();
                    if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".gif")
                    {
                        TempData[DS.Fallida] = "Solo se permiten imágenes (.jpg, .jpeg, .png, .gif)";
                        await CargarSelectLists(producto);
                        return View(producto);
                    }

                    // Eliminar imagen anterior si existe
                    if (!string.IsNullOrEmpty(producto.ImagenUrl) && producto.Id != 0)
                    {
                        var rutaImagenAnterior = Path.Combine(_webHostEnvironment.WebRootPath, producto.ImagenUrl.TrimStart('/'));
                        if (System.IO.File.Exists(rutaImagenAnterior))
                        {
                            System.IO.File.Delete(rutaImagenAnterior);
                        }
                    }

                    // Crear carpeta si no existe
                    string rutaCarpeta = Path.Combine(_webHostEnvironment.WebRootPath, "images", "productos");
                    if (!Directory.Exists(rutaCarpeta))
                    {
                        Directory.CreateDirectory(rutaCarpeta);
                    }

                    // Guardar nueva imagen
                    string nombreArchivo = Guid.NewGuid().ToString() + extension;
                    string rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

                    using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                    {
                        await archivo.CopyToAsync(stream);
                    }

                    producto.ImagenUrl = $"/images/productos/{nombreArchivo}";
                }

                if (producto.Id == 0)
                {
                    await _unidadTrabajo.Productos.Agregar(producto);
                    TempData[DS.Exitosa] = "Producto creado exitosamente";
                }
                else
                {
                    _unidadTrabajo.Productos.Actualizar(producto);
                    TempData[DS.Exitosa] = "Producto actualizado exitosamente";
                }
                await _unidadTrabajo.Guardar();
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrEmpty(TempData[DS.Fallida]?.ToString()))
            {
                TempData[DS.Fallida] = "Error al guardar el producto";
            }

            await CargarSelectLists(producto);
            return View(producto);
        }

        #endregion

        #region Privados
        private async Task CargarSelectLists(MdProducto producto)
        {
            var categorias = await _unidadTrabajo.Categorias.ObtenerTodos();
            var almacenes = await _unidadTrabajo.Almacen.ObtenerTodos();
            var marcas = await _unidadTrabajo.Marcas.ObtenerTodos();

            System.Console.WriteLine($"Categorías count: {categorias?.Count() ?? 0}");
            System.Console.WriteLine($"Almacenes count: {almacenes?.Count() ?? 0}");
            System.Console.WriteLine($"Marcas count: {marcas?.Count() ?? 0}");

            producto.Categorias = categorias?.ToList() ?? new List<MdCategorias>();
            producto.Almacenes = almacenes?.ToList() ?? new List<MdAlmacen>();
            producto.Marcas = marcas?.ToList() ?? new List<MdMarcas>();

            System.Console.WriteLine($"Producto.Categorias count: {producto.Categorias?.Count() ?? 0}");
            System.Console.WriteLine($"Producto.Almacenes count: {producto.Almacenes?.Count() ?? 0}");
            System.Console.WriteLine($"Producto.Marcas count: {producto.Marcas?.Count() ?? 0}");
        }
        #endregion
    }
}
