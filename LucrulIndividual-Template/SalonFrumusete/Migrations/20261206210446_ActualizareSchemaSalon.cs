using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalonFrumusete.Migrations
{
    /// <inheritdoc />
    public partial class ActualizareSchemaSalon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Telefon",
                table: "Specialisti",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Telefon",
                table: "Specialisti");
        }
    }
}
