using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace web_application_project_3_notyourunclebob.Migrations.Permalinks
{
    /// <inheritdoc />
    public partial class PermalinksCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tblCategories",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    category = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCategories", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tblPermalinks",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    permalink = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    label = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    categoryId = table.Column<int>(type: "int", nullable: false),
                    pinned = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPermalinks", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "tblCategories",
                columns: new[] { "id", "category" },
                values: new object[,]
                {
                    { 1, "Technology" },
                    { 2, "School" },
                    { 3, "Entertainment" },
                    { 4, "Social" }
                });

            migrationBuilder.InsertData(
                table: "tblPermalinks",
                columns: new[] { "id", "categoryId", "label", "permalink", "pinned" },
                values: new object[,]
                {
                    { 1, 2, "NSCC", "https://www.nscc.ca", true },
                    { 2, 4, "LinkedIn", "http://linkedin.com", false },
                    { 3, 2, "BrightSpace", "https://nscconline.brightspace.com", true },
                    { 4, 2, "LinkedIn Learning", "https://www.linkedin.com/learning", false },
                    { 5, 2, "AWS Acadamy", "https://www.awsacademy.com", false },
                    { 6, 1, "NextJs Docs", "https://en.nextjs.im/docs", false },
                    { 7, 1, "ASP Docs", "https://learn.microsoft.com/en-us", false },
                    { 8, 1, "Git Docs", "https://git-scm.com/docs", false },
<<<<<<< HEAD
                    { 9, 4, "GitHub", "https://github.com", true },
=======
                    { 9, 1, "GitHub", "https://github.com", true },
>>>>>>> AdminForms
                    { 10, 1, "GIMP Development", "https://developer.gimp.org", false },
                    { 11, 1, "Menson build system", "https://mesonbuild.com", false },
                    { 12, 1, "Docker Docs", "https://docs.docker.com", false },
                    { 13, 1, "Quicktype Json converter", "https://quicktype.io", false },
                    { 14, 1, "Tailwind", "https://tailwindcss.com", false },
                    { 15, 1, "Bootstrap", "https://getbootstrap.com", false },
                    { 16, 3, "GiantBomb", "https://www.giantbomb.com", false },
                    { 17, 3, "Gamers Nexus", "https://gamersnexus.net", false },
                    { 18, 3, "Level 1 Techs", "https://level1techs.com", false },
                    { 19, 3, "GOG", "https://www.gog.com/en", false },
                    { 20, 3, "YouTube", "https://www.youtube.com", false },
                    { 21, 3, "Twitch", "https://www.twitch.tv", false },
                    { 22, 3, "404 Media", "https://www.404media.co", false },
                    { 23, 3, "Aftermath", "https://aftermath.site", false },
                    { 24, 1, "Coolors", "https://coolors.co", false },
                    { 25, 3, "Cool Zone Media", "https://www.coolzonemedia.com", false },
                    { 26, 3, "IHeart Media", "https://www.iheart.com", false },
                    { 27, 3, "Dropout TV", "https://watch.dropout.tv", false },
                    { 28, 4, "Reddit", "https://www.reddit.com", false },
                    { 29, 4, "Discord", "https://discord.com", false }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblCategories");

            migrationBuilder.DropTable(
                name: "tblPermalinks");
        }
    }
}
