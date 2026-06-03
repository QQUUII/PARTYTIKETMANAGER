using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PartyTicketManager.Models;

namespace PartyTicketManager.Data;

public class ApplicationDbContext : IdentityDbContext
{
    /// <summary>
    /// Khởi tạo context với các tùy chọn.
    /// </summary>
    /// <param name="options">Tùy chọn cho DbContext.</param>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// DbSet cho bàn tiệc.
    /// </summary>
    public DbSet<PartyTable> Tables => Set<PartyTable>();

    /// <summary>
    /// DbSet cho vé.
    /// </summary>
    public DbSet<Ticket> Tickets => Set<Ticket>();

    /// <summary>
    /// DbSet cho nhật ký tình trạng bàn.
    /// </summary>
    public DbSet<TableOccupancyLog> TableOccupancyLogs => Set<TableOccupancyLog>();

    /// <summary>
    /// Cấu hình model khi tạo.
    /// </summary>
    /// <param name="builder">ModelBuilder để cấu hình.</param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<PartyTable>(entity =>
        {
            entity.ToTable("Tables", table =>
            {
                table.HasCheckConstraint("CK_Tables_Capacity_Positive", "Capacity > 0");
            });
            entity.HasIndex(x => x.TableNumber).IsUnique();
            entity.Property(x => x.TableNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Location).HasMaxLength(200);
            entity.Property(x => x.CreatedBy).HasMaxLength(450);
            entity.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("active");
            entity.HasOne(x => x.CreatedByUser).WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.NoAction);
        });

        builder.Entity<Ticket>(entity =>
        {
            entity.HasIndex(x => x.QrCode).IsUnique();
            entity.Property(x => x.QrCode).HasMaxLength(500).IsRequired();
            entity.Property(x => x.GuestName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.GuestPhone).HasMaxLength(20).IsRequired();
            entity.Property(x => x.GuestEmail).HasMaxLength(100).IsRequired();
            entity.Property(x => x.CreatedBy).HasMaxLength(450);
            entity.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(x => x.CheckInStatus).HasMaxLength(20).HasDefaultValue("pending");
            entity.Property(x => x.CheckedInBy).HasMaxLength(450);
            entity.Property(x => x.Note).HasMaxLength(500);
            entity.HasOne(x => x.Table).WithMany(x => x.Tickets).HasForeignKey(x => x.TableId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.CreatedByUser).WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(x => x.CheckedInByUser).WithMany().HasForeignKey(x => x.CheckedInBy).OnDelete(DeleteBehavior.NoAction);
        });

        builder.Entity<TableOccupancyLog>(entity =>
        {
            entity.Property(x => x.UpdatedBy).HasMaxLength(450);
            entity.Property(x => x.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(x => x.Table).WithMany(x => x.OccupancyLogs).HasForeignKey(x => x.TableId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.UpdatedByUser).WithMany().HasForeignKey(x => x.UpdatedBy).OnDelete(DeleteBehavior.NoAction);
        });
    }
}
