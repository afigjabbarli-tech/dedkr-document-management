using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DEDKR.DocumentManagement.WebAPI.Database.Migrations
{
    /// <inheritdoc />
    public partial class TestMigration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "source_categories",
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
                    name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    display_order = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_source_categories", x => x.uid);
                    table.CheckConstraint("ck_source_categories_display_order", "[display_order] >= 0");
                    table.CheckConstraint("ck_source_categories_parent_uid", "[parent_uid] IS NULL OR [parent_uid] <> [uid]");
                    table.ForeignKey(
                        name: "fk_source_categories_parent_uid",
                        column: x => x.parent_uid,
                        principalTable: "source_categories",
                        principalColumn: "uid");
                });

            migrationBuilder.CreateIndex(
                name: "ix_source_categories_parent_uid",
                table: "source_categories",
                column: "parent_uid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "source_categories");
        }
    }
}
