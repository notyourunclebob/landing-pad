using web_application_project_3_notyourunclebob.Models;
using Microsoft.EntityFrameworkCore;

namespace web_application_project_3_notyourunclebob.Data
{
    public class PermalinksContext : DbContext
    {
        public DbSet<Permalinks> tblPermalinks { get; set; }
        public DbSet<Categories> tblCategories { get; set; }

        public PermalinksContext(DbContextOptions<PermalinksContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Permalinks>().HasData(
                new Permalinks { id = 1, permalink = "https://www.nscc.ca", label = "NSCC", categoryId = 2, pinned = true},
                new Permalinks { id = 2, permalink = "http://linkedin.com", label = "LinkedIn", categoryId = 4, pinned = false},
                new Permalinks { id = 3, permalink = "https://nscconline.brightspace.com", label = "BrightSpace", categoryId = 2, pinned = true},
                new Permalinks { id = 4, permalink = "https://www.linkedin.com/learning", label = "LinkedIn Learning", categoryId = 2, pinned = false},
                new Permalinks { id = 5, permalink = "https://www.awsacademy.com", label = "AWS Acadamy", categoryId = 2, pinned = false},
                new Permalinks { id = 6, permalink = "https://en.nextjs.im/docs", label = "NextJs Docs", categoryId = 1, pinned = false},
                new Permalinks { id = 7, permalink = "https://learn.microsoft.com/en-us", label = "ASP Docs", categoryId = 1, pinned = false},
                new Permalinks { id = 8, permalink = "https://git-scm.com/docs", label = "Git Docs", categoryId = 1, pinned = false},
                new Permalinks { id = 9, permalink = "https://github.com", label = "GitHub", categoryId = 1, pinned = true},
                new Permalinks { id = 10, permalink = "https://developer.gimp.org", label = "GIMP Development", categoryId = 1, pinned = false},
                new Permalinks { id = 11, permalink = "https://mesonbuild.com", label = "Menson build system", categoryId = 1, pinned = false},
                new Permalinks { id = 12, permalink = "https://docs.docker.com", label = "Docker Docs", categoryId = 1, pinned = false},
                new Permalinks { id = 13, permalink = "https://quicktype.io", label = "Quicktype Json converter", categoryId = 1, pinned = false},
                new Permalinks { id = 14, permalink = "https://tailwindcss.com", label = "Tailwind", categoryId = 1, pinned = false},
                new Permalinks { id = 15, permalink = "https://getbootstrap.com", label = "Bootstrap", categoryId = 1, pinned = false},
                new Permalinks { id = 16, permalink = "https://www.giantbomb.com", label = "GiantBomb", categoryId = 3, pinned = false},
                new Permalinks { id = 17, permalink = "https://gamersnexus.net", label = "Gamers Nexus", categoryId = 3, pinned = false},
                new Permalinks { id = 18, permalink = "https://level1techs.com", label = "Level 1 Techs", categoryId = 3, pinned = false},
                new Permalinks { id = 19, permalink = "https://www.gog.com/en", label = "GOG", categoryId = 3, pinned = false},
                new Permalinks { id = 20, permalink = "https://www.youtube.com", label = "YouTube", categoryId = 3, pinned = false},
                new Permalinks { id = 21, permalink = "https://www.twitch.tv", label = "Twitch", categoryId = 3, pinned = false},
                new Permalinks { id = 22, permalink = "https://www.404media.co", label = "404 Media", categoryId = 3, pinned = false},
                new Permalinks { id = 23, permalink = "https://aftermath.site", label = "Aftermath", categoryId = 3, pinned = false},
                new Permalinks { id = 24, permalink = "https://coolors.co", label = "Coolors", categoryId = 1, pinned = false},
                new Permalinks { id = 25, permalink = "https://www.coolzonemedia.com", label = "Cool Zone Media", categoryId = 3, pinned = false},
                new Permalinks { id = 26, permalink = "https://www.iheart.com", label = "IHeart Media", categoryId = 3, pinned = false},
                new Permalinks { id = 27, permalink = "https://watch.dropout.tv", label = "Dropout TV", categoryId = 3, pinned = false},
                new Permalinks { id = 28, permalink = "https://www.reddit.com", label = "Reddit", categoryId = 4, pinned = false},
                new Permalinks { id = 29, permalink = "https://discord.com", label = "Discord", categoryId = 4, pinned = false}
            );

            modelBuilder.Entity<Categories>().HasData(
                new Categories { id = 1, category = "Technology" },
                new Categories { id = 2, category = "School" },
                new Categories { id = 3, category = "Entertainment" },
                new Categories { id = 4, category = "Social" }
            );
        }
    }
}