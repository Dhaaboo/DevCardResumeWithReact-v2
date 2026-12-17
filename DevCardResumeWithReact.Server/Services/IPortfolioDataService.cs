using DevCardResumeWithReact.Server.Models;

namespace DevCardResumeWithReact.Server.Services;

public interface IPortfolioDataService
{
    Task<ProfileDto> GetProfileAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ProjectSummary>> GetProjectsAsync(CancellationToken ct = default);
    Task<ProjectDetail?> GetProjectDetailAsync(string slug, CancellationToken ct = default);
    Task<IReadOnlyList<BlogSummary>> GetBlogPostsAsync(CancellationToken ct = default);
    Task<BlogPost?> GetBlogPostAsync(string slug, CancellationToken ct = default);
    Task<ServicesDto> GetServicesAsync(CancellationToken ct = default);
    Task<ResumeDto> GetResumeAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Testimonial>> GetTestimonialsAsync(CancellationToken ct = default);
    Task<Guid> SaveContactMessageAsync(ContactRequest request, CancellationToken ct = default);
}
