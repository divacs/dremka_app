namespace Dremka.Application.Abstractions;

/// <summary>Jedini izvor trenutnog vremena, da testovi mogu da ga pomeraju.</summary>
public interface IClock
{
    /// <summary>Trenutno vreme u UTC-u.</summary>
    DateTimeOffset UtcNow { get; }
}
