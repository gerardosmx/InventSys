using InventSys.AccesoDatos.Repositorio.IRepositorio;
using InventSys.Modelos.ViewModels;
using InventSys.Utilerias;
using Microsoft.AspNetCore.Mvc;

namespace InventSys.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class CategoriasController : Controller
    {
        private readonly IUnidadTrabajo _unidadTrabajo;

        public CategoriasController(IUnidadTrabajo unidadTrabajo)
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
            var todos = await _unidadTrabajo.Categorias.ObtenerTodos();
            return Json(new { data = todos }); //data es el nombre llaado por javascript
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var categoriaDb = await _unidadTrabajo.Categorias.Obtener(id);
            if (categoriaDb == null)
            {
                return Json(new { success = false, message = "Error al borrar almacen" });
            }
            _unidadTrabajo.Categorias.Remover(categoriaDb);
            await _unidadTrabajo.Guardar();
            return Json(new { success = true, message = "Categoria borrada correctamente" });
        }

        [ActionName("ValidarNombre")]

        public async Task<IActionResult> ValidarNombre(string nombre, int id = 0)
        {
            bool valor = false;
            var lista = await _unidadTrabajo.Categorias.ObtenerTodos();
            if(id == 0)
            {
                valor = lista.Any(u => u.Nombre.ToLower().Trim() == nombre.ToLower().Trim());
            }
            else
            {
                valor = lista.Any(u => u.Nombre.ToLower().Trim() == nombre.ToLower().Trim() && u.Id != id);
            }
            return Json(new { data = valor });
        }

        #endregion

        #region Actualizar

        public async Task<IActionResult> Actualizar(int? id)
        {
            MdCategorias categoria = new MdCategorias();
            if (id == null)
            {
                categoria.Estado = true;
                return View(categoria);
            }
            
            categoria = await _unidadTrabajo.Categorias.Obtener(id.GetValueOrDefault());

            if (categoria == null)
            {
                return NotFound();
            }
            return View(categoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken] //Validar que el token de seguridad sea valido y no se carguen datos desde otra página

        public async Task<IActionResult> Actualizar(MdCategorias categoria)
        {
            if (ModelState.IsValid)
            {
                if (categoria.Id == 0)
                {
                    await _unidadTrabajo.Categorias.Agregar(categoria);
                    TempData[DS.Exitosa] = "Categoría creada exitosamente";
                }
                else
                {
                    _unidadTrabajo.Categorias.Actualizar(categoria); //ojo: no es await porque no devuelve una tarea
                    TempData[DS.Exitosa] = "Categoría actualizada exitosamente";
                }
                await _unidadTrabajo.Guardar();
                return RedirectToAction(nameof(Index));
            }
            TempData[DS.Fallida] = "Error al guardar el categoría";
            return View(categoria);
        }   

        #endregion
        

    }
}
