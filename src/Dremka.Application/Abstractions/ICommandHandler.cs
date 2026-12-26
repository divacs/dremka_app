using Dremka.Domain.Common;

namespace Dremka.Application.Abstractions;

/// <summary>Obrađuje komandu, tj. radnju koja menja stanje.</summary>
public interface ICommandHandler<in TCommand, TResult>
{
    Task<Result<TResult>> Handle(TCommand command, CancellationToken ct);
}
