using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Reflection.Emit;
using TestConsole1.Models;
using TestConsole1.Models.Cars;
using TestConsole1.Models.Persons;
using TestConsole1.Shared;

namespace TestConsole1.Database;

public class MyDbContext : DbContext, IUnitOfWork
{
    public DbSet<Person> Persons { get; set; }

    public DbSet<Models.Cars.Car> Cars { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        optionsBuilder.UseSqlServer("Server=localhost;Database=BookDB;Integrated Security=True;TrustServerCertificate=True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new PersonConfiguration());
        modelBuilder.ApplyConfiguration(new CarConfiguration());
    }

    public async Task SaveChangesAsync()
    {
        await base.SaveChangesAsync();
    }
}

public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        var weightConverter = new ValueConverter<Weight, decimal>(
          v => v.Value,
          v => new Weight(v)
       );

        builder.ToTable("Persons");

        builder.Property(e => e.Id)
                .ValueGeneratedNever();

        builder.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(50);

        builder.Property(e => e.Weight)
                .HasConversion(weightConverter);

        builder.PrimitiveCollection(p => p.CarIds)
            .HasColumnName("CarId")
            .ElementType();

        //builder.PrimitiveCollection(p => p.CarIds)
        //    //.HasColumnOrder("PersonId");
        //    .ToTable("PersonCars");
    }
}

public class CarConfiguration : IEntityTypeConfiguration<Car>
{
    public void Configure(EntityTypeBuilder<Car> builder)
    {
        builder.ToTable("Cars");

        builder.Property(e => e.Id)
            .ValueGeneratedNever();

        builder.Property(e => e.Name)
            .HasMaxLength(20)
            .IsRequired();
    }
}
