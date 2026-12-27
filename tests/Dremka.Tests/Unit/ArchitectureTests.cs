using System.Xml.Linq;

namespace Dremka.Tests.Unit;

/// <summary>Čuva pravila arhitekture (docs/odluke/002-opcija-a-servisi-i-repository.md).</summary>
public class ArchitectureTests
{
    [Theory]
    [InlineData("Dremka.Domain", new string[0])]
    [InlineData("Dremka.Application", new[] { "Dremka.Domain" })]
    [InlineData("Dremka.Infrastructure", new[] { "Dremka.Application" })]
    [InlineData("Dremka.Api", new[] { "Dremka.Application", "Dremka.Infrastructure" })]
    public void Projekat_ima_samo_dozvoljene_reference(string project, string[] allowed)
    {
        var references = ReadIncludes(project, "ProjectReference")
            .Select(path => Path.GetFileNameWithoutExtension(path.Replace('\\', '/')))
            .Order();

        Assert.Equal(allowed, references);
    }

    [Fact]
    public void Domain_nema_nijedan_NuGet_paket()
    {
        Assert.Empty(ReadIncludes("Dremka.Domain", "PackageReference"));
    }

    [Fact]
    public void Application_nema_handlere_ni_genericki_repository()
    {
        var forbidden = typeof(Dremka.Application.DependencyInjection).Assembly.GetTypes()
            .Where(type => IsHandler(type) || IsGenericRepository(type))
            .Select(type => type.FullName);

        Assert.Empty(forbidden);
    }

    // Generički tip u refleksiji ima sufiks sa brojem parametara, npr. IRepository`1.
    private static bool IsHandler(Type type) =>
        type.Name.Split('`')[0].EndsWith("Handler", StringComparison.Ordinal);

    private static bool IsGenericRepository(Type type) =>
        type.IsGenericTypeDefinition && type.Name.Split('`')[0].EndsWith("Repository", StringComparison.Ordinal);

    // Čita se .csproj, jer kompajler izbacuje nekorišćene reference iz gotovog .dll fajla.
    private static IEnumerable<string> ReadIncludes(string project, string element)
    {
        var path = Path.Combine(FindRepositoryRoot(), "src", project, $"{project}.csproj");
        return XDocument.Load(path).Descendants(element).Select(e => e.Attribute("Include")!.Value);
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Dremka.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName
            ?? throw new InvalidOperationException("Koren repozitorijuma (Dremka.slnx) nije pronađen.");
    }
}
