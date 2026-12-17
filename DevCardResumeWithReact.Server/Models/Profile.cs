namespace DevCardResumeWithReact.Server.Models;

public sealed record SocialLink(string Label, string Icon, string Href);

public sealed record SkillItem(string Title, IReadOnlyList<string> Icons, string Description);

public sealed record ProfileDto(
    string Name,
    string Title,
    string Bio,
    string Photo,
    string PhotoLarge,
    string ResumePhoto,
    string Email,
    IReadOnlyList<SocialLink> Socials,
    IReadOnlyList<SkillItem> Skills);
