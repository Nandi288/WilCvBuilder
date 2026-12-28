using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WilCvBuilder.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueUserGitHubUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Projects_UserId",
                table: "Projects");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_UserId_GitHubUrl",
                table: "Projects",
                columns: new[] { "UserId", "GitHubUrl" },
                unique: true,
                filter: "[GitHubUrl] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Projects_UserId_GitHubUrl",
                table: "Projects");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_UserId",
                table: "Projects",
                column: "UserId");
        }
    }
}
