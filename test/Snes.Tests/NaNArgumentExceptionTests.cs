// <copyright file="NaNArgumentExceptionTests.cs" organization="Maseya">
//     Copyright (c) 2026 spel werdz rite. All rights reserved. Licensed
//     under GNU Affero General Public License. See LICENSE in project
//     root for full license information, or visit
//     https://www.gnu.org/licenses/#AGPL
// </copyright>

namespace Maseya.Snes.Tests;

using System;

using Xunit;

public class NaNArgumentExceptionTests
{
    [Fact]
    public void Constructor_WithoutArguments_UsesDefaultMessage()
    {
        var exception = new NaNArgumentException();

        Assert.Null(exception.ParamName);
        Assert.NotEmpty(exception.Message);
    }

    [Fact]
    public void Constructor_WithParamName_UsesDefaultMessage()
    {
        var exception = new NaNArgumentException("value");

        Assert.Equal("value", exception.ParamName);
        Assert.NotEmpty(exception.Message);
    }

    [Fact]
    public void Constructor_WithMessageAndInnerException_PreservesArguments()
    {
        var innerException = new InvalidOperationException();
        var exception = new NaNArgumentException("message", innerException);

        Assert.Equal("message", exception.Message);
        Assert.Same(innerException, exception.InnerException);
    }

    [Fact]
    public void Constructor_WithMessageAndParamName_PreservesArguments()
    {
        var exception = new NaNArgumentException("message", "value");

        Assert.Contains("message", exception.Message);
        Assert.Equal("value", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithMessageParamNameAndInnerException_PreservesArguments()
    {
        var innerException = new InvalidOperationException();
        var exception = new NaNArgumentException(
            "message",
            "value",
            innerException);

        Assert.Contains("message", exception.Message);
        Assert.Equal("value", exception.ParamName);
        Assert.Same(innerException, exception.InnerException);
    }
}
