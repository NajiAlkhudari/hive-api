using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Book.DB.Migrations
{
    /// <inheritdoc />
    public partial class AddMultiTenancyFoundation_Tenants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var legacyTenantId = new Guid("11111111-1111-1111-1111-111111111111");

            migrationBuilder.RenameColumn(
                name: "createdAt",
                table: "VendorProfiles",
                newName: "CreatedAt");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "VendorProfiles",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "VendorProfiles",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: legacyTenantId);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "VendorProfiles",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Users",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: legacyTenantId);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Users",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Services",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "Services",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: legacyTenantId);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Services",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "ServiceAvailabilities",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "ServiceAvailabilities",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: legacyTenantId);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "ServiceAvailabilities",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Ratings",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "Ratings",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: legacyTenantId);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Ratings",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "PasswordResetTokens",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "PasswordResetTokens",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: legacyTenantId);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "PasswordResetTokens",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Clients",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "Clients",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: legacyTenantId);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Clients",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Boooks",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "Boooks",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: legacyTenantId);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Boooks",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "BlockedSlots",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "BlockedSlots",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: legacyTenantId);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "BlockedSlots",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.CreateTable(
                name: "Tenants",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tenants", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Tenants",
                columns: new[] { "Id", "Name", "Slug", "IsActive", "CreatedAt", "UpdatedAt" },
                values: new object[] { legacyTenantId, "Legacy Tenant", "default", true, DateTime.UtcNow, DateTime.UtcNow });

            migrationBuilder.CreateIndex(
                name: "IX_VendorProfiles_TenantId",
                table: "VendorProfiles",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_TenantId",
                table: "Users",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_TenantId",
                table: "Services",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceAvailabilities_TenantId",
                table: "ServiceAvailabilities",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_TenantId",
                table: "Ratings",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_PasswordResetTokens_TenantId",
                table: "PasswordResetTokens",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_TenantId",
                table: "Clients",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Boooks_TenantId",
                table: "Boooks",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_BlockedSlots_TenantId",
                table: "BlockedSlots",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Tenants_Slug",
                table: "Tenants",
                column: "Slug",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BlockedSlots_Tenants_TenantId",
                table: "BlockedSlots",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Boooks_Tenants_TenantId",
                table: "Boooks",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_Tenants_TenantId",
                table: "Clients",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PasswordResetTokens_Tenants_TenantId",
                table: "PasswordResetTokens",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ratings_Tenants_TenantId",
                table: "Ratings",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceAvailabilities_Tenants_TenantId",
                table: "ServiceAvailabilities",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Services_Tenants_TenantId",
                table: "Services",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Tenants_TenantId",
                table: "Users",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VendorProfiles_Tenants_TenantId",
                table: "VendorProfiles",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BlockedSlots_Tenants_TenantId",
                table: "BlockedSlots");

            migrationBuilder.DropForeignKey(
                name: "FK_Boooks_Tenants_TenantId",
                table: "Boooks");

            migrationBuilder.DropForeignKey(
                name: "FK_Clients_Tenants_TenantId",
                table: "Clients");

            migrationBuilder.DropForeignKey(
                name: "FK_PasswordResetTokens_Tenants_TenantId",
                table: "PasswordResetTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_Ratings_Tenants_TenantId",
                table: "Ratings");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceAvailabilities_Tenants_TenantId",
                table: "ServiceAvailabilities");

            migrationBuilder.DropForeignKey(
                name: "FK_Services_Tenants_TenantId",
                table: "Services");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Tenants_TenantId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_VendorProfiles_Tenants_TenantId",
                table: "VendorProfiles");

            migrationBuilder.DropTable(
                name: "Tenants");

            migrationBuilder.DropIndex(
                name: "IX_VendorProfiles_TenantId",
                table: "VendorProfiles");

            migrationBuilder.DropIndex(
                name: "IX_Users_TenantId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Services_TenantId",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_ServiceAvailabilities_TenantId",
                table: "ServiceAvailabilities");

            migrationBuilder.DropIndex(
                name: "IX_Ratings_TenantId",
                table: "Ratings");

            migrationBuilder.DropIndex(
                name: "IX_PasswordResetTokens_TenantId",
                table: "PasswordResetTokens");

            migrationBuilder.DropIndex(
                name: "IX_Clients_TenantId",
                table: "Clients");

            migrationBuilder.DropIndex(
                name: "IX_Boooks_TenantId",
                table: "Boooks");

            migrationBuilder.DropIndex(
                name: "IX_BlockedSlots_TenantId",
                table: "BlockedSlots");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "VendorProfiles");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "VendorProfiles");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "ServiceAvailabilities");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "ServiceAvailabilities");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "ServiceAvailabilities");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Ratings");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Ratings");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "PasswordResetTokens");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "PasswordResetTokens");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Boooks");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Boooks");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "BlockedSlots");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "BlockedSlots");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "BlockedSlots");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "VendorProfiles",
                newName: "createdAt");

            migrationBuilder.AlterColumn<DateTime>(
                name: "createdAt",
                table: "VendorProfiles",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETUTCDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Users",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETUTCDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Ratings",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETUTCDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "PasswordResetTokens",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETUTCDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Boooks",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETUTCDATE()");
        }
    }
}
