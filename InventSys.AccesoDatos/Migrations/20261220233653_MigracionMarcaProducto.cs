using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventSys.AccesoDatos.Migrations
{
    /// <inheritdoc />
    public partial class MigracionMarcaProducto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KMarcas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Marca = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Descrip = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KMarcas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KProductos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumSerie = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Descrip = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Precio = table.Column<double>(type: "float", nullable: false),
                    Costo = table.Column<double>(type: "float", nullable: false),
                    ImagenUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Estado = table.Column<bool>(type: "bit", nullable: false),
                    CategoriaId = table.Column<int>(type: "int", nullable: false),
                    AlmacenId = table.Column<int>(type: "int", nullable: false),
                    MarcaId = table.Column<int>(type: "int", nullable: false),
                    PadreId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KProductos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KProductos_KAlmacenes_AlmacenId",
                        column: x => x.AlmacenId,
                        principalTable: "KAlmacenes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_KProductos_KCatego_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "KCatego",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_KProductos_KMarcas_MarcaId",
                        column: x => x.MarcaId,
                        principalTable: "KMarcas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_KProductos_KProductos_PadreId",
                        column: x => x.PadreId,
                        principalTable: "KProductos",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_KProductos_AlmacenId",
                table: "KProductos",
                column: "AlmacenId");

            migrationBuilder.CreateIndex(
                name: "IX_KProductos_CategoriaId",
                table: "KProductos",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_KProductos_MarcaId",
                table: "KProductos",
                column: "MarcaId");

            migrationBuilder.CreateIndex(
                name: "IX_KProductos_PadreId",
                table: "KProductos",
                column: "PadreId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KProductos");

            migrationBuilder.DropTable(
                name: "KMarcas");
        }
    }
}
