using Microsoft.EntityFrameworkCore;
using MIST450Project2Anderson.Models;

namespace MIST450Project2Anderson.Data
{
    public class SnowCastDbContext : DbContext
    {
        public SnowCastDbContext(DbContextOptions<SnowCastDbContext> options) : base(options)
        {
        }

        public DbSet<SkiTrip> SkiTrips { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SkiTrip>().HasData(
                new SkiTrip { SkiTripId = 1, TripName = "WVU Weekend Trip", ResortName = "Snowshoe Mountain", City = "Snowshoe", TripDate = new DateTime(2026, 12, 5), Guests = 4 },
                new SkiTrip { SkiTripId = 2, TripName = "Pittsburgh Day Trip", ResortName = "Seven Springs", City = "Seven Springs", TripDate = new DateTime(2026, 12, 6), Guests = 2 },
                new SkiTrip { SkiTripId = 3, TripName = "Colorado Powder Week", ResortName = "Vail", City = "Vail", TripDate = new DateTime(2026, 12, 8), Guests = 3 },
                new SkiTrip { SkiTripId = 4, TripName = "Utah Trip", ResortName = "Park City Mountain", City = "Park City", TripDate = new DateTime(2026, 12, 9), Guests = 2 },
                new SkiTrip { SkiTripId = 5, TripName = "Vermont Holiday Trip", ResortName = "Killington", City = "Killington", TripDate = new DateTime(2026, 12, 27), Guests = 5 }
            );
        }
    }
}
