namespace MRCheck.Core.Collectors.Vss;

public sealed record VssArtifactSpec(string Label, string RelativePath, VssArtifactMode Mode);
