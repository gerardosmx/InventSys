using InventSys.AccesoDatos.Data;
using InventSys.AccesoDatos.Repositorio.IRepositorio;
using InventSys.Modelos.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventSys.AccesoDatos.Repositorio
{
    public class RCategorias: Repositorio<MdCategorias>, ICategorias
    {
        private readonly ApplicationDbContext _db;
        public RCategorias(ApplicationDbContext db): base(db)
        {
            _db = db;
        }
        public void Actualizar(MdCategorias categorias)
        {
            var categoria_db = _db.KCatego.FirstOrDefault(s => s.Id == categorias.Id);
            if(categoria_db != null)
            {
                categoria_db.Nombre = categorias.Nombre;
                categoria_db.Descrip = categorias.Descrip;
                categoria_db.Estado = categorias.Estado;
                _db.SaveChanges();
            }
            
        }
    }   
}
