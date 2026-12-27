using Dremka.Domain.Common;

namespace Dremka.Tests.Unit;

public class ResultTests
{
    [Fact]
    public void Uspeh_sadrzi_vrednost_i_nema_gresku()
    {
        var result = Result<int>.Success(42);

        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Neuspeh_sadrzi_gresku_sa_sifrom()
    {
        var error = new Error("TEST.Failure", "Probna greška");

        var result = Result<string>.Failure(error);

        Assert.False(result.IsSuccess);
        Assert.Equal(error, result.Error);
        Assert.Null(result.Value);
    }

    [Fact]
    public void Uspeh_bez_vrednosti_nije_dozvoljen()
    {
        Assert.Throws<ArgumentNullException>(() => Result<string>.Success(null!));
    }

    [Fact]
    public void Uspeh_bez_povratne_vrednosti_nema_gresku()
    {
        var result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Neuspeh_bez_povratne_vrednosti_sadrzi_gresku_sa_sifrom()
    {
        var error = new Error("TEST.Failure", "Probna greška");

        var result = Result.Failure(error);

        Assert.False(result.IsSuccess);
        Assert.Equal(error, result.Error);
    }

    [Fact]
    public void Neuspeh_bez_greske_nije_dozvoljen()
    {
        Assert.Throws<ArgumentNullException>(() => Result.Failure(null!));
    }
}
