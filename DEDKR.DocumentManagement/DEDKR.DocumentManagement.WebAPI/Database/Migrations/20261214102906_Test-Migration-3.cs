using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DEDKR.DocumentManagement.WebAPI.Database.Migrations
{
    /// <inheritdoc />
    public partial class TestMigration3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sources",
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
                    source_category_uid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    short_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    abbreviation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    activity_start_date = table.Column<DateTime>(type: "date", nullable: true),
                    activity_end_date = table.Column<DateTime>(type: "date", nullable: true),
                    activity_period_note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sources", x => x.uid);
                    table.CheckConstraint("ck_sources_activity_period", "[activity_start_date] IS NULL OR [activity_end_date] IS NULL OR [activity_end_date] >= [activity_start_date]");
                    table.ForeignKey(
                        name: "fk_sources_source_category_uid",
                        column: x => x.source_category_uid,
                        principalTable: "source_categories",
                        principalColumn: "uid");
                });

            migrationBuilder.CreateIndex(
                name: "ix_sources_abbreviation",
                table: "sources",
                column: "abbreviation");

            migrationBuilder.CreateIndex(
                name: "ix_sources_name",
                table: "sources",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "ix_sources_source_category_uid",
                table: "sources",
                column: "source_category_uid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sources");
        }
    }
}
