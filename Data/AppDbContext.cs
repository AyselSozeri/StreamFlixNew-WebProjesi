
using Microsoft.EntityFrameworkCore;
using StreamFlix.Models;

namespace StreamFlix.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Comment> Comments { get; set; }
        public DbSet<Movie> Movies { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<UserWatchlist> Watchlists { get; set; }

        public DbSet<UserFavorite> UserFavorites { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)

        {

            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<UserFavorite>()
                .HasKey(x => new { x.UserId, x.MovieId });
            modelBuilder.Entity<UserFavorite>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId);
            modelBuilder.Entity<UserFavorite>()
                .HasOne(x => x.Movie)
                .WithMany()
                .HasForeignKey(x => x.MovieId);   
     }



        


        





    }
}
