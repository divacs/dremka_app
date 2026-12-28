using Dremka.Application.Common;

namespace Dremka.Infrastructure.Time;

/// <summary>Pravi sat. Ovo je jedino mesto koje sme da čita sistemsko vreme.</summary>
internal sealed class SystemClock : IClock
{
    /// <summary>Trenutno sistemsko vreme u UTC-u.</summary>
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
