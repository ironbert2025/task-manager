using System.Reflection;

namespace TaskManager.Web;

public static class AppVersion
{
    // The .NET SDK appends the commit after the plus sign: 1.0.0+abc123...
    public static string Commit { get; } =
        typeof(AppVersion).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion.Split('+').Last() ?? "local";

    public static string Short => Commit.Length > 7 ? Commit[..7] : Commit;
}
