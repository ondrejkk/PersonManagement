using Microsoft.EntityFrameworkCore;
using Model.Entities;

namespace Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {
        }

        public DbSet<Person> Person { get; set; }
        public DbSet<Address> Address { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Person>(entity =>
            {
                entity.ToTable("person");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                    .HasColumnName("id");

                entity.Property(x => x.FirstName)
                    .HasColumnName("first_name");

                entity.Property(x => x.LastName)
                    .HasColumnName("last_name");

                entity.Property(x => x.Gender)
                    .HasColumnName("gender");

                entity.Property(x => x.DateOfBirth)
                    .HasColumnName("date_of_birth");

                entity.Property(x => x.DocumentId)
                    .HasColumnName("document_id");

                entity.Property(x => x.AddressId)
                    .HasColumnName("address_id");
            });

            modelBuilder.Entity<Address>(entity =>
            {
                entity.ToTable("address");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                    .HasColumnName("id");

                entity.Property(x => x.RawAddress)
                    .HasColumnName("raw_address");

                entity.Property(x => x.LocationName)
                    .HasColumnName("location_name");

                entity.Property(x => x.City)
                    .HasColumnName("city");

                entity.Property(x => x.Street)
                    .HasColumnName("street");

                entity.Property(x => x.PostalCode)
                    .HasColumnName("postal_code");

                entity.Property(x => x.Country)
                    .HasColumnName("country");

                entity.Property(x => x.Latitude)
                    .HasColumnName("latitude");

                entity.Property(x => x.Longitude)
                    .HasColumnName("longitude");

            });
        }

    }
}
