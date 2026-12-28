namespace Dremka.Application.Common;

/// <summary>Čuva sve izmene jedne radnje odjednom. Poziva ga servis, a ne repository.</summary>
public interface IUnitOfWork
{
    /// <summary>Čuva izmene i vraća broj izmenjenih redova.</summary>
    Task<int> SaveChangesAsync(CancellationToken ct);
}
