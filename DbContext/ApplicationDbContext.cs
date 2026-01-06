using FCILibararyManagementSystemReactApp.Server.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FCILibararyManagementSystemReactApp.Server.DbContext
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<string>, string>
    {
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }

        public DbSet<AuthorBook> AuthorBooks { get; set; }

        public DbSet<PublisherBook> PublisherBooks { get; set; }

        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<BorrowBook> BorrowBooks { get; set; }
        public DbSet<ReportForBook> ReportsForBooks { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItems> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }

        public ApplicationDbContext() : base()
        {
        }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            //Configuration => Change Names of Identity Tables
            //1
            builder.Entity<ApplicationUser>(e =>
            e.ToTable("Users"));
            //2
            builder.Entity<IdentityUserClaim<string>>(e =>
            e.ToTable("UserClaims"));
            //3
            builder.Entity<IdentityUserLogin<string>>(e =>
            e.ToTable("UserLogins"));
            //4
            builder.Entity<IdentityUserToken<string>>(e =>
            e.ToTable("UserTokens"));
            //5
            builder.Entity<IdentityRole>(e =>
            e.ToTable("Roles"));
            //6
            builder.Entity<IdentityUserRole<string>>(e =>
            e.ToTable("UserRoles"));

        }

    }
}
