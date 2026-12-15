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
            // ייחודי רק בין הזמנות פעילות - מאפשר להירשם שוב אחרי ביטול
            mb.Entity<Booking>().HasIndex(b => new { b.UserId, b.TripId }).IsUnique()
                .HasFilter("[Status] = 'Active'");
            // שמירת הסטטוס כטקסט, הזמנות קיימות יקבלו Active
            mb.Entity<Booking>().Property(b => b.Status).HasConversion<string>().HasMaxLength(20)
                .HasDefaultValue(BookingStatus.Active);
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
            // Tags
            mb.Entity<Tag>().HasData(
                new Tag { Id = 1, Name = "Family" },
                new Tag { Id = 2, Name = "Hard" },
                new Tag { Id = 3, Name = "Accessible" },
                new Tag { Id = 4, Name = "City Break" },
                new Tag { Id = 5, Name = "Nature" },
                new Tag { Id = 6, Name = "Food and Culture" });

            // Users (passwords: admin = Admin@2027, sara_cohen = User@2027, dana_levi = Guest@2027)
            mb.Entity<User>().HasData(
                new User
                {
                    Id = "000000018",
                    Name = "admin",
                    PasswordHash = "AQAAAAIAAYagAAAAEAECAwQFBgcICQoLDA0ODxANp4+93PXfT/SQWNeE8DIHH1UAOSD4CXxkHscqzrtGyQ==",
                    Role = UserRole.Admin
                },
                new User
                {
                    Id = "111111118",
                    Name = "sara_cohen",
                    PasswordHash = "AQAAAAIAAYagAAAAEBESExQVFhcYGRobHB0eHyC9LKqreygSsJIJTtQRqJr1m6wC/UhI0Q1efXvmv52UbQ==",
                    Role = UserRole.User
                },
                new User
                {
                    Id = "222222226",
                    Name = "dana_levi",
                    PasswordHash = "AQAAAAIAAYagAAAAECEiIyQlJicoKSorLC0uLzCM75fGIQw0X2G+PCsImtG/wHO5+u6z1gitNrOC5JI67w==",
                    Role = UserRole.User
                });

            // Trips
            mb.Entity<Trip>().HasData(
                new Trip
                {
                    Id = 1,
                    Name = "London City Break",
                    Destination = "London, UK",
                    Date = new DateTime(2027, 3, 15, 6, 30, 0),
                    Price = 2400m,
                    MaxPeople = 30,
                    Description = "Four days in London: Tower Bridge, museums and markets"
                },
                new Trip
                {
                    Id = 2,
                    Name = "Rome Classic Tour",
                    Destination = "Rome, Italy",
                    Date = new DateTime(2027, 4, 20, 9, 15, 0),
                    Price = 2100m,
                    MaxPeople = 25,
                    Description = "Ancient Rome, the Colosseum and Italian food"
                },
                new Trip
                {
                    Id = 3,
                    Name = "Swiss Alps Hiking",
                    Destination = "Zurich, Switzerland",
                    Date = new DateTime(2027, 5, 10, 7, 0, 0),
                    Price = 4800m,
                    MaxPeople = 20,
                    Description = "A week of mountain trails, lakes and cable cars"
                },
                new Trip
                {
                    Id = 4,
                    Name = "Milan and Lake Como",
                    Destination = "Milan, Italy",
                    Date = new DateTime(2027, 6, 1, 22, 45, 0),
                    Price = 2900m,
                    MaxPeople = 40,
                    Description = "Milan city tour and a day trip to Lake Como"
                },
                new Trip
                {
                    Id = 5,
                    Name = "Paris Weekend",
                    Destination = "Paris, France",
                    Date = new DateTime(2026, 1, 10, 5, 50, 0),
                    Price = 1900m,
                    MaxPeople = 15,
                    Description = "A short weekend in Paris"
                });

            // Bookings
            mb.Entity<Booking>().HasData(
                new Booking { Id = 1, UserId = "111111118", TripId = 1, People = 2, CreatedAt = new DateTime(2026, 11, 20, 10, 0, 0) },
                new Booking { Id = 2, UserId = "111111118", TripId = 2, People = 3, CreatedAt = new DateTime(2026, 11, 25, 18, 30, 0) },
                new Booking { Id = 3, UserId = "111111118", TripId = 5, People = 2, CreatedAt = new DateTime(2025, 12, 1, 12, 0, 0) });

            // Trip-Tag links (rows in the TagTrip join table)
            mb.Entity<Trip>().HasMany(t => t.Tags).WithMany(g => g.Trips)
                .UsingEntity(j => j.HasData(
                    new { TripsId = 1, TagsId = 4 },
                    new { TripsId = 1, TagsId = 1 },
                    new { TripsId = 1, TagsId = 3 },
                    new { TripsId = 2, TagsId = 4 },
                    new { TripsId = 2, TagsId = 6 },
                    new { TripsId = 3, TagsId = 5 },
                    new { TripsId = 3, TagsId = 2 },
                    new { TripsId = 4, TagsId = 5 },
                    new { TripsId = 4, TagsId = 6 },
                    new { TripsId = 5, TagsId = 4 }));
        }
    }

    }