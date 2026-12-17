namespace DevCardResumeWithReact.Server.Models;

public sealed record CodeSample(string Language, string Text);

/// <summary>Listing view of a blog post (no body).</summary>
public sealed record BlogSummary(
    string Slug,
    string Title,
    string Excerpt,
    string Image,
    string PublishedAgo,
    string ReadTime,
    int Comments);

/// <summary>Full blog post used by the article page.</summary>
public sealed record BlogPost(
    string Slug,
    string Title,
    string Excerpt,
    string Image,
    string PublishedAgo,
    string ReadTime,
    int Comments,
    IReadOnlyList<string> Body,
    CodeSample? Code);
