using DevCardResumeWithReact.Server.Data;
using DevCardResumeWithReact.Server.Data.Entities;
using DevCardResumeWithReact.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace DevCardResumeWithReact.Server.Services;

/// <summary>
/// Reads portfolio content from SQL Server and maps it to the API records in Models/.
/// Read queries use AsNoTracking. Results are ordered by SortOrder, matching the original seed order.
/// </summary>
public sealed class PortfolioDataService(AppDbContext db) : IPortfolioDataService
{
    public async Task<ProfileDto> GetProfileAsync(CancellationToken ct = default)
    {
        var p = await db.SiteProfiles
            .AsNoTracking()
            .Include(x => x.Socials)
            .Include(x => x.Skills)
            .OrderBy(x => x.Id)
            .FirstOrDefaultAsync(ct)
            ?? throw new InvalidOperationException("Site profile is missing. Run the database seeder.");

        return new ProfileDto(
            p.Name, p.Title, p.Bio, p.Photo, p.PhotoLarge, p.ResumePhoto, p.Email,
            p.Socials.OrderBy(s => s.SortOrder)
                .Select(s => new SocialLink(s.Label, s.Icon, s.Href)).ToList(),
            p.Skills.OrderBy(s => s.SortOrder)
                .Select(s => new SkillItem(s.Title, s.Icons, s.Description)).ToList());
    }

    public async Task<IReadOnlyList<ProjectSummary>> GetProjectsAsync(CancellationToken ct = default)
    {
        var rows = await db.Projects
            .AsNoTracking()
            .OrderBy(p => p.SortOrder)
            .ToListAsync(ct);

        return rows.Select(ToSummary).ToList();
    }

    public async Task<ProjectDetail?> GetProjectDetailAsync(string slug, CancellationToken ct = default)
    {
        var p = await db.Projects
            .AsNoTracking()
            .Include(x => x.CaseStudy)
                .ThenInclude(c => c!.Results)
            .FirstOrDefaultAsync(x => x.Slug == slug, ct);

        return p is null || p.CaseStudy is null ? null : ToDetail(p, p.CaseStudy);
    }

    public async Task<IReadOnlyList<BlogSummary>> GetBlogPostsAsync(CancellationToken ct = default)
    {
        var rows = await db.BlogPosts
            .AsNoTracking()
            .OrderBy(b => b.SortOrder)
            .ToListAsync(ct);

        return rows.Select(b => new BlogSummary(
            b.Slug, b.Title, b.Excerpt, b.Image, b.PublishedAgo, b.ReadTime, b.Comments)).ToList();
    }

    public async Task<BlogPost?> GetBlogPostAsync(string slug, CancellationToken ct = default)
    {
        var b = await db.BlogPosts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Slug == slug, ct);

        if (b is null) return null;

        var code = b.CodeLanguage is null || b.CodeText is null
            ? null
            : new CodeSample(b.CodeLanguage, b.CodeText);

        return new BlogPost(b.Slug, b.Title, b.Excerpt, b.Image, b.PublishedAgo, b.ReadTime,
            b.Comments, b.Body, code);
    }

    public async Task<ServicesDto> GetServicesAsync(CancellationToken ct = default)
    {
        var packages = await db.PricingPackages.AsNoTracking()
            .OrderBy(x => x.SortOrder).ToListAsync(ct);
        var features = await db.PricingFeatures.AsNoTracking()
            .OrderBy(x => x.SortOrder).ToListAsync(ct);

        return new ServicesDto(
            packages.Select(x => new PricingPackage(x.Name, x.Price, x.Description)).ToList(),
            features.Select(x => new PricingFeature(x.Name, x.Description, x.Included)).ToList());
    }

    public async Task<ResumeDto> GetResumeAsync(CancellationToken ct = default)
    {
        var r = await db.ResumeProfiles
            .AsNoTracking()
            .Include(x => x.Experience)
            .Include(x => x.Projects)
            .Include(x => x.Skills)
            .Include(x => x.Education)
            .Include(x => x.Awards)
            .Include(x => x.Languages)
            .Include(x => x.Interests)
            .OrderBy(x => x.Id)
            .FirstOrDefaultAsync(ct)
            ?? throw new InvalidOperationException("Resume is missing. Run the database seeder.");

        return new ResumeDto(
            r.Summary,
            new ResumeContact(r.Contact.Phone, r.Contact.Email, r.Contact.Website, r.Contact.Location),
            r.Experience.OrderBy(x => x.SortOrder)
                .Select(x => new ExperienceItem(x.Title, x.Org, x.Period, x.Description, x.Highlights))
                .ToList(),
            r.Projects.OrderBy(x => x.SortOrder)
                .Select(x => new ResumeProject(x.Title, x.Tag, x.Description)).ToList(),
            new ResumeSkills(
                Technical: r.Skills.Where(s => s.Kind == SkillKinds.Technical)
                    .OrderBy(s => s.SortOrder).Select(s => s.Name).ToList(),
                Professional: r.Skills.Where(s => s.Kind == SkillKinds.Professional)
                    .OrderBy(s => s.SortOrder).Select(s => s.Name).ToList()),
            r.Education.OrderBy(x => x.SortOrder)
                .Select(x => new EducationItem(x.Title, x.Org, x.Period)).ToList(),
            r.Awards.OrderBy(x => x.SortOrder)
                .Select(x => new AwardItem(x.Title, x.Org, x.Year)).ToList(),
            r.Languages.OrderBy(x => x.SortOrder)
                .Select(x => new LanguageItem(x.Name, x.Level)).ToList(),
            r.Interests.OrderBy(x => x.SortOrder).Select(x => x.Name).ToList());
    }

    public async Task<IReadOnlyList<Testimonial>> GetTestimonialsAsync(CancellationToken ct = default)
    {
        var rows = await db.Testimonials
            .AsNoTracking()
            .OrderBy(x => x.SortOrder)
            .ToListAsync(ct);

        return rows.Select(t => new Testimonial(t.Quote, t.Name, t.Role, t.Image)).ToList();
    }

    public async Task<Guid> SaveContactMessageAsync(ContactRequest request, CancellationToken ct = default)
    {
        var message = new ContactMessageEntity
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            Service = string.IsNullOrWhiteSpace(request.Service) ? null : request.Service.Trim(),
            Message = request.Message.Trim(),
            ReceivedAtUtc = DateTime.UtcNow,
        };

        db.ContactMessages.Add(message);
        await db.SaveChangesAsync(ct);
        return message.Id;
    }

    // ---------- Entity -> DTO mapping ----------

    private static ProjectSummary ToSummary(ProjectEntity p) => new(
        p.Slug, p.Title, p.Intro, p.Client, p.Image, p.Categories, p.Website);

    private static ProjectDetail ToDetail(ProjectEntity p, CaseStudyEntity c) => new(
        p.Slug, p.Title, p.Intro, p.Client, p.Image, p.Categories, p.Website,
        new CaseStudy(
            c.Summary,
            c.ClientDescription,
            c.Requirements,
            c.Challenge,
            c.Approach,
            c.Results.OrderBy(m => m.SortOrder)
                .Select(m => new Metric(m.Name, m.Value, m.Unit, m.Description)).ToList(),
            new Testimonial(c.Testimonial.Quote, c.Testimonial.Name, c.Testimonial.Role, c.Testimonial.Image)));
}
