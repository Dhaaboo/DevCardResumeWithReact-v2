namespace DevCardResumeWithReact.Server.Models;

public sealed record PricingPackage(string Name, string Price, string Description);

/// <summary>A feature row. <c>Included</c> lines up with the packages list by index.</summary>
public sealed record PricingFeature(string Name, string Description, IReadOnlyList<bool> Included);

public sealed record ServicesDto(
    IReadOnlyList<PricingPackage> Packages,
    IReadOnlyList<PricingFeature> Features);
