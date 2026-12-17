namespace DevCardResumeWithReact.Server.Models;

public sealed record ResumeContact(string Phone, string Email, string Website, string Location);

public sealed record ExperienceItem(
    string Title,
    string Org,
    string Period,
    string Description,
    IReadOnlyList<string> Highlights);

public sealed record ResumeProject(string Title, string Tag, string Description);

public sealed record ResumeSkills(IReadOnlyList<string> Technical, IReadOnlyList<string> Professional);

public sealed record EducationItem(string Title, string Org, string Period);

public sealed record AwardItem(string Title, string Org, string Year);

public sealed record LanguageItem(string Name, string Level);

public sealed record ResumeDto(
    string Summary,
    ResumeContact Contact,
    IReadOnlyList<ExperienceItem> Experience,
    IReadOnlyList<ResumeProject> Projects,
    ResumeSkills Skills,
    IReadOnlyList<EducationItem> Education,
    IReadOnlyList<AwardItem> Awards,
    IReadOnlyList<LanguageItem> Languages,
    IReadOnlyList<string> Interests);
