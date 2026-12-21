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
    public class RMarcas: Repositorio<MdMarcas>, IMarcas
    {
        private readonly ApplicationDbContext _db;
        public RMarcas(ApplicationDbContext db): base(db)
        {
            _db = db;
        }
        public void Actualizar(MdMarcas marcas)
        {
            var marcas_db = _db.KMarcas.FirstOrDefault(s => s.Id == marcas.Id);
            if(marcas_db != null)
            {
                marcas_db.Marca = marcas.Marca;
                marcas_db.Descrip = marcas.Descrip;
                marcas_db.Estado = marcas.Estado;
                _db.SaveChanges();
            }
            
        }
    }   
}
