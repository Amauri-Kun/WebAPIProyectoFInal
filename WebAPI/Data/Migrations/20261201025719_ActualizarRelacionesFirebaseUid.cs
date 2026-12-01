using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebAPI.Data.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarRelacionesFirebaseUid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropPrimaryKey(
                name: "PK_Usuario",
                table: "Usuario");

            migrationBuilder.DropIndex(
                name: "IX_Usuario_FirebaseUid",
                table: "Usuario");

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
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "IdUsuario",
                table: "Presupuesto");

            migrationBuilder.DropColumn(
                name: "IdUsuario",
                table: "Cuenta");

            migrationBuilder.DropColumn(
                name: "IdUsuario",
                table: "Categoria");

            migrationBuilder.RenameColumn(
                name: "Correo",
                table: "Usuario",
                newName: "Email");

            migrationBuilder.RenameIndex(
                name: "IX_Usuario_Correo",
                table: "Usuario",
                newName: "IX_Usuario_Email");

            migrationBuilder.AddColumn<string>(
                name: "FotoUrl",
                table: "Usuario",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirebaseUid",
                table: "Presupuesto",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FirebaseUid",
                table: "Movimiento",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FirebaseUid",
                table: "Cuenta",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FirebaseUid",
                table: "Categoria",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Usuario",
                table: "Usuario",
                column: "FirebaseUid");

            migrationBuilder.CreateIndex(
                name: "IX_Presupuesto_FirebaseUid",
                table: "Presupuesto",
                column: "FirebaseUid");

            migrationBuilder.CreateIndex(
                name: "IX_Movimiento_FirebaseUid",
                table: "Movimiento",
                column: "FirebaseUid");

            migrationBuilder.CreateIndex(
                name: "IX_Cuenta_FirebaseUid",
                table: "Cuenta",
                column: "FirebaseUid");

            migrationBuilder.CreateIndex(
                name: "IX_Categoria_FirebaseUid",
                table: "Categoria",
                column: "FirebaseUid");

            migrationBuilder.AddForeignKey(
                name: "FK_Categoria_Usuario_FirebaseUid",
                table: "Categoria",
                column: "FirebaseUid",
                principalTable: "Usuario",
                principalColumn: "FirebaseUid",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Cuenta_Usuario_FirebaseUid",
                table: "Cuenta",
                column: "FirebaseUid",
                principalTable: "Usuario",
                principalColumn: "FirebaseUid",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Movimiento_Usuario_FirebaseUid",
                table: "Movimiento",
                column: "FirebaseUid",
                principalTable: "Usuario",
                principalColumn: "FirebaseUid",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Presupuesto_Usuario_FirebaseUid",
                table: "Presupuesto",
                column: "FirebaseUid",
                principalTable: "Usuario",
                principalColumn: "FirebaseUid",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Categoria_Usuario_FirebaseUid",
                table: "Categoria");

            migrationBuilder.DropForeignKey(
                name: "FK_Cuenta_Usuario_FirebaseUid",
                table: "Cuenta");

            migrationBuilder.DropForeignKey(
                name: "FK_Movimiento_Usuario_FirebaseUid",
                table: "Movimiento");

            migrationBuilder.DropForeignKey(
                name: "FK_Presupuesto_Usuario_FirebaseUid",
                table: "Presupuesto");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Usuario",
                table: "Usuario");

            migrationBuilder.DropIndex(
                name: "IX_Presupuesto_FirebaseUid",
                table: "Presupuesto");

            migrationBuilder.DropIndex(
                name: "IX_Movimiento_FirebaseUid",
                table: "Movimiento");

            migrationBuilder.DropIndex(
                name: "IX_Cuenta_FirebaseUid",
                table: "Cuenta");

            migrationBuilder.DropIndex(
                name: "IX_Categoria_FirebaseUid",
                table: "Categoria");

            migrationBuilder.DropColumn(
                name: "FotoUrl",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "FirebaseUid",
                table: "Presupuesto");

            migrationBuilder.DropColumn(
                name: "FirebaseUid",
                table: "Movimiento");

            migrationBuilder.DropColumn(
                name: "FirebaseUid",
                table: "Cuenta");

            migrationBuilder.DropColumn(
                name: "FirebaseUid",
                table: "Categoria");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Usuario",
                newName: "Correo");

            migrationBuilder.RenameIndex(
                name: "IX_Usuario_Email",
                table: "Usuario",
                newName: "IX_Usuario_Correo");

            migrationBuilder.AddColumn<int>(
                name: "IdUsuario",
                table: "Usuario",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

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

            migrationBuilder.AddPrimaryKey(
                name: "PK_Usuario",
                table: "Usuario",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_FirebaseUid",
                table: "Usuario",
                column: "FirebaseUid",
                unique: true);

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
    }
}
