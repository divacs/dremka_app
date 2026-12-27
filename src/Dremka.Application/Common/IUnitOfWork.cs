namespace Dremka.Application.Common;

/// <summary>Čuva sve izmene jedne radnje odjednom. Poziva ga servis, a ne repository.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct);
}
