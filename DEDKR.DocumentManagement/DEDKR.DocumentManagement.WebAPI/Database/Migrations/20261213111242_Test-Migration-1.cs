using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DEDKR.DocumentManagement.WebAPI.Database.Migrations
{
    /// <inheritdoc />
    public partial class TestMigration1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "document_types",
                columns: table => new
                {
                    uid = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    created_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    parent_uid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    display_order = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_document_types", x => x.uid);
                    table.CheckConstraint("ck_document_types_display_order", "[display_order] >= 0");
                    table.CheckConstraint("ck_document_types_parent_uid", "[parent_uid] IS NULL OR [parent_uid] <> [uid]");
                    table.ForeignKey(
                        name: "fk_document_types_parent_uid",
                        column: x => x.parent_uid,
                        principalTable: "document_types",
                        principalColumn: "uid");
                });

            migrationBuilder.CreateTable(
                name: "storage_institutions",
                columns: table => new
                {
                    uid = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    created_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    short_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    abbreviation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    postal_code = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    phone_number = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    fax_number = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                    website_url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    activity_start_date = table.Column<DateTime>(type: "date", nullable: true),
                    activity_end_date = table.Column<DateTime>(type: "date", nullable: true),
                    activity_period_note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_storage_institutions", x => x.uid);
                    table.CheckConstraint("ck_storage_institutions_activity_period", "[activity_start_date] IS NULL OR\r\n[activity_end_date] IS NULL OR\r\n[activity_end_date] >= [activity_start_date]");
                });

            migrationBuilder.CreateTable(
                name: "document_type_storage_institutions",
                columns: table => new
                {
                    document_type_uid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    storage_institution_uid = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_document_type_storage_institutions", x => new { x.document_type_uid, x.storage_institution_uid });
                    table.ForeignKey(
                        name: "fk_document_type_storage_institutions_document_type",
                        column: x => x.document_type_uid,
                        principalTable: "document_types",
                        principalColumn: "uid");
                    table.ForeignKey(
                        name: "fk_document_type_storage_institutions_storage_institution",
                        column: x => x.storage_institution_uid,
                        principalTable: "storage_institutions",
                        principalColumn: "uid");
                });

            migrationBuilder.CreateIndex(
                name: "ix_document_type_storage_institutions_storage_institution_uid",
                table: "document_type_storage_institutions",
                column: "storage_institution_uid");

            migrationBuilder.CreateIndex(
                name: "ix_document_types_parent_uid",
                table: "document_types",
                column: "parent_uid");

            migrationBuilder.CreateIndex(
                name: "ix_storage_institutions_abbreviation",
                table: "storage_institutions",
                column: "abbreviation");

            migrationBuilder.CreateIndex(
                name: "ix_storage_institutions_name",
                table: "storage_institutions",
                column: "name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "document_type_storage_institutions");

            migrationBuilder.DropTable(
                name: "document_types");

            migrationBuilder.DropTable(
                name: "storage_institutions");
        }
    }
}
