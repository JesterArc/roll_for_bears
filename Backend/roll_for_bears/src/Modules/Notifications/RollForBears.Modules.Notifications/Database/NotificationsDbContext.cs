using Microsoft.EntityFrameworkCore;
using RollForBears.Modules.Notifications.Models;

namespace RollForBears.Modules.Notifications.Database;

public partial class NotificationsDbContext : DbContext
{
    public NotificationsDbContext(DbContextOptions<NotificationsDbContext> options) : base(options)
    {
        
    }
    
    public virtual DbSet<Notification> Notifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Uuid).HasName("notification_pkey");

            entity.ToTable("notification", "notification");
            
            entity.Property(e => e.Uuid)
                .ValueGeneratedNever()
                .HasColumnName("notification_uuid")
                .IsRequired();
            
            entity.Property(e => e.Message)
                .HasColumnName("notification_message")
                .IsRequired();
            
            entity.Property(e => e.TargetUuid)
                .ValueGeneratedNever()
                .HasColumnName("target_uuid")
                .IsRequired();
            
            entity.Property(e => e.Type)
                .HasColumnName("notification_type")
                .IsRequired();
            
            entity.Property(e => e.OwnerUuid)
                .ValueGeneratedNever()
                .HasColumnName("owner_uuid")
                .IsRequired();
            
            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp(0) with time zone")
                .HasDefaultValueSql("now()")
                .HasSentinel(default)
                .IsRequired();
        });
        
        OnModelCreatingPartial(modelBuilder);
    }
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

}