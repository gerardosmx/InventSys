using InventSys.AccesoDatos.Repositorio.IRepositorio;
using InventSys.Modelos.ViewModels;
using InventSys.Utilerias;
using Microsoft.AspNetCore.Mvc;

namespace InventSys.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class MarcasController : Controller
    {
        private readonly IUnidadTrabajo _unidadTrabajo;

        public MarcasController(IUnidadTrabajo unidadTrabajo)
        {
            _unidadTrabajo = unidadTrabajo;
        }
        public IActionResult Index()
        {
            return View();
        }

        #region API
        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var todos = await _unidadTrabajo.Marcas.ObtenerTodos();
            return Json(new { data = todos }); //data es el nombre llaado por javascript
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var marcaDb = await _unidadTrabajo.Marcas.Obtener(id);
            if (marcaDb == null)
            {
                return Json(new { success = false, message = "Error al borrar marca" });
            }
            _unidadTrabajo.Marcas.Remover(marcaDb);
            await _unidadTrabajo.Guardar();
            return Json(new { success = true, message = "Marca borrada correctamente" });
        }

        [ActionName("ValidarMarca")]

        public async Task<IActionResult> ValidarMarca(string marca, int id = 0)
        {
            bool valor = false;
            var lista = await _unidadTrabajo.Marcas.ObtenerTodos();
            if(id == 0)
            {
                valor = lista.Any(u => u.Marca.ToLower().Trim() == marca.ToLower().Trim());
            }
            else
            {
                valor = lista.Any(u => u.Marca.ToLower().Trim() == marca.ToLower().Trim() && u.Id != id);
            }
            
            return Json(new { data = valor });
        }

        #endregion

        #region Actualizar

        public async Task<IActionResult> Actualizar(int? id)
        {
            MdMarcas marca = new MdMarcas();
            if (id == null)
            {
                marca.Estado = true;
                return View(marca);
            }
            
            marca = await _unidadTrabajo.Marcas.Obtener(id.GetValueOrDefault());

            if (marca == null)
            {
                return NotFound();
            }
            return View(marca);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actualizar(MdMarcas marca)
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
            }

            if (ModelState.IsValid)
            {
                if (marca.Id == 0)
                {
                    await _unidadTrabajo.Marcas.Agregar(marca);
                    TempData[DS.Exitosa] = "Marca creada exitosamente";
                }
                else
                {
                    _unidadTrabajo.Marcas.Actualizar(marca);
                    TempData[DS.Exitosa] = "Marca actualizada exitosamente";
                }
                await _unidadTrabajo.Guardar();
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrEmpty(TempData[DS.Fallida]?.ToString()))
            {
                TempData[DS.Fallida] = "Error al guardar la marca";
            }
            return View(marca);
        }

        #endregion
        

    }
}
