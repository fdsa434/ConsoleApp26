using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp26.Migrations
{
    /// <inheritdoc />
    public partial class courses_instructor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "crs_Ins",
                columns: table => new
                {
                    ins_id = table.Column<int>(type: "int", nullable: false),
                    crs_id = table.Column<int>(type: "int", nullable: false),
                    evaluate = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_crs_Ins", x => new { x.crs_id, x.ins_id });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "crs_Ins");
        }
    }
}
