using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlantMed.Migrations
{
    /// <inheritdoc />
    public partial class AddComments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Plants_PlantId",
                table: "Comments");

            migrationBuilder.AlterColumn<int>(
                name: "PlantId",
                table: "Comments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Plants_PlantId",
                table: "Comments",
                column: "PlantId",
                principalTable: "Plants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Plants_PlantId",
                table: "Comments");

            migrationBuilder.AlterColumn<int>(
                name: "PlantId",
                table: "Comments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Plants_PlantId",
                table: "Comments",
                column: "PlantId",
                principalTable: "Plants",
                principalColumn: "Id");
        }
    }
}
