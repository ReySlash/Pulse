using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectDomainModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ProductionHealthUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                    table.CheckConstraint("CK_Projects_SlugFormat", "\"Slug\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
                    table.CheckConstraint("CK_Projects_Status", "\"Status\" IN ('Active', 'Archived')");
                });

            migrationBuilder.CreateTable(
                name: "IngestionCredentials",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    Environment = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    KeyPrefix = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    KeyHash = table.Column<byte[]>(type: "bytea", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    RevokedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ReplacedByCredentialId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IngestionCredentials", x => x.Id);
                    table.UniqueConstraint("AK_IngestionCredentials_ProjectId_Id", x => new { x.ProjectId, x.Id });
                    table.CheckConstraint("CK_IngestionCredentials_Environment", "\"Environment\" IN ('Production', 'Staging')");
                    table.CheckConstraint("CK_IngestionCredentials_KeyHash", "octet_length(\"KeyHash\") = 32");
                    table.CheckConstraint("CK_IngestionCredentials_RevokedAt", "\"RevokedAt\" IS NULL OR \"RevokedAt\" >= \"CreatedAt\"");
                    table.ForeignKey(
                        name: "FK_IngestionCredentials_IngestionCredentials_ProjectId_Replace~",
                        columns: x => new { x.ProjectId, x.ReplacedByCredentialId },
                        principalTable: "IngestionCredentials",
                        principalColumns: new[] { "ProjectId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IngestionCredentials_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IngestionCredentials_ProjectId_Environment",
                table: "IngestionCredentials",
                columns: new[] { "ProjectId", "Environment" },
                unique: true,
                filter: "\"RevokedAt\" IS NULL AND \"Environment\" = 'Production'");

            migrationBuilder.CreateIndex(
                name: "IX_IngestionCredentials_ProjectId_Environment_KeyPrefix",
                table: "IngestionCredentials",
                columns: new[] { "ProjectId", "Environment", "KeyPrefix" });

            migrationBuilder.CreateIndex(
                name: "IX_IngestionCredentials_ProjectId_Id",
                table: "IngestionCredentials",
                columns: new[] { "ProjectId", "Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IngestionCredentials_ProjectId_ReplacedByCredentialId",
                table: "IngestionCredentials",
                columns: new[] { "ProjectId", "ReplacedByCredentialId" });

            migrationBuilder.CreateIndex(
                name: "IX_Projects_Slug",
                table: "Projects",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IngestionCredentials");

            migrationBuilder.DropTable(
                name: "Projects");
        }
    }
}
