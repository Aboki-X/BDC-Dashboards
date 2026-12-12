using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbokiFx_bdc.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditLogFieldsToUserActivityLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BdcUserActivityLogs_AspNetBDCUsers_UserId",
                table: "BdcUserActivityLogs");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "BdcUserActivityLogs",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Action",
                table: "BdcUserActivityLogs",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "BdcCompanyId",
                table: "BdcUserActivityLogs",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "EntityId",
                table: "BdcUserActivityLogs",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "EntityName",
                table: "BdcUserActivityLogs",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Metadata",
                table: "BdcUserActivityLogs",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Outcome",
                table: "BdcUserActivityLogs",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddForeignKey(
                name: "FK_BdcUserActivityLogs_AspNetBDCUsers_UserId",
                table: "BdcUserActivityLogs",
                column: "UserId",
                principalTable: "AspNetBDCUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BdcUserActivityLogs_AspNetBDCUsers_UserId",
                table: "BdcUserActivityLogs");

            migrationBuilder.DropColumn(
                name: "Action",
                table: "BdcUserActivityLogs");

            migrationBuilder.DropColumn(
                name: "BdcCompanyId",
                table: "BdcUserActivityLogs");

            migrationBuilder.DropColumn(
                name: "EntityId",
                table: "BdcUserActivityLogs");

            migrationBuilder.DropColumn(
                name: "EntityName",
                table: "BdcUserActivityLogs");

            migrationBuilder.DropColumn(
                name: "Metadata",
                table: "BdcUserActivityLogs");

            migrationBuilder.DropColumn(
                name: "Outcome",
                table: "BdcUserActivityLogs");

            migrationBuilder.UpdateData(
                table: "BdcUserActivityLogs",
                keyColumn: "UserId",
                keyValue: null,
                column: "UserId",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "BdcUserActivityLogs",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddForeignKey(
                name: "FK_BdcUserActivityLogs_AspNetBDCUsers_UserId",
                table: "BdcUserActivityLogs",
                column: "UserId",
                principalTable: "AspNetBDCUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
