using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp26.Migrations
{
    /// <inheritdoc />
    public partial class student_course : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Std_crs",
                columns: table => new
                {
                    std_id = table.Column<int>(type: "int", nullable: false),
                    crs_id = table.Column<int>(type: "int", nullable: false),
                    grade = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Std_crs", x => new { x.std_id, x.crs_id });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Std_crs");
        }
    }
}
