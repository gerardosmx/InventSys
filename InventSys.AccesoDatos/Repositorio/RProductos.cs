using InventSys.AccesoDatos.Data;
using InventSys.AccesoDatos.Repositorio.IRepositorio;
using InventSys.Modelos.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventSys.AccesoDatos.Repositorio
{
    public class RProductos: Repositorio<MdProducto>, IProductos
    {
        private readonly ApplicationDbContext _db;
        public RProductos(ApplicationDbContext db): base(db)
        {
            _db = db;
        }
        public void Actualizar(MdProducto producto)
        {
            var producto_db = _db.KProductos.FirstOrDefault(s => s.Id == producto.Id);
            if(producto_db != null)
            {
                producto_db.NumSerie = producto.NumSerie;
                producto_db.Descrip = producto.Descrip;
                producto_db.Precio = producto.Precio;
                producto_db.Costo = producto.Costo;
                if (!string.IsNullOrEmpty(producto.ImagenUrl))
                {
                    producto_db.ImagenUrl = producto.ImagenUrl;
                }
                producto_db.Estado = producto.Estado;
                producto_db.CategoriaId = producto.CategoriaId;
                producto_db.AlmacenId = producto.AlmacenId;
                producto_db.MarcaId = producto.MarcaId;
                _db.SaveChanges();
            }
        }

        public async Task<IEnumerable<MdProducto>> ObtenerConRelaciones()
        {
            return await _db.KProductos
                .Include(p => p.Categoria)
                .Include(p => p.Almacen)
                .Include(p => p.Marca)
                .ToListAsync();
        }
    }
}
