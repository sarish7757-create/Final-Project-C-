using Microsoft.EntityFrameworkCore;
using TripPlanner.Models;
using TripPlanner.Models.Enums;

namespace TripPlanner.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        //טבלאות 
        public DbSet<User> Users { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Tag> Tags { get; set; }


        //חוקים
        protected override void OnModelCreating(ModelBuilder mb)
        {

            // User
            mb.Entity<User>().Property(u => u.Id).HasMaxLength(9).IsFixedLength().ValueGeneratedNever();
            mb.Entity<User>().HasIndex(u => u.Name).IsUnique();
            mb.Entity<User>().Property(u => u.Name).HasMaxLength(50);
            mb.Entity<User>().Property(u => u.Role).HasConversion<string>().HasMaxLength(20);

            // Trip
            mb.Entity<Trip>().Property(t => t.Name).HasMaxLength(100);
            mb.Entity<Trip>().Property(t => t.Destination).HasMaxLength(100);
            mb.Entity<Trip>().Property(t => t.Description).HasMaxLength(1000);
            mb.Entity<Trip>().Property(t => t.Price).HasPrecision(10, 2);
            mb.Entity<Trip>().HasMany(t => t.Tags).WithMany(g => g.Trips);

            // Booking
            mb.Entity<Booking>().HasIndex(b => new { b.UserId, b.TripId }).IsUnique();
            mb.Entity<Booking>().HasOne(b => b.User).WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId).OnDelete(DeleteBehavior.Restrict);
            mb.Entity<Booking>().HasOne(b => b.Trip).WithMany(t => t.Bookings)
                .HasForeignKey(b => b.TripId).OnDelete(DeleteBehavior.Restrict);

            // Tag
            mb.Entity<Tag>().Property(g => g.Name).HasMaxLength(30);
            SeedData(mb);
        }

        //נתונים התחלתיים
        private static void SeedData(ModelBuilder mb)
        {
            mb.Entity<Tag>().HasData(
                new Tag { Id = 1, Name = "Family" },
                new Tag { Id = 2, Name = "Hard" },
                new Tag { Id = 3, Name = "Accessible" });

            
            mb.Entity<User>().HasData(
                new User { Id = "000000018", Name = "admin", PasswordHash = "AQAAAAIAAYagAAAAEJBw4OMB9pCQudH/WnKl/pAxm3E31Mq3HNGtlbmPzihppIi76Q2aHYmbUN5vib7AEw==", Role = UserRole.Admin });

            
            mb.Entity<Trip>().HasData(
                new Trip
                {
                    Id = 1,
                    Name = "Eilat Diving",
                    Destination = "Eilat",
                    Date = new DateTime(2027, 3, 15),
                    Price = 250m,
                    MaxPeople = 30,
                    Description = "Diving day at the coral reef"
                },
                new Trip
                {
                    Id = 2,
                    Name = "Eilat Mountains Hike",
                    Destination = "Eilat",
                    Date = new DateTime(2027, 4, 20),
                    Price = 180m,
                    MaxPeople = 20
                },
                new Trip
                {
                    Id = 3,
                    Name = "Golan Streams",
                    Destination = "Golan",
                    Date = new DateTime(2027, 5, 10),
                    Price = 320m,
                    MaxPeople = 25
                },
                new Trip
                {
                    Id = 4,
                    Name = "Jerusalem Old City",
                    Destination = "Jerusalem",
                    Date = new DateTime(2027, 6, 1),
                    Price = 150m,
                    MaxPeople = 40
                },
                new Trip
                {
                    Id = 5,
                    Name = "Dead Sea Day",
                    Destination = "Dead Sea",
                    Date = new DateTime(2026, 1, 10),
                    Price = 200m,
                    MaxPeople = 15
                });

            // קישור טיולים לתגיות (שורות בטבלת TagTrip)
            mb.Entity<Trip>().HasMany(t => t.Tags).WithMany(g => g.Trips)
                .UsingEntity(j => j.HasData(
                    new { TripsId = 1, TagsId = 1 },
                    new { TripsId = 2, TagsId = 2 },
                    new { TripsId = 3, TagsId = 1 },
                    new { TripsId = 4, TagsId = 3 }));
        }


    }

}