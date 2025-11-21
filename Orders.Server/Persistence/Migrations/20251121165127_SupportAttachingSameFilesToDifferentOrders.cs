using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Orders.Server.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SupportAttachingSameFilesToDifferentOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Files_Order_OrderId",
                table: "Files");

            migrationBuilder.DropIndex(
                name: "IX_Files_OrderId",
                table: "Files");

            migrationBuilder.CreateTable(
                name: "OrderToFile",
                columns: table => new
                {
                    FilesId = table.Column<Guid>(type: "TEXT", nullable: false),
                    OrdersId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderToFile", x => new { x.FilesId, x.OrdersId });
                    table.ForeignKey(
                        name: "FK_OrderToFile_Files_FilesId",
                        column: x => x.FilesId,
                        principalTable: "Files",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderToFile_Order_OrdersId",
                        column: x => x.OrdersId,
                        principalTable: "Order",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql(@"
                INSERT INTO OrderToFile (FilesId, OrdersId)
                SELECT Id, OrderId
                FROM Files
                WHERE OrderId IS NOT NULL");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "Files");

            migrationBuilder.CreateIndex(
                name: "IX_OrderToFile_OrdersId",
                table: "OrderToFile",
                column: "OrdersId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OrderId",
                table: "Files",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Files_OrderId",
                table: "Files",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Files_Order_OrderId",
                table: "Files",
                column: "OrderId",
                principalTable: "Order",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.Sql(@"
                UPDATE Files f
                SET f.OrderId = (
                    SELECT OrdersId
                    FROM OrderToFile
                    WHERE FilesId = Files.Id
                    LIMIT 1
                )");

            migrationBuilder.DropTable(
                name: "OrderToFile");
        }
    }
}
