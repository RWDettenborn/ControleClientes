using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ControleClientes.Migrations
{
    /// <inheritdoc />
    public partial class Servicos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdemServico_Clientes_ClienteId",
                table: "OrdemServico");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdemServico_Servico_ServicoId",
                table: "OrdemServico");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Servico",
                table: "Servico");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrdemServico",
                table: "OrdemServico");

            migrationBuilder.RenameTable(
                name: "Servico",
                newName: "Servicos");

            migrationBuilder.RenameTable(
                name: "OrdemServico",
                newName: "OrdensServico");

            migrationBuilder.RenameIndex(
                name: "IX_OrdemServico_ServicoId",
                table: "OrdensServico",
                newName: "IX_OrdensServico_ServicoId");

            migrationBuilder.RenameIndex(
                name: "IX_OrdemServico_ClienteId",
                table: "OrdensServico",
                newName: "IX_OrdensServico_ClienteId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Servicos",
                table: "Servicos",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrdensServico",
                table: "OrdensServico",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrdensServico_Clientes_ClienteId",
                table: "OrdensServico",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdensServico_Servicos_ServicoId",
                table: "OrdensServico",
                column: "ServicoId",
                principalTable: "Servicos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdensServico_Clientes_ClienteId",
                table: "OrdensServico");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdensServico_Servicos_ServicoId",
                table: "OrdensServico");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Servicos",
                table: "Servicos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrdensServico",
                table: "OrdensServico");

            migrationBuilder.RenameTable(
                name: "Servicos",
                newName: "Servico");

            migrationBuilder.RenameTable(
                name: "OrdensServico",
                newName: "OrdemServico");

            migrationBuilder.RenameIndex(
                name: "IX_OrdensServico_ServicoId",
                table: "OrdemServico",
                newName: "IX_OrdemServico_ServicoId");

            migrationBuilder.RenameIndex(
                name: "IX_OrdensServico_ClienteId",
                table: "OrdemServico",
                newName: "IX_OrdemServico_ClienteId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Servico",
                table: "Servico",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrdemServico",
                table: "OrdemServico",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrdemServico_Clientes_ClienteId",
                table: "OrdemServico",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdemServico_Servico_ServicoId",
                table: "OrdemServico",
                column: "ServicoId",
                principalTable: "Servico",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
