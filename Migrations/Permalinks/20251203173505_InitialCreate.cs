using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace web_application_project_3_notyourunclebob.Migrations.Permalinks
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tblPermalinks",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    permalink = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    categoryId = table.Column<int>(type: "int", nullable: false),
                    pinned = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPermalinks", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");
                migrationBuilder.Sql(@"
                    INSERT INTO `tblPermalinks` (`id`, `permalink`, `categoryId`, `pinned`) VALUES
                    (1,	'https://www.nscc.ca',	2,	1),
                    (2,	'http://linkedin.com',	4,	0),
                    (3,	'https://nscconline.brightspace.com',	2,	1),
                    (4,	'https://www.linkedin.com/learning',	2,	0),
                    (5,	'https://www.awsacademy.com',	2,	0),
                    (6,	'https://en.nextjs.im/docs',	1,	1),
                    (7,	'https://learn.microsoft.com/en-us',	1,	1),
                    (8,	'https://git-scm.com/docs',	1,	0),
                    (9,	'https://github.com',	4,	1),
                    (10,	'https://developer.gimp.org',	1,	0),
                    (11,	'https://mesonbuild.com',	1,	0),
                    (12,	'https://docs.docker.com',	1,	0),
                    (13,	'https://quicktype.io',	1,	0),
                    (14,	'https://tailwindcss.com',	1,	0),
                    (15,	'https://getbootstrap.com',	1,	0),
                    (16,	'https://www.giantbomb.com',	3,	0),
                    (17,	'https://gamersnexus.net',	3,	0),
                    (18,	'https://level1techs.com',	3,	0),
                    (19,	'https://www.gog.com/en',	3,	0),
                    (20,	'https://www.youtube.com',	3,	1),
                    (21,	'https://www.twitch.tv',	3,	0),
                    (22,	'https://www.404media.co',	3,	0),
                    (23,	'https://aftermath.site',	3,	0),
                    (24,	'https://coolors.co',	1,	0),
                    (25,	'https://www.coolzonemedia.com',	3,	0),
                    (26,	'https://www.iheart.com',	3,	1),
                    (27,	'https://watch.dropout.tv',	3,	0),
                    (28,	'https://www.reddit.com',	4,	0),
                    (29,	'https://discord.com',	4,	0);
                ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblPermalinks");
            migrationBuilder.DropTable(
                name: "tblCategories");
            
        }
    }
}
