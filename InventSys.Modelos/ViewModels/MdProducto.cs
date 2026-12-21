using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace InventSys.Modelos.ViewModels
{
    public class MdProducto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El Nombre del producto es requerido")]
        [MaxLength(60, ErrorMessage = "La máxima longitud debe ser de 60 caracteres")]

        public string NumSerie { get; set; }
        public string Descrip { get; set; }
        [Required(ErrorMessage = "El precio es requerido")]
        public double Precio { get; set; }
        [Required(ErrorMessage = "El Costo es requerido")]
        public double Costo { get; set; }
        public string ImagenUrl { get; set; }

        [Required(ErrorMessage = "El Estado es requerido")]
        public bool Estado { get; set; }

        [Required(ErrorMessage = "La categoría es requerida")]
        public int CategoriaId { get; set; }

        [ForeignKey("CategoriaId")]
        public MdCategorias Categoria { get; set; }

        [Required(ErrorMessage = "El almacén es requerido")]
        public int AlmacenId { get; set; }

        [ForeignKey("AlmacenId")]
        public MdAlmacen Almacen { get; set; }

        [Required(ErrorMessage = "La marca es requerida")]
        public int MarcaId { get; set; }

        [ForeignKey("MarcaId")]
        public MdMarcas Marca { get; set; }

        public int? PadreId { get; set; }
        public virtual MdProducto Padre { get; set; }

        // Propiedades para dropdown lists
        [NotMapped]
        public List<MdCategorias> Categorias { get; set; }

        [NotMapped]
        public List<MdAlmacen> Almacenes { get; set; }

        [NotMapped]
        public List<MdMarcas> Marcas { get; set; }

    }
}
