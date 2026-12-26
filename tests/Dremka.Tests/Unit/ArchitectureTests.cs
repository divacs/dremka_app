using System.Xml.Linq;

namespace Dremka.Tests.Unit;

/// <summary>Čuva pravilo da zavisnosti idu samo ka unutra (docs/odluke/001-arhitektura.md).</summary>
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
