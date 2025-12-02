using web_application_project_3_notyourunclebob.Models;
using Microsoft.EntityFrameworkCore;

namespace web_application_project_3_notyourunclebob.Data
{
    public class PermalinksContext : DbContext
    {
        public PermalinksContext(DbContextOptions<PermalinksContext> options) : base(options)
        {
            
        }

        public DbSet<Permalinks> tblPermalinks { get; set; }
        
    }

    public class CategoriesContext : DbContext
    {
        public CategoriesContext(DbContextOptions<CategoriesContext> options) : base(options)
        {
            
        }

        public DbSet<Categories> tblCategories { get; set; }
    }
}