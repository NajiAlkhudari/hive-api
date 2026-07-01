using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Book.DB.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantScopedRelationshipConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BlockedSlots_VendorProfiles_VendorProfileId",
                table: "BlockedSlots");

            migrationBuilder.DropForeignKey(
                name: "FK_Boooks_Clients_ClientId",
                table: "Boooks");

            migrationBuilder.DropForeignKey(
                name: "FK_Boooks_Services_ServiceId",
                table: "Boooks");

            migrationBuilder.DropForeignKey(
                name: "FK_PasswordResetTokens_Users_UserId",
                table: "PasswordResetTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_Ratings_Clients_ClientId",
                table: "Ratings");

            migrationBuilder.DropForeignKey(
                name: "FK_Ratings_Services_ServiceId",
                table: "Ratings");

            migrationBuilder.DropForeignKey(
                name: "FK_Ratings_VendorProfiles_VendorProfileId",
                table: "Ratings");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceAvailabilities_Services_ServiceId",
                table: "ServiceAvailabilities");

            migrationBuilder.DropForeignKey(
                name: "FK_Services_Users_UserId",
                table: "Services");

            migrationBuilder.DropForeignKey(
                name: "FK_Services_VendorProfiles_VendorProfileId",
                table: "Services");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Clients_ClientId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_VendorProfiles_Users_UserId",
                table: "VendorProfiles");

            migrationBuilder.DropIndex(
                name: "IX_VendorProfiles_UserId",
                table: "VendorProfiles");

            migrationBuilder.DropIndex(
                name: "IX_Users_ClientId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Services_UserId",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_VendorProfileId",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_ServiceAvailabilities_ServiceId",
                table: "ServiceAvailabilities");

            migrationBuilder.DropIndex(
                name: "IX_Ratings_ClientId",
                table: "Ratings");

            migrationBuilder.DropIndex(
                name: "IX_Ratings_ServiceId",
                table: "Ratings");

            migrationBuilder.DropIndex(
                name: "IX_Ratings_VendorProfileId",
                table: "Ratings");

            migrationBuilder.DropIndex(
                name: "IX_PasswordResetTokens_UserId",
                table: "PasswordResetTokens");

            migrationBuilder.DropIndex(
                name: "IX_Boooks_ClientId",
                table: "Boooks");

            migrationBuilder.DropIndex(
                name: "IX_Boooks_ServiceId",
                table: "Boooks");

            migrationBuilder.DropIndex(
                name: "IX_BlockedSlots_VendorProfileId",
                table: "BlockedSlots");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_VendorProfiles_TenantId_Id",
                table: "VendorProfiles",
                columns: new[] { "TenantId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Users_TenantId_Id",
                table: "Users",
                columns: new[] { "TenantId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Services_TenantId_Id",
                table: "Services",
                columns: new[] { "TenantId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_ServiceAvailabilities_TenantId_Id",
                table: "ServiceAvailabilities",
                columns: new[] { "TenantId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Ratings_TenantId_Id",
                table: "Ratings",
                columns: new[] { "TenantId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_PasswordResetTokens_TenantId_Id",
                table: "PasswordResetTokens",
                columns: new[] { "TenantId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Clients_TenantId_Id",
                table: "Clients",
                columns: new[] { "TenantId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Boooks_TenantId_Id",
                table: "Boooks",
                columns: new[] { "TenantId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_BlockedSlots_TenantId_Id",
                table: "BlockedSlots",
                columns: new[] { "TenantId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_VendorProfiles_TenantId_UserId",
                table: "VendorProfiles",
                columns: new[] { "TenantId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_TenantId_ClientId",
                table: "Users",
                columns: new[] { "TenantId", "ClientId" });

            migrationBuilder.CreateIndex(
                name: "IX_Services_TenantId_UserId",
                table: "Services",
                columns: new[] { "TenantId", "UserId" });

            migrationBuilder.CreateIndex(
                name: "IX_Services_TenantId_VendorProfileId",
                table: "Services",
                columns: new[] { "TenantId", "VendorProfileId" });

            migrationBuilder.CreateIndex(
                name: "IX_ServiceAvailabilities_TenantId_ServiceId",
                table: "ServiceAvailabilities",
                columns: new[] { "TenantId", "ServiceId" });

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_TenantId_ClientId",
                table: "Ratings",
                columns: new[] { "TenantId", "ClientId" });

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_TenantId_ServiceId",
                table: "Ratings",
                columns: new[] { "TenantId", "ServiceId" });

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_TenantId_VendorProfileId",
                table: "Ratings",
                columns: new[] { "TenantId", "VendorProfileId" });

            migrationBuilder.CreateIndex(
                name: "IX_PasswordResetTokens_TenantId_UserId",
                table: "PasswordResetTokens",
                columns: new[] { "TenantId", "UserId" });

            migrationBuilder.CreateIndex(
                name: "IX_Boooks_TenantId_ClientId",
                table: "Boooks",
                columns: new[] { "TenantId", "ClientId" });

            migrationBuilder.CreateIndex(
                name: "IX_Boooks_TenantId_ServiceId",
                table: "Boooks",
                columns: new[] { "TenantId", "ServiceId" });

            migrationBuilder.CreateIndex(
                name: "IX_BlockedSlots_TenantId_VendorProfileId",
                table: "BlockedSlots",
                columns: new[] { "TenantId", "VendorProfileId" });

            migrationBuilder.AddForeignKey(
                name: "FK_BlockedSlots_VendorProfiles_TenantId_VendorProfileId",
                table: "BlockedSlots",
                columns: new[] { "TenantId", "VendorProfileId" },
                principalTable: "VendorProfiles",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Boooks_Clients_TenantId_ClientId",
                table: "Boooks",
                columns: new[] { "TenantId", "ClientId" },
                principalTable: "Clients",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Boooks_Services_TenantId_ServiceId",
                table: "Boooks",
                columns: new[] { "TenantId", "ServiceId" },
                principalTable: "Services",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PasswordResetTokens_Users_TenantId_UserId",
                table: "PasswordResetTokens",
                columns: new[] { "TenantId", "UserId" },
                principalTable: "Users",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ratings_Clients_TenantId_ClientId",
                table: "Ratings",
                columns: new[] { "TenantId", "ClientId" },
                principalTable: "Clients",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ratings_Services_TenantId_ServiceId",
                table: "Ratings",
                columns: new[] { "TenantId", "ServiceId" },
                principalTable: "Services",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ratings_VendorProfiles_TenantId_VendorProfileId",
                table: "Ratings",
                columns: new[] { "TenantId", "VendorProfileId" },
                principalTable: "VendorProfiles",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceAvailabilities_Services_TenantId_ServiceId",
                table: "ServiceAvailabilities",
                columns: new[] { "TenantId", "ServiceId" },
                principalTable: "Services",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Services_Users_TenantId_UserId",
                table: "Services",
                columns: new[] { "TenantId", "UserId" },
                principalTable: "Users",
                principalColumns: new[] { "TenantId", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_Services_VendorProfiles_TenantId_VendorProfileId",
                table: "Services",
                columns: new[] { "TenantId", "VendorProfileId" },
                principalTable: "VendorProfiles",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Clients_TenantId_ClientId",
                table: "Users",
                columns: new[] { "TenantId", "ClientId" },
                principalTable: "Clients",
                principalColumns: new[] { "TenantId", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VendorProfiles_Users_TenantId_UserId",
                table: "VendorProfiles",
                columns: new[] { "TenantId", "UserId" },
                principalTable: "Users",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BlockedSlots_VendorProfiles_TenantId_VendorProfileId",
                table: "BlockedSlots");

            migrationBuilder.DropForeignKey(
                name: "FK_Boooks_Clients_TenantId_ClientId",
                table: "Boooks");

            migrationBuilder.DropForeignKey(
                name: "FK_Boooks_Services_TenantId_ServiceId",
                table: "Boooks");

            migrationBuilder.DropForeignKey(
                name: "FK_PasswordResetTokens_Users_TenantId_UserId",
                table: "PasswordResetTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_Ratings_Clients_TenantId_ClientId",
                table: "Ratings");

            migrationBuilder.DropForeignKey(
                name: "FK_Ratings_Services_TenantId_ServiceId",
                table: "Ratings");

            migrationBuilder.DropForeignKey(
                name: "FK_Ratings_VendorProfiles_TenantId_VendorProfileId",
                table: "Ratings");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceAvailabilities_Services_TenantId_ServiceId",
                table: "ServiceAvailabilities");

            migrationBuilder.DropForeignKey(
                name: "FK_Services_Users_TenantId_UserId",
                table: "Services");

            migrationBuilder.DropForeignKey(
                name: "FK_Services_VendorProfiles_TenantId_VendorProfileId",
                table: "Services");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Clients_TenantId_ClientId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_VendorProfiles_Users_TenantId_UserId",
                table: "VendorProfiles");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_VendorProfiles_TenantId_Id",
                table: "VendorProfiles");

            migrationBuilder.DropIndex(
                name: "IX_VendorProfiles_TenantId_UserId",
                table: "VendorProfiles");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Users_TenantId_Id",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_TenantId_ClientId",
                table: "Users");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Services_TenantId_Id",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_TenantId_UserId",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_TenantId_VendorProfileId",
                table: "Services");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ServiceAvailabilities_TenantId_Id",
                table: "ServiceAvailabilities");

            migrationBuilder.DropIndex(
                name: "IX_ServiceAvailabilities_TenantId_ServiceId",
                table: "ServiceAvailabilities");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Ratings_TenantId_Id",
                table: "Ratings");

            migrationBuilder.DropIndex(
                name: "IX_Ratings_TenantId_ClientId",
                table: "Ratings");

            migrationBuilder.DropIndex(
                name: "IX_Ratings_TenantId_ServiceId",
                table: "Ratings");

            migrationBuilder.DropIndex(
                name: "IX_Ratings_TenantId_VendorProfileId",
                table: "Ratings");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_PasswordResetTokens_TenantId_Id",
                table: "PasswordResetTokens");

            migrationBuilder.DropIndex(
                name: "IX_PasswordResetTokens_TenantId_UserId",
                table: "PasswordResetTokens");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Clients_TenantId_Id",
                table: "Clients");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Boooks_TenantId_Id",
                table: "Boooks");

            migrationBuilder.DropIndex(
                name: "IX_Boooks_TenantId_ClientId",
                table: "Boooks");

            migrationBuilder.DropIndex(
                name: "IX_Boooks_TenantId_ServiceId",
                table: "Boooks");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_BlockedSlots_TenantId_Id",
                table: "BlockedSlots");

            migrationBuilder.DropIndex(
                name: "IX_BlockedSlots_TenantId_VendorProfileId",
                table: "BlockedSlots");

            migrationBuilder.CreateIndex(
                name: "IX_VendorProfiles_UserId",
                table: "VendorProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_ClientId",
                table: "Users",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_UserId",
                table: "Services",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_VendorProfileId",
                table: "Services",
                column: "VendorProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceAvailabilities_ServiceId",
                table: "ServiceAvailabilities",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_ClientId",
                table: "Ratings",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_ServiceId",
                table: "Ratings",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_VendorProfileId",
                table: "Ratings",
                column: "VendorProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_PasswordResetTokens_UserId",
                table: "PasswordResetTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Boooks_ClientId",
                table: "Boooks",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Boooks_ServiceId",
                table: "Boooks",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_BlockedSlots_VendorProfileId",
                table: "BlockedSlots",
                column: "VendorProfileId");

            migrationBuilder.AddForeignKey(
                name: "FK_BlockedSlots_VendorProfiles_VendorProfileId",
                table: "BlockedSlots",
                column: "VendorProfileId",
                principalTable: "VendorProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Boooks_Clients_ClientId",
                table: "Boooks",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Boooks_Services_ServiceId",
                table: "Boooks",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PasswordResetTokens_Users_UserId",
                table: "PasswordResetTokens",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ratings_Clients_ClientId",
                table: "Ratings",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ratings_Services_ServiceId",
                table: "Ratings",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ratings_VendorProfiles_VendorProfileId",
                table: "Ratings",
                column: "VendorProfileId",
                principalTable: "VendorProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceAvailabilities_Services_ServiceId",
                table: "ServiceAvailabilities",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Services_Users_UserId",
                table: "Services",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Services_VendorProfiles_VendorProfileId",
                table: "Services",
                column: "VendorProfileId",
                principalTable: "VendorProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Clients_ClientId",
                table: "Users",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VendorProfiles_Users_UserId",
                table: "VendorProfiles",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
