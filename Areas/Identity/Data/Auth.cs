using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using web_application_project_3_notyourunclebob.Areas.Identity.Data;

namespace web_application_project_3_notyourunclebob.Areas.Identity.Data;

public class Auth : IdentityDbContext<User>
{
    public Auth(DbContextOptions<Auth> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
        
    }
}
