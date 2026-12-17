namespace DevCardResumeWithReact.Server.Data.Entities;

// Persistence model. The API still returns the records in Models/, so the JSON contract does not change.
// Lists of simple values (strings, bools) are stored as JSON via EF Core primitive collections.

public static class SkillKinds
{
    public const string Technical = "Technical";
    public const string Professional = "Professional";
}

public sealed class SiteProfileEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string Photo { get; set; } = string.Empty;
    public string PhotoLarge { get; set; } = string.Empty;
    public string ResumePhoto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<SocialLinkEntity> Socials { get; set; } = new();
    public List<SkillGroupEntity> Skills { get; set; } = new();
}

public sealed class SocialLinkEntity
{
    public int Id { get; set; }
    public int SiteProfileId { get; set; }
    public int SortOrder { get; set; }
    public string Label { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public string Href { get; set; } = string.Empty;
    public SiteProfileEntity SiteProfile { get; set; } = null!;
}

public sealed class SkillGroupEntity
{
    public int Id { get; set; }
    public int SiteProfileId { get; set; }
    public int SortOrder { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Icons { get; set; } = new();
    public SiteProfileEntity SiteProfile { get; set; } = null!;
}

public sealed class TestimonialEntity
{
    public int Id { get; set; }
    public int SortOrder { get; set; }
    public string Quote { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
}

public sealed class ProjectEntity
{
    public int Id { get; set; }
    public int SortOrder { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Intro { get; set; } = string.Empty;
    public string Client { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public List<string> Categories { get; set; } = new();
    public CaseStudyEntity? CaseStudy { get; set; }
}

public sealed class CaseStudyEntity
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string ClientDescription { get; set; } = string.Empty;
    public string Challenge { get; set; } = string.Empty;
    public string Approach { get; set; } = string.Empty;
    public List<string> Requirements { get; set; } = new();
    public List<MetricEntity> Results { get; set; } = new();
    public CaseTestimonialEntity Testimonial { get; set; } = new(); // owned type
    public ProjectEntity Project { get; set; } = null!;
}

/// <summary>Owned by CaseStudyEntity (stored in the same row).</summary>
public sealed class CaseTestimonialEntity
{
    public string Quote { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
}

public sealed class MetricEntity
{
    public int Id { get; set; }
    public int CaseStudyId { get; set; }
    public int SortOrder { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public CaseStudyEntity CaseStudy { get; set; } = null!;
}

public sealed class BlogPostEntity
{
    public int Id { get; set; }
    public int SortOrder { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Excerpt { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string PublishedAgo { get; set; } = string.Empty;
    public string ReadTime { get; set; } = string.Empty;
    public int Comments { get; set; }
    public List<string> Body { get; set; } = new();
    public string? CodeLanguage { get; set; }
    public string? CodeText { get; set; }
}

public sealed class PricingPackageEntity
{
    public int Id { get; set; }
    public int SortOrder { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public sealed class PricingFeatureEntity
{
    public int Id { get; set; }
    public int SortOrder { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    /// <summary>One flag per package, in the same order as the packages.</summary>
    public List<bool> Included { get; set; } = new();
}

public sealed class ResumeProfileEntity
{
    public int Id { get; set; }
    public string Summary { get; set; } = string.Empty;
    public ResumeContactEntity Contact { get; set; } = new(); // owned type
    public List<ExperienceEntity> Experience { get; set; } = new();
    public List<ResumeProjectEntity> Projects { get; set; } = new();
    public List<ResumeSkillEntity> Skills { get; set; } = new();
    public List<EducationEntity> Education { get; set; } = new();
    public List<AwardEntity> Awards { get; set; } = new();
    public List<LanguageEntity> Languages { get; set; } = new();
    public List<InterestEntity> Interests { get; set; } = new();
}

/// <summary>Owned by ResumeProfileEntity.</summary>
public sealed class ResumeContactEntity
{
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
}

public sealed class ExperienceEntity
{
    public int Id { get; set; }
    public int ResumeProfileId { get; set; }
    public int SortOrder { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Org { get; set; } = string.Empty;
    public string Period { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Highlights { get; set; } = new();
    public ResumeProfileEntity ResumeProfile { get; set; } = null!;
}

public sealed class ResumeProjectEntity
{
    public int Id { get; set; }
    public int ResumeProfileId { get; set; }
    public int SortOrder { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Tag { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ResumeProfileEntity ResumeProfile { get; set; } = null!;
}

public sealed class ResumeSkillEntity
{
    public int Id { get; set; }
    public int ResumeProfileId { get; set; }
    public int SortOrder { get; set; }
    /// <summary><see cref="SkillKinds"/> value: Technical or Professional.</summary>
    public string Kind { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public ResumeProfileEntity ResumeProfile { get; set; } = null!;
}

public sealed class EducationEntity
{
    public int Id { get; set; }
    public int ResumeProfileId { get; set; }
    public int SortOrder { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Org { get; set; } = string.Empty;
    public string Period { get; set; } = string.Empty;
    public ResumeProfileEntity ResumeProfile { get; set; } = null!;
}

public sealed class AwardEntity
{
    public int Id { get; set; }
    public int ResumeProfileId { get; set; }
    public int SortOrder { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Org { get; set; } = string.Empty;
    public string Year { get; set; } = string.Empty;
    public ResumeProfileEntity ResumeProfile { get; set; } = null!;
}

public sealed class LanguageEntity
{
    public int Id { get; set; }
    public int ResumeProfileId { get; set; }
    public int SortOrder { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public ResumeProfileEntity ResumeProfile { get; set; } = null!;
}

public sealed class InterestEntity
{
    public int Id { get; set; }
    public int ResumeProfileId { get; set; }
    public int SortOrder { get; set; }
    public string Name { get; set; } = string.Empty;
    public ResumeProfileEntity ResumeProfile { get; set; } = null!;
}

public sealed class ContactMessageEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Service { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime ReceivedAtUtc { get; set; }
}
