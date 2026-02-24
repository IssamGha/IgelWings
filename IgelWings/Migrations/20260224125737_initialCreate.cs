using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IgelWings.Migrations
{
    /// <inheritdoc />
    public partial class initialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Flugzeuge",
                columns: table => new
                {
                    FlugzeugID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Modell = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Hersteller = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Baujahr = table.Column<int>(type: "int", nullable: false),
                    Kapazitaet = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Flugzeuge", x => x.FlugzeugID);
                });

            migrationBuilder.CreateTable(
                name: "Kunden",
                columns: table => new
                {
                    KundeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Straße = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PLZ = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ort = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefonnummer = table.Column<int>(type: "int", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kunden", x => x.KundeID);
                });

            migrationBuilder.CreateTable(
                name: "Piloten",
                columns: table => new
                {
                    PilotID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Vorname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nachname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Geburtsdatum = table.Column<DateOnly>(type: "date", nullable: false),
                    Gehalt = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Piloten", x => x.PilotID);
                });

            migrationBuilder.CreateTable(
                name: "Frachten",
                columns: table => new
                {
                    FrachtID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Gewicht = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Wert = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Beschreibung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Zielort = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KundeID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Frachten", x => x.FrachtID);
                    table.ForeignKey(
                        name: "FK_Frachten_Kunden_KundeID",
                        column: x => x.KundeID,
                        principalTable: "Kunden",
                        principalColumn: "KundeID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Fluege",
                columns: table => new
                {
                    FlugID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AbflugDatum = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AbflugOrt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ZielOrt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FlugDauer = table.Column<int>(type: "int", nullable: false),
                    FlugzeugID = table.Column<int>(type: "int", nullable: false),
                    KapitaenID = table.Column<int>(type: "int", nullable: false),
                    CoPilotID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fluege", x => x.FlugID);
                    table.ForeignKey(
                        name: "FK_Fluege_Flugzeuge_FlugzeugID",
                        column: x => x.FlugzeugID,
                        principalTable: "Flugzeuge",
                        principalColumn: "FlugzeugID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Fluege_Piloten_CoPilotID",
                        column: x => x.CoPilotID,
                        principalTable: "Piloten",
                        principalColumn: "PilotID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Fluege_Piloten_KapitaenID",
                        column: x => x.KapitaenID,
                        principalTable: "Piloten",
                        principalColumn: "PilotID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FrachtFluege",
                columns: table => new
                {
                    FrachtID = table.Column<int>(type: "int", nullable: false),
                    FlugID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FrachtFluege", x => new { x.FrachtID, x.FlugID });
                    table.ForeignKey(
                        name: "FK_FrachtFluege_Fluege_FlugID",
                        column: x => x.FlugID,
                        principalTable: "Fluege",
                        principalColumn: "FlugID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FrachtFluege_Frachten_FrachtID",
                        column: x => x.FrachtID,
                        principalTable: "Frachten",
                        principalColumn: "FrachtID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Fluege_CoPilotID",
                table: "Fluege",
                column: "CoPilotID");

            migrationBuilder.CreateIndex(
                name: "IX_Fluege_FlugzeugID",
                table: "Fluege",
                column: "FlugzeugID");

            migrationBuilder.CreateIndex(
                name: "IX_Fluege_KapitaenID",
                table: "Fluege",
                column: "KapitaenID");

            migrationBuilder.CreateIndex(
                name: "IX_Frachten_KundeID",
                table: "Frachten",
                column: "KundeID");

            migrationBuilder.CreateIndex(
                name: "IX_FrachtFluege_FlugID",
                table: "FrachtFluege",
                column: "FlugID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FrachtFluege");

            migrationBuilder.DropTable(
                name: "Fluege");

            migrationBuilder.DropTable(
                name: "Frachten");

            migrationBuilder.DropTable(
                name: "Flugzeuge");

            migrationBuilder.DropTable(
                name: "Piloten");

            migrationBuilder.DropTable(
                name: "Kunden");
        }
    }
}
