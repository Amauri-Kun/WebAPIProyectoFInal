using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebAPI.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdUsuario",
                table: "Presupuesto",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuario",
                table: "Cuenta",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuario",
                table: "Categoria",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirebaseUid = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.IdUsuario);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Presupuesto_IdUsuario",
                table: "Presupuesto",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Cuenta_IdUsuario",
                table: "Cuenta",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Categoria_IdUsuario",
                table: "Categoria",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_Correo",
                table: "Usuario",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_FirebaseUid",
                table: "Usuario",
                column: "FirebaseUid",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Categoria_Usuario_IdUsuario",
                table: "Categoria",
                column: "IdUsuario",
                principalTable: "Usuario",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Cuenta_Usuario_IdUsuario",
                table: "Cuenta",
                column: "IdUsuario",
                principalTable: "Usuario",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Presupuesto_Usuario_IdUsuario",
                table: "Presupuesto",
                column: "IdUsuario",
                principalTable: "Usuario",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Categoria_Usuario_IdUsuario",
                table: "Categoria");

            migrationBuilder.DropForeignKey(
                name: "FK_Cuenta_Usuario_IdUsuario",
                table: "Cuenta");

            migrationBuilder.DropForeignKey(
                name: "FK_Presupuesto_Usuario_IdUsuario",
                table: "Presupuesto");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropIndex(
                name: "IX_Presupuesto_IdUsuario",
                table: "Presupuesto");

            migrationBuilder.DropIndex(
                name: "IX_Cuenta_IdUsuario",
                table: "Cuenta");

            migrationBuilder.DropIndex(
                name: "IX_Categoria_IdUsuario",
                table: "Categoria");

            migrationBuilder.DropColumn(
                name: "IdUsuario",
                table: "Presupuesto");

            migrationBuilder.DropColumn(
                name: "IdUsuario",
                table: "Cuenta");

            migrationBuilder.DropColumn(
                name: "IdUsuario",
                table: "Categoria");
        }
    }
}
