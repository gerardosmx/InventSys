using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InventSys.Modelos.ViewModels;

namespace InventSys.AccesoDatos.Configuracion
{
    public class MdProductoConfig : IEntityTypeConfiguration<MdProducto>
    {
        public void Configure(EntityTypeBuilder<MdProducto> builder)
        {
            builder.ToTable("KProductos");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.NumSerie).IsRequired().HasMaxLength(60);
            builder.Property(x => x.Descrip).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Precio).IsRequired();
            builder.Property(x => x.Costo).IsRequired();
            builder.Property(x => x.Estado).IsRequired();
            builder.Property(x => x.CategoriaId).IsRequired();
            builder.Property(x => x.AlmacenId).IsRequired();
            builder.Property(x => x.MarcaId).IsRequired();
            builder.Property(x => x.PadreId).IsRequired(false);
            builder.Property(x => x.ImagenUrl).IsRequired(false);

            /* RELACIONES */
            builder.HasOne(x => x.Categoria).WithMany().HasForeignKey(x => x.CategoriaId)
                .OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(x => x.Almacen).WithMany().HasForeignKey(x => x.AlmacenId)
                .OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(x => x.Marca).WithMany().HasForeignKey(x => x.MarcaId)
                .OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(x => x.Padre).WithMany().HasForeignKey(x => x.PadreId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
