namespace DevCardResumeWithReact.Server.Models;

/// <summary>Card-level project data used by listings.</summary>
public sealed record ProjectSummary(
    string Slug,
    string Title,
    string Intro,
    string Client,
    string Image,
    IReadOnlyList<string> Categories,
    string Website);

public sealed record Metric(string Name, string Value, string Unit, string Description);

public sealed record CaseStudy(
    string Summary,
    string ClientDescription,
    IReadOnlyList<string> Requirements,
    string Challenge,
    string Approach,
    IReadOnlyList<Metric> Results,
    Testimonial Testimonial);

/// <summary>Full project data used by the project details page.</summary>
public sealed record ProjectDetail(
    string Slug,
    string Title,
    string Intro,
    string Client,
    string Image,
    IReadOnlyList<string> Categories,
    string Website,
    CaseStudy CaseStudy);
