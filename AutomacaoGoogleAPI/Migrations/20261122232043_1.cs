using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutomacaoGoogleAPI.Migrations
{
    /// <inheritdoc />
    public partial class _1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BigsTechs",
                columns: table => new
                {
                    EmpresasId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomeDaEmpresa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailDaEmpresa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Enviado = table.Column<bool>(type: "bit", nullable: true),
                    TipoContato = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BigsTechs", x => x.EmpresasId);
                });

            migrationBuilder.CreateTable(
                name: "Empresas",
                columns: table => new
                {
                    EmpresasId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomeDaEmpresa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailDaEmpresa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Enviado = table.Column<bool>(type: "bit", nullable: true),
                    TipoContato = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empresas", x => x.EmpresasId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BigsTechs");

            migrationBuilder.DropTable(
                name: "Empresas");
        }
    }
}
