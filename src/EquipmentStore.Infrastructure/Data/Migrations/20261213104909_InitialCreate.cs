using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EquipmentStore.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20261213104909_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Countries",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Countries", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: false),
                Role = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                IsApproved = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "EquipmentManufacturers",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                CreatedById = table.Column<int>(type: "integer", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                UpdatedById = table.Column<int>(type: "integer", nullable: true),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EquipmentManufacturers", x => x.Id);
                table.ForeignKey(
                    name: "FK_EquipmentManufacturers_Users_CreatedById",
                    column: x => x.CreatedById,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_EquipmentManufacturers_Users_UpdatedById",
                    column: x => x.UpdatedById,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "EquipmentTypes",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                CreatedById = table.Column<int>(type: "integer", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                UpdatedById = table.Column<int>(type: "integer", nullable: true),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EquipmentTypes", x => x.Id);
                table.ForeignKey(
                    name: "FK_EquipmentTypes_Users_CreatedById",
                    column: x => x.CreatedById,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_EquipmentTypes_Users_UpdatedById",
                    column: x => x.UpdatedById,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Equipments",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                PhotoLink = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                EquipmentTypeId = table.Column<int>(type: "integer", nullable: false),
                EquipmentManufacturerId = table.Column<int>(type: "integer", nullable: false),
                Model = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                SupplyCountryId = table.Column<int>(type: "integer", nullable: false),
                Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                CreatedById = table.Column<int>(type: "integer", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                UpdatedById = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Equipments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Equipments_Countries_SupplyCountryId",
                    column: x => x.SupplyCountryId,
                    principalTable: "Countries",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Equipments_EquipmentManufacturers_EquipmentManufacturerId",
                    column: x => x.EquipmentManufacturerId,
                    principalTable: "EquipmentManufacturers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Equipments_EquipmentTypes_EquipmentTypeId",
                    column: x => x.EquipmentTypeId,
                    principalTable: "EquipmentTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Equipments_Users_CreatedById",
                    column: x => x.CreatedById,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Equipments_Users_UpdatedById",
                    column: x => x.UpdatedById,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Countries_Name",
            table: "Countries",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EquipmentManufacturers_CreatedById",
            table: "EquipmentManufacturers",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_EquipmentManufacturers_Name",
            table: "EquipmentManufacturers",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EquipmentManufacturers_UpdatedById",
            table: "EquipmentManufacturers",
            column: "UpdatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Equipments_CreatedById",
            table: "Equipments",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Equipments_EquipmentManufacturerId",
            table: "Equipments",
            column: "EquipmentManufacturerId");

        migrationBuilder.CreateIndex(
            name: "IX_Equipments_EquipmentTypeId",
            table: "Equipments",
            column: "EquipmentTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_Equipments_SupplyCountryId",
            table: "Equipments",
            column: "SupplyCountryId");

        migrationBuilder.CreateIndex(
            name: "IX_Equipments_UpdatedById",
            table: "Equipments",
            column: "UpdatedById");

        migrationBuilder.CreateIndex(
            name: "IX_EquipmentTypes_CreatedById",
            table: "EquipmentTypes",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_EquipmentTypes_Name",
            table: "EquipmentTypes",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EquipmentTypes_UpdatedById",
            table: "EquipmentTypes",
            column: "UpdatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Equipments");

        migrationBuilder.DropTable(
            name: "Countries");

        migrationBuilder.DropTable(
            name: "EquipmentManufacturers");

        migrationBuilder.DropTable(
            name: "EquipmentTypes");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
