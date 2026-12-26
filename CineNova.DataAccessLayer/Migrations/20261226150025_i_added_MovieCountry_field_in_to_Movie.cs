using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineNova.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class i_added_MovieCountry_field_in_to_Movie : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MovieCountry",
                table: "Movies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MovieCountry",
                table: "Movies");
        }
    }
}
