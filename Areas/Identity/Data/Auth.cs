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

    /** 
     * this seeds the database with a default admin user if it doesn't already exist 
     */ 
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => 
        optionsBuilder.UseSeeding((context, _) => 
        { 
            var user = context.Set<User>().FirstOrDefault(u => u.UserName == "admin@example.com"); 
            if (user == null) 
            { 
                user = new User 
                { 
                    UserName = "admin@example.com", 
                    NormalizedUserName = "ADMIN@EXAMPLE.COM", 
                    Email = "admin@example.com", 
                    NormalizedEmail = "ADMIN@EXAMPLE.COM", 
                    EmailConfirmed = true, 
                    LockoutEnabled = false 
                }; 
                user.PasswordHash = new PasswordHasher<User>().HashPassword(user, "admin"); 
 
                context.Set<User>().Add(user); 
                context.SaveChanges(); 
            } 
        });
}
