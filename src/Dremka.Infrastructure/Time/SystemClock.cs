using Dremka.Application.Abstractions;

namespace Dremka.Infrastructure.Time;

/// <summary>Pravi sat. Ovo je jedino mesto koje sme da čita sistemsko vreme.</summary>
internal sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
