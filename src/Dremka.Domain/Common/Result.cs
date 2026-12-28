using System.Diagnostics.CodeAnalysis;

namespace Dremka.Domain.Common;

/// <summary>Ishod poslovne radnje koja ne vraća vrednost: uspeh ili očekivana greška.</summary>
public sealed class Result
{
    private Result(bool isSuccess, Error? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    /// <summary>Da li je radnja uspela.</summary>
    // Atribut govori kompajleru da Error nije null kad radnja nije uspela.
    [MemberNotNullWhen(false, nameof(Error))]
    public bool IsSuccess { get; }

    /// <summary>Razlog neuspeha; <c>null</c> kad je radnja uspela.</summary>
    public Error? Error { get; }

    /// <summary>Pravi uspešan ishod.</summary>
    public static Result Success() => new(true, null);

    /// <summary>Pravi neuspešan ishod; greška je obavezna.</summary>
    public static Result Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new Result(false, error);
    }
}

/// <summary>Ishod poslovne radnje: ili vrednost ili očekivana greška, nikad oba.</summary>
public sealed class Result<T>
{
    private Result(bool isSuccess, T? value, Error? error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    /// <summary>Da li je radnja uspela. Proverava se pre čitanja <see cref="Value"/>.</summary>
    // Atributi govore kompajleru šta sme da bude null posle provere IsSuccess.
    [MemberNotNullWhen(true, nameof(Value))]
    [MemberNotNullWhen(false, nameof(Error))]
    public bool IsSuccess { get; }

    /// <summary>Rezultat radnje; podrazumevana vrednost tipa kad radnja nije uspela.</summary>
    public T? Value { get; }

    /// <summary>Razlog neuspeha; <c>null</c> kad je radnja uspela.</summary>
    public Error? Error { get; }

    /// <summary>Pravi uspešan ishod; vrednost ne sme da bude <c>null</c>.</summary>
    public static Result<T> Success(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new Result<T>(true, value, null);
    }

    /// <summary>Pravi neuspešan ishod; greška je obavezna.</summary>
    public static Result<T> Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new Result<T>(false, default, error);
    }
}
