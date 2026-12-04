using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TeploobmenWeb.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InputDatas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    H0 = table.Column<double>(type: "REAL", nullable: false),
                    TMaterialIn = table.Column<double>(type: "REAL", nullable: false),
                    TGasIn = table.Column<double>(type: "REAL", nullable: false),
                    Wg = table.Column<double>(type: "REAL", nullable: false),
                    Cg = table.Column<double>(type: "REAL", nullable: false),
                    Gm = table.Column<double>(type: "REAL", nullable: false),
                    Cm = table.Column<double>(type: "REAL", nullable: false),
                    AlphaV = table.Column<double>(type: "REAL", nullable: false),
                    D = table.Column<double>(type: "REAL", nullable: false),
                    MaterialOut = table.Column<double>(type: "REAL", nullable: false),
                    GasOut = table.Column<double>(type: "REAL", nullable: false),
                    HeatFluxKw = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InputDatas", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InputDatas");
        }
    }
}
