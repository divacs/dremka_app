using Dremka.Domain.Common;

namespace Dremka.Application.Abstractions;

/// <summary>Obrađuje upit, tj. radnju koja samo čita i nikad ne menja stanje.</summary>
public interface IQueryHandler<in TQuery, TResult>
{
    Task<Result<TResult>> Handle(TQuery query, CancellationToken ct);
}
