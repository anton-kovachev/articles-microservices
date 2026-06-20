using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Submission.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Author_Remove_Title : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Title",
                table: "Persons",
                newName: "Honorific");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Honorific",
                table: "Persons",
                newName: "Title");
        }
    }
}
