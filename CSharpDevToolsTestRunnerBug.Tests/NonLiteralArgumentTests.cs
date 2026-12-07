using System;
using System.Linq;
using Xunit;

namespace CSharpDevToolsTestRunnerBug.Tests;

public class NonLiteralArgumentTests
{
    #region Enum members

    [Theory]
    [InlineData(OperationKind.Create)]
    [InlineData(OperationKind.Move)]
    [InlineData(OperationKind.Delete)]
    public void EnumArguments_Passes(OperationKind operation)
    {
        // Arrange:
        var expectedIsDefined = true;

        // Act:
        var actualIsDefined = Enum.IsDefined(typeof(OperationKind), operation);

        // Assert:
        Assert.Equal(expectedIsDefined, actualIsDefined);
    }

    #endregion

    #region Named constants

    [Theory]
    [InlineData(ExampleResponseCodes.Ok)]
    [InlineData(ExampleResponseCodes.Unavailable)]
    public void ConstArguments_Passes(int statusCode)
    {
        // Arrange:
        var expectedIsValidCode = true;

        // Act:
        var actualIsValidCode = statusCode is >= 100 and <= 599;

        // Assert:
        Assert.Equal(expectedIsValidCode, actualIsValidCode);
    }

    #endregion

    #region Enum and constant pairs

    // Mirrors a status/code theory using only locally defined types.
    [Theory]
    [InlineData(ResultStatus.Success, ExampleResponseCodes.Ok)]
    [InlineData(ResultStatus.InvalidInput, ExampleResponseCodes.BadRequest)]
    [InlineData(ResultStatus.Unauthorized, ExampleResponseCodes.Unauthorized)]
    [InlineData(ResultStatus.Unavailable, ExampleResponseCodes.Unavailable)]
    public void EnumAndConstArguments_Passes(ResultStatus status, int statusCode)
    {
        // Arrange:
        var expectedStatusCode = statusCode;

        // Act:
        var actualStatusCode = status switch
        {
            ResultStatus.Success => 200,
            ResultStatus.InvalidInput => 400,
            ResultStatus.Unauthorized => 401,
            ResultStatus.Unavailable => 503,
            _ => 0,
        };

        // Assert:
        Assert.Equal(expectedStatusCode, actualStatusCode);
    }

    #endregion

    #region Type expressions

    [Theory]
    [InlineData(typeof(ExampleEntity))]
    [InlineData(typeof(OtherExampleEntity))]
    public void TypeArguments_Passes(Type entityType)
    {
        // Arrange:
        var expectedEntityType = entityType;

        // Act:
        var instance = Activator.CreateInstance(entityType);
        var actualEntityType = instance!.GetType();

        // Assert:
        Assert.Equal(expectedEntityType, actualEntityType);
    }

    #endregion

    #region Arrays alongside scalar arguments

    [Theory]
    [InlineData(1, false, new int[] { })]
    [InlineData(2, false, new[] { 1, 2 })]
    [InlineData(3, false, new int[] { })]
    [InlineData(3, true, new[] { 1, 2 })]
    [InlineData(1, true, new[] { 2 })]
    public void ArrayArguments_Passes(int entityId, bool isManager, int[] values)
    {
        // Arrange:
        var expectedHasValidArguments = true;

        // Act:
        var actualHasValidArguments = (isManager || entityId > 0)
            && values is not null
            && values.All(value => value > 0);

        // Assert:
        Assert.Equal(expectedHasValidArguments, actualHasValidArguments);
    }

    #endregion
}

public enum OperationKind
{
    Create,
    Move,
    Delete,
}

public enum ResultStatus
{
    Success,
    InvalidInput,
    Unauthorized,
    Unavailable,
}

public static class ExampleResponseCodes
{
    public const int Ok = 200;
    public const int BadRequest = 400;
    public const int Unauthorized = 401;
    public const int Unavailable = 503;
}

public sealed class ExampleEntity
{
}

public sealed class OtherExampleEntity
{
}
