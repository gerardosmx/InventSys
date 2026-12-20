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
    public class MdMarcasConfig: IEntityTypeConfiguration<MdMarcas>
    {
        public void Configure(EntityTypeBuilder<MdMarcas> builder)
        {
            builder.ToTable("KMarcas");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Marca).IsRequired().HasMaxLength(60);
            builder.Property(x => x.Descrip).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Estado).IsRequired();
        }
    }
}
