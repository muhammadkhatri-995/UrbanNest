using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace UrbanNest.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIdentityAndEnquiryOwnership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "Enquiries" DROP CONSTRAINT IF EXISTS "FK_Enquiries_Properties_propertyId";

                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM information_schema.columns
                        WHERE table_schema = 'public' AND table_name = 'Enquiries' AND column_name = 'propertyId'
                    ) AND NOT EXISTS (
                        SELECT 1 FROM information_schema.columns
                        WHERE table_schema = 'public' AND table_name = 'Enquiries' AND column_name = 'PropertyId'
                    ) THEN
                        ALTER TABLE "Enquiries" RENAME COLUMN "propertyId" TO "PropertyId";
                    END IF;

                    IF EXISTS (
                        SELECT 1 FROM information_schema.columns
                        WHERE table_schema = 'public' AND table_name = 'Enquiries' AND column_name = 'createdAt'
                    ) AND NOT EXISTS (
                        SELECT 1 FROM information_schema.columns
                        WHERE table_schema = 'public' AND table_name = 'Enquiries' AND column_name = 'CreatedAt'
                    ) THEN
                        ALTER TABLE "Enquiries" RENAME COLUMN "createdAt" TO "CreatedAt";
                    END IF;
                END $$;

                DROP INDEX IF EXISTS "IX_Enquiries_propertyId";
                CREATE INDEX IF NOT EXISTS "IX_Enquiries_PropertyId" ON "Enquiries" ("PropertyId");
                """);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "Enquiries",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FullName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Role = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Enquiries_CreatedByUserId",
                table: "Enquiries",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.Sql("""
                ALTER TABLE "Enquiries" DROP CONSTRAINT IF EXISTS "FK_Enquiries_Properties_PropertyId";
                ALTER TABLE "Enquiries" ADD CONSTRAINT "FK_Enquiries_Properties_PropertyId"
                    FOREIGN KEY ("PropertyId") REFERENCES "Properties" ("Id") ON DELETE CASCADE;
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_Enquiries_Users_CreatedByUserId",
                table: "Enquiries",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Enquiries_Properties_PropertyId",
                table: "Enquiries");

            migrationBuilder.DropForeignKey(
                name: "FK_Enquiries_Users_CreatedByUserId",
                table: "Enquiries");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Enquiries_CreatedByUserId",
                table: "Enquiries");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Enquiries");

            migrationBuilder.RenameColumn(
                name: "PropertyId",
                table: "Enquiries",
                newName: "propertyId");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Enquiries",
                newName: "createdAt");

            migrationBuilder.RenameIndex(
                name: "IX_Enquiries_PropertyId",
                table: "Enquiries",
                newName: "IX_Enquiries_propertyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Enquiries_Properties_propertyId",
                table: "Enquiries",
                column: "propertyId",
                principalTable: "Properties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
