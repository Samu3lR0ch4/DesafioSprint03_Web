using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DesafioSprint03_Web.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarImagemUrlLanche : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagemUrl",
                table: "Lanches",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagemUrl",
                table: "Lanches");
        }
    }
}
