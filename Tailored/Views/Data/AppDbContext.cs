using Tailored.Models;

namespace Tailored.Views.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        public DbSet<Booking> Booking { get; set; }

        public DbSet<Hotel> Hotel { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<Preference> Preference { get; set; }
        public DbSet<Room> Room { get; set; }
        public DbSet<RoomImage> RoomImages { get; set; }
        public DbSet<RoomAvailability> RoomAvailabilities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasKey(u => u.ID); // force ID to be PK
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RoomAvailability>()
                .HasOne(ra => ra.Room)
                .WithMany(r => r.RoomAvailabilities) // Fix: Add RoomAvailabilities property to Room class
                .HasForeignKey(ra => ra.RoomId);
        }

    }
}


