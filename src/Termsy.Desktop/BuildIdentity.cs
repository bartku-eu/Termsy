using System.Reflection;

namespace Termsy.Desktop;

/// <summary>Separate display version/phase and nine-digit Build ID from assembly informational metadata.</summary>
public sealed record BuildIdentity(string Version, string Build)
{
    public static BuildIdentity FromAssembly(Assembly assembly)
    {
        var value = assembly.GetCustomAttributes(typeof(AssemblyInformationalVersionAttribute), false)
            .Cast<AssemblyInformationalVersionAttribute>()
            .FirstOrDefault()?.InformationalVersion ?? "";
        return Parse(value);
    }

    public static BuildIdentity Parse(string? informationalVersion)
    {
        var text = (informationalVersion ?? "").Trim();
        if (text.Length == 0) return new("", "");
        var split = text.LastIndexOf(" Build ", StringComparison.Ordinal);
        if (split < 0) return new(text, "");
        var version = text[..split].Trim();
        var build = text[(split + " Build ".Length)..].Trim();
        if (version.StartsWith("Version ", StringComparison.OrdinalIgnoreCase)) version = version["Version ".Length..].Trim();
        return new(version, build);
    }
}
