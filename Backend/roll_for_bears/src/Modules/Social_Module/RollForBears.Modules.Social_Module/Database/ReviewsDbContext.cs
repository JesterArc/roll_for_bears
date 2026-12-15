using Microsoft.EntityFrameworkCore;
using RollForBears.Modules.Social_Module.Models;

namespace RollForBears.Modules.Social_Module.Database;

public partial class ReviewsDbContext : DbContext
{
    public ReviewsDbContext(DbContextOptions<ReviewsDbContext> options) : base(options) { }
    
    public virtual DbSet<Review> Reviews { get; set; }
    public virtual DbSet<PlayerReview> PlayerReviews { get; set; }
    public virtual DbSet<SessionReview> SessionReviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.ReviewUuid).HasName("review_pkey");
            
            entity.UseTptMappingStrategy()
                .ToTable("review", "social_module");

            entity.ToTable(t =>
                t.HasCheckConstraint(
                    "star_score_valid", "star_score >= 1::numeric AND star_score <= 5::numeric " +
                                        "AND mod(star_score::numeric, 0.5) = 0::numeric"));
            
            entity.Property(e => e.ReviewUuid)
                .ValueGeneratedNever()
                .HasColumnName("review_uuid")
                .IsRequired();
            
            entity.Property(e => e.ReviewerUuid)
                .HasColumnName("reviewer_uuid")
                .IsRequired();
            
            entity.Property(e => e.StarScore)
                .HasColumnName("star_score")
                .HasColumnType("numeric(2, 1)")
                .IsRequired();
            
            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp(0) with time zone")
                .IsRequired();
            
            entity.Property(e => e.LastUpdatedAt)
                .HasColumnName("last_updated_at")
                .HasColumnType("timestamp(0) with time zone")
                .IsRequired();
        });

        modelBuilder.Entity<PlayerReview>(entity =>
        {
            // entity.HasKey(e => e.ReviewUuid).HasName("review_player_pkey");

            entity.ToTable("review_player", "social_module");

            entity.Property(e => e.RevieweeUuid)
                .HasColumnName("reviewee_uuid")
                .IsRequired();

            entity.Property(e => e.ReviewText)
                .HasMaxLength(500)
                .HasColumnName("review_text")
                .IsRequired();
            
            entity.Property(e => e.Title)
                .HasMaxLength(30)
                .HasColumnName("title")
                .IsRequired();
        });

        modelBuilder.Entity<SessionReview>(entity =>
        {
            // entity.HasKey(e => e.ReviewUuid).HasName("review_session_pkey");

            entity.ToTable("review_session", "social_module");

            entity.Property(e => e.GameUuid)
                .HasColumnName("game_uuid")
                .IsRequired();

            entity.Property(e => e.ReviewText)
                .HasMaxLength(500)
                .HasColumnName("review_text")
                .IsRequired();

            entity.Property(e => e.Title)
                .HasMaxLength(30)
                .HasColumnName("title")
                .IsRequired();
        });
        
        OnModelCreatingPartial(modelBuilder);
    }
    
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}