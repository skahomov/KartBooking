using Microsoft.EntityFrameworkCore;
using KartBooking.model;

namespace KartBooking.database;

/// <summary>
/// Контекст базы данных системы бронирования картинга.
/// DbSet-поля соответствуют таблицам PostgreSQL.
/// </summary>
public class KartingDbContext(DbContextOptions<KartingDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Track> Tracks { get; set; }
    public DbSet<Kart> Karts { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<CustomerStatistic> CustomerStatistics { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Настройки таблицы клиентов.
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.FirstName)
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(c => c.LastName)
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(c => c.FullName)
                .HasMaxLength(201)
                .IsRequired();
            entity.Property(c => c.Email)
                .HasMaxLength(256)
                .IsRequired();
            entity.Property(c => c.BirthDate)
                .IsRequired();

            // Уникальный индекс на email
            entity.HasIndex(c => c.Email).IsUnique();
        });

        // Настройки таблицы треков.
        modelBuilder.Entity<Track>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Name)
                .HasMaxLength(200)
                .IsRequired();
            entity.Property(t => t.Description)
                .HasMaxLength(1000);
            entity.Property(t => t.Town)
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(t => t.Length)
                .IsRequired();
        });

        // Настройки таблицы картов.
        modelBuilder.Entity<Kart>(entity =>
        {
            entity.HasKey(k => k.Id);
            entity.Property(k => k.KartNum)
                .IsRequired();
            entity.Property(k => k.HorsePower)
                .IsRequired();
            
            // Внешний ключ к Track
            entity.HasOne<Track>()
                .WithMany()
                .HasForeignKey(k => k.TrackId)
                .OnDelete(DeleteBehavior.Restrict); // нельзя удалить трек, если на нём есть карты
        });

        // Настройки таблицы бронирований.
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Date)
                .IsRequired();
            entity.Property(b => b.TimeSlot)
                .IsRequired();
            
            // Хранение enum как строки (например, "Booked", "Canceled")
            entity.Property(b => b.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();
            
            entity.Property(b => b.CreatedAtUtc)
                .IsRequired()
                .HasDefaultValueSql("NOW()");
            
            entity.Property(b => b.UpdatedAtUtc)
                .IsRequired()
                .HasDefaultValueSql("NOW()");

            // Внешние ключи
            entity.HasOne<Customer>()
                .WithMany()
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne<Track>()
                .WithMany()
                .HasForeignKey(b => b.TrackId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne<Kart>()
                .WithMany()
                .HasForeignKey(b => b.KartId)
                .OnDelete(DeleteBehavior.Restrict);

            // Уникальное ограничение: на один трек, карт, дату и слот нельзя забронировать дважды
            entity.HasIndex(b => new { b.TrackId, b.KartId, b.Date, b.TimeSlot })
                .IsUnique()
                .HasDatabaseName("IX_Booking_UniqueSlot");
            
            // Индексы для частых запросов
            entity.HasIndex(b => b.CustomerId);
            entity.HasIndex(b => b.Status);
            entity.HasIndex(b => b.Date);
        });
        
        modelBuilder.Entity<CustomerStatistic>(entity =>
        {
            entity.HasKey(us => us.Id);
            entity.HasIndex(us => us.CustomerId).IsUnique();
            entity.HasOne(us => us.Customer)
                .WithOne()
                .HasForeignKey<CustomerStatistic>(us => us.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Property(us => us.ActiveBookingsCount).IsRequired();
            entity.Property(us => us.CanceledBookingsCount).IsRequired();
        });
    }
}