using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace saas_starter_dotnet.Migrations
{
    /// <inheritdoc />
    public partial class created_org_switcher : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ActiveOrganizationId",
                table: "Users",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Users_ActiveOrganizationId",
                table: "Users",
                column: "ActiveOrganizationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Organizations_ActiveOrganizationId",
                table: "Users",
                column: "ActiveOrganizationId",
                principalTable: "Organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Organizations_ActiveOrganizationId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_ActiveOrganizationId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ActiveOrganizationId",
                table: "Users");
        }
    }
}
