using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventSys.Modelos.ViewModels
{
    public class MdMarcas
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El Nombre de la marca es requerido")]
        [MaxLength(60,ErrorMessage = "La máxima longitud debe ser de 60 caracteres")]
        public string Marca { get; set; }
        [Required(ErrorMessage = "El nombre de la marca es necesario")]
        [MaxLength(100, ErrorMessage = "La máxima longitud debe ser de 100 caracteres")]
        public string Descrip { get; set; }
        [Required(ErrorMessage = "El Estado es requerido")]
        public bool Estado { get; set; }
    }
}
