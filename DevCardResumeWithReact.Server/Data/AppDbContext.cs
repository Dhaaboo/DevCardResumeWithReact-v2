using DevCardResumeWithReact.Server.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevCardResumeWithReact.Server.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<SiteProfileEntity> SiteProfiles => Set<SiteProfileEntity>();
    public DbSet<SocialLinkEntity> SocialLinks => Set<SocialLinkEntity>();
    public DbSet<SkillGroupEntity> SkillGroups => Set<SkillGroupEntity>();
    public DbSet<TestimonialEntity> Testimonials => Set<TestimonialEntity>();
    public DbSet<ProjectEntity> Projects => Set<ProjectEntity>();
    public DbSet<CaseStudyEntity> CaseStudies => Set<CaseStudyEntity>();
    public DbSet<MetricEntity> CaseMetrics => Set<MetricEntity>();
    public DbSet<BlogPostEntity> BlogPosts => Set<BlogPostEntity>();
    public DbSet<PricingPackageEntity> PricingPackages => Set<PricingPackageEntity>();
    public DbSet<PricingFeatureEntity> PricingFeatures => Set<PricingFeatureEntity>();
    public DbSet<ResumeProfileEntity> ResumeProfiles => Set<ResumeProfileEntity>();
    public DbSet<ExperienceEntity> ResumeExperienceEntries => Set<ExperienceEntity>();
    public DbSet<ResumeProjectEntity> ResumeProjectEntries => Set<ResumeProjectEntity>();
    public DbSet<ResumeSkillEntity> ResumeSkillEntries => Set<ResumeSkillEntity>();
    public DbSet<EducationEntity> ResumeEducationEntries => Set<EducationEntity>();
    public DbSet<AwardEntity> ResumeAwardEntries => Set<AwardEntity>();
    public DbSet<LanguageEntity> ResumeLanguageEntries => Set<LanguageEntity>();
    public DbSet<InterestEntity> ResumeInterestEntries => Set<InterestEntity>();
    public DbSet<ContactMessageEntity> ContactMessages => Set<ContactMessageEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProjectEntity>(e =>
        {
            e.Property(p => p.Slug).HasMaxLength(100);
            e.HasIndex(p => p.Slug).IsUnique();
            e.HasOne(p => p.CaseStudy)
                .WithOne(c => c.Project)
                .HasForeignKey<CaseStudyEntity>(c => c.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CaseStudyEntity>(e =>
        {
            e.OwnsOne(c => c.Testimonial);
            e.HasMany(c => c.Results)
                .WithOne(m => m.CaseStudy)
                .HasForeignKey(m => m.CaseStudyId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BlogPostEntity>(e =>
        {
            e.Property(b => b.Slug).HasMaxLength(100);
            e.HasIndex(b => b.Slug).IsUnique();
        });

        modelBuilder.Entity<ResumeProfileEntity>(e => e.OwnsOne(r => r.Contact));

        modelBuilder.Entity<ContactMessageEntity>(e => e.ToTable("ContactMessages"));
    }
}
