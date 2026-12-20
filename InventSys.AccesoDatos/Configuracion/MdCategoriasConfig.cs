using InventSys.Modelos.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventSys.AccesoDatos.Configuracion
{
    public class MdCategoriasConfig: IEntityTypeConfiguration<MdCategorias>
    {
        public void Configure(EntityTypeBuilder<MdCategorias> builder)
        {
            builder.ToTable("KCatego");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nombre).IsRequired().HasMaxLength(60);
            builder.Property(x => x.Descrip).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Estado).IsRequired();
        }
    }
}
