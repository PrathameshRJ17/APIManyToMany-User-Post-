using APIManytoManysln.Domain;
using Microsoft.EntityFrameworkCore;

namespace ManytoManysln.Data
{
    public class UserPostContext : DbContext
    {
        public DbSet<User> users { get; set; }
        public DbSet<Post> posts { get; set; }
        public DbSet<UserPost> UserPosts { get; set; }

        public UserPostContext(DbContextOptions<UserPostContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source=DESKTOP-QU6AR53;database=ManyTManyAPI;integrated security=true;trustservercertificate=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {//fluent API
            modelBuilder.Entity<User>(
                u =>
                {
                    u.HasKey(x => x.UserId);
                    u.Property(x => x.UserName).IsRequired().HasMaxLength(20);
                    u.HasIndex(x => x.Email).IsUnique();
                });

            modelBuilder.Entity<Post>(
                p =>
                {
                    p.HasKey(x => x.PostId);
                    p.Property(x => x.title).IsRequired().HasMaxLength(20);
                    p.Property(x => x.content).IsRequired().HasMaxLength(2000);
                });

            modelBuilder.Entity<UserPost>(
                up =>
                {
                    up.HasKey(x => new { x.UserId, x.PostId });
                    up.HasOne(x=>x.Users)
                    .WithMany(up=>up.UserPosts)
                    .HasForeignKey(x=>x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity<UserPost>(
                up =>
                {
                    up.HasKey(x => new { x.UserId, x.PostId });
                    up.HasOne(x => x.Posts)
                    .WithMany(up => up.UserPosts)
                    .HasForeignKey(x => x.PostId)
                    .OnDelete(DeleteBehavior.Cascade);
                });
        }
    }
}
