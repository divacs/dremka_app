namespace Dremka.Domain.Common;

/// <summary>Očekivana poslovna greška. Šifra sadrži oznaku pravila, npr. <c>BE03.Overlap</c>.</summary>
public sealed record Error(string Code, string Message);
