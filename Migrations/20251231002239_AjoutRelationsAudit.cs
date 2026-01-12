using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ghotel.Migrations
{
    /// <inheritdoc />
    public partial class AjoutRelationsAudit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreeParId",
                table: "Reservations",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreeParUserId",
                table: "Reservations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EnregistreParId",
                table: "Paiements",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EnregistreParUserId",
                table: "Paiements",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Notifications",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CreeParId",
                table: "Reservations",
                column: "CreeParId");

            migrationBuilder.CreateIndex(
                name: "IX_Paiements_EnregistreParId",
                table: "Paiements",
                column: "EnregistreParId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_AspNetUsers_UserId",
                table: "Notifications",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Paiements_AspNetUsers_EnregistreParId",
                table: "Paiements",
                column: "EnregistreParId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_AspNetUsers_CreeParId",
                table: "Reservations",
                column: "CreeParId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_AspNetUsers_UserId",
                table: "Notifications");

            migrationBuilder.DropForeignKey(
                name: "FK_Paiements_AspNetUsers_EnregistreParId",
                table: "Paiements");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_AspNetUsers_CreeParId",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_CreeParId",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Paiements_EnregistreParId",
                table: "Paiements");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "CreeParId",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "CreeParUserId",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "EnregistreParId",
                table: "Paiements");

            migrationBuilder.DropColumn(
                name: "EnregistreParUserId",
                table: "Paiements");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Notifications");
        }
    }
}
