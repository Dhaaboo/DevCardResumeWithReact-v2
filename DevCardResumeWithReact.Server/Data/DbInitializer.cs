using DevCardResumeWithReact.Server.Data.Entities;
using DevCardResumeWithReact.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace DevCardResumeWithReact.Server.Data;

public static class DbInitializer
{
    /// <summary>
    /// Inserts the original portfolio content. Runs only when the content tables are empty,
    /// so it is safe to call on every startup. All inserts happen in one transaction.
    /// </summary>
    public static async Task SeedAsync(AppDbContext db, CancellationToken ct = default)
    {
        if (await db.SiteProfiles.AnyAsync(ct)
            || await db.Projects.AnyAsync(ct)
            || await db.BlogPosts.AnyAsync(ct))
        {
            return;
        }

        var profile = SeedData.BuildProfile();
        var testimonials = SeedData.BuildTestimonials();
        var projects = SeedData.BuildProjects(SeedData.BuildCaseStudy());
        var blogPosts = SeedData.BuildBlogPosts();
        var services = SeedData.BuildServices();
        var resume = SeedData.BuildResume();

        await using var tx = await db.Database.BeginTransactionAsync(ct);

        db.SiteProfiles.Add(new SiteProfileEntity
        {
            Name = profile.Name,
            Title = profile.Title,
            Bio = profile.Bio,
            Photo = profile.Photo,
            PhotoLarge = profile.PhotoLarge,
            ResumePhoto = profile.ResumePhoto,
            Email = profile.Email,
            Socials = profile.Socials.Select((s, i) => new SocialLinkEntity
            {
                Label = s.Label, Icon = s.Icon, Href = s.Href, SortOrder = i
            }).ToList(),
            Skills = profile.Skills.Select((s, i) => new SkillGroupEntity
            {
                Title = s.Title, Icons = s.Icons.ToList(), Description = s.Description, SortOrder = i
            }).ToList(),
        });

        db.Testimonials.AddRange(testimonials.Select((t, i) => new TestimonialEntity
        {
            Quote = t.Quote, Name = t.Name, Role = t.Role, Image = t.Image, SortOrder = i
        }));

        db.Projects.AddRange(projects.Select((p, i) => new ProjectEntity
        {
            Slug = p.Slug,
            Title = p.Title,
            Intro = p.Intro,
            Client = p.Client,
            Image = p.Image,
            Website = p.Website,
            Categories = p.Categories.ToList(),
            SortOrder = i,
            CaseStudy = ToCaseStudyEntity(p.CaseStudy),
        }));

        db.BlogPosts.AddRange(blogPosts.Select((b, i) => new BlogPostEntity
        {
            Slug = b.Slug,
            Title = b.Title,
            Excerpt = b.Excerpt,
            Image = b.Image,
            PublishedAgo = b.PublishedAgo,
            ReadTime = b.ReadTime,
            Comments = b.Comments,
            Body = b.Body.ToList(),
            CodeLanguage = b.Code?.Language,
            CodeText = b.Code?.Text,
            SortOrder = i,
        }));

        db.PricingPackages.AddRange(services.Packages.Select((p, i) => new PricingPackageEntity
        {
            Name = p.Name, Price = p.Price, Description = p.Description, SortOrder = i
        }));

        db.PricingFeatures.AddRange(services.Features.Select((f, i) => new PricingFeatureEntity
        {
            Name = f.Name, Description = f.Description, Included = f.Included.ToList(), SortOrder = i
        }));

        db.ResumeProfiles.Add(ToResumeEntity(resume));

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
    }

    private static CaseStudyEntity ToCaseStudyEntity(CaseStudy cs) => new()
    {
        Summary = cs.Summary,
        ClientDescription = cs.ClientDescription,
        Requirements = cs.Requirements.ToList(),
        Challenge = cs.Challenge,
        Approach = cs.Approach,
        Results = cs.Results.Select((m, i) => new MetricEntity
        {
            Name = m.Name, Value = m.Value, Unit = m.Unit, Description = m.Description, SortOrder = i
        }).ToList(),
        Testimonial = new CaseTestimonialEntity
        {
            Quote = cs.Testimonial.Quote,
            Name = cs.Testimonial.Name,
            Role = cs.Testimonial.Role,
            Image = cs.Testimonial.Image,
        },
    };

    private static ResumeProfileEntity ToResumeEntity(ResumeDto r) => new()
    {
        Summary = r.Summary,
        Contact = new ResumeContactEntity
        {
            Phone = r.Contact.Phone,
            Email = r.Contact.Email,
            Website = r.Contact.Website,
            Location = r.Contact.Location,
        },
        Experience = r.Experience.Select((x, i) => new ExperienceEntity
        {
            Title = x.Title, Org = x.Org, Period = x.Period, Description = x.Description,
            Highlights = x.Highlights.ToList(), SortOrder = i
        }).ToList(),
        Projects = r.Projects.Select((x, i) => new ResumeProjectEntity
        {
            Title = x.Title, Tag = x.Tag, Description = x.Description, SortOrder = i
        }).ToList(),
        Skills = r.Skills.Technical
            .Select((n, i) => new ResumeSkillEntity { Kind = SkillKinds.Technical, Name = n, SortOrder = i })
            .Concat(r.Skills.Professional
                .Select((n, i) => new ResumeSkillEntity { Kind = SkillKinds.Professional, Name = n, SortOrder = i }))
            .ToList(),
        Education = r.Education.Select((x, i) => new EducationEntity
        {
            Title = x.Title, Org = x.Org, Period = x.Period, SortOrder = i
        }).ToList(),
        Awards = r.Awards.Select((x, i) => new AwardEntity
        {
            Title = x.Title, Org = x.Org, Year = x.Year, SortOrder = i
        }).ToList(),
        Languages = r.Languages.Select((x, i) => new LanguageEntity
        {
            Name = x.Name, Level = x.Level, SortOrder = i
        }).ToList(),
        Interests = r.Interests.Select((n, i) => new InterestEntity { Name = n, SortOrder = i }).ToList(),
    };
}
