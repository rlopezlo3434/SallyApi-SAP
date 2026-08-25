using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppVentasAPI.Data.Migrations
{
    public partial class CambiosTablas : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<string>(
            //    name: "draftEntry",
            //    table: "Pedido",
            //    type: "nvarchar(max)",
            //    nullable: true);

            //migrationBuilder.AddColumn<int>(
            //    name: "estado",
            //    table: "Pedido",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);

            //migrationBuilder.AddColumn<int>(
            //    name: "grupo",
            //    table: "CondicionPago",
            //    type: "int",
            //    nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "draftEntry",
                table: "Pedido");

            migrationBuilder.DropColumn(
                name: "estado",
                table: "Pedido");

            migrationBuilder.DropColumn(
                name: "grupo",
                table: "CondicionPago");
        }
    }
}
