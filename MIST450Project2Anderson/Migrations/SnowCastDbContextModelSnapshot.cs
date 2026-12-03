
using System;
using MIST450Project2Anderson.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace MIST450Project2Anderson.Migrations
{
    [DbContext(typeof(SnowCastDbContext))]
    partial class SnowCastDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.14")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("MIST450Project2Anderson.Models.SkiTrip", b =>
                {
                    b.Property<int>("SkiTripId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("SkiTripId"));

                    b.Property<string>("City")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<int>("Guests")
                        .HasColumnType("int");

                    b.Property<string>("ResortName")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<DateTime>("TripDate")
                        .HasColumnType("datetime2");

                    b.Property<string>("TripName")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("SkiTripId");

                    b.ToTable("SkiTrips");

                    b.HasData(
                        new
                        {
                            SkiTripId = 1,
                            City = "Snowshoe",
                            Guests = 4,
                            ResortName = "Snowshoe Mountain",
                            TripDate = new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            TripName = "WVU Weekend Trip"
                        },
                        new
                        {
                            SkiTripId = 2,
                            City = "Seven Springs",
                            Guests = 2,
                            ResortName = "Seven Springs",
                            TripDate = new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            TripName = "Pittsburgh Day Trip"
                        },
                        new
                        {
                            SkiTripId = 3,
                            City = "Vail",
                            Guests = 3,
                            ResortName = "Vail",
                            TripDate = new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            TripName = "Colorado Powder Week"
                        },
                        new
                        {
                            SkiTripId = 4,
                            City = "Park City",
                            Guests = 2,
                            ResortName = "Park City Mountain",
                            TripDate = new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            TripName = "Utah Trip"
                        },
                        new
                        {
                            SkiTripId = 5,
                            City = "Killington",
                            Guests = 5,
                            ResortName = "Killington",
                            TripDate = new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            TripName = "Vermont Holiday Trip"
                        });
                });
#pragma warning restore 612, 618
        }
    }
}
