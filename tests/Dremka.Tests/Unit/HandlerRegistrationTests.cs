using Dremka.Application;
using Dremka.Application.Abstractions;
using Dremka.Domain.Common;
using Microsoft.Extensions.DependencyInjection;

namespace Dremka.Tests.Unit;

public class HandlerRegistrationTests
{
    [Fact]
    public async Task Handler_komande_se_pronalazi_i_poziva_preko_interfejsa()
    {
        using var provider = BuildProvider();
        using var scope = provider.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<ICommandHandler<TestCommand, int>>();

        var result = await handler.Handle(new TestCommand(21), CancellationToken.None);

        Assert.Equal(42, result.Value);
    }

    [Fact]
    public async Task Handler_upita_se_pronalazi_i_poziva_preko_interfejsa()
    {
        using var provider = BuildProvider();
        using var scope = provider.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<IQueryHandler<TestQuery, string>>();

        var result = await handler.Handle(new TestQuery("Nini"), CancellationToken.None);

        Assert.Equal("Zdravo, Nini", result.Value);
    }

    private static ServiceProvider BuildProvider() =>
        new ServiceCollection()
            .AddHandlersFrom(typeof(HandlerRegistrationTests).Assembly)
            .BuildServiceProvider(validateScopes: true);

    private sealed record TestCommand(int Number);

    private sealed record TestQuery(string Name);

    private sealed class TestCommandHandler : ICommandHandler<TestCommand, int>
    {
        public Task<Result<int>> Handle(TestCommand command, CancellationToken ct) =>
            Task.FromResult(Result<int>.Success(command.Number * 2));
    }

    private sealed class TestQueryHandler : IQueryHandler<TestQuery, string>
    {
        public Task<Result<string>> Handle(TestQuery query, CancellationToken ct) =>
            Task.FromResult(Result<string>.Success($"Zdravo, {query.Name}"));
    }
}
