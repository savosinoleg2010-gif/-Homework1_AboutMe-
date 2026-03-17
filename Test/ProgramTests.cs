using Xunit;
using ConsoleApp1;

namespace Homework1.Tests;

/// <summary>
/// Тесты для файла Program.cs
/// </summary>
public class ProgramTests
{
    [Fact]
    public void BuildAvaloniaApp_ReturnsAppBuilder()
    {
        // Arrange & Act
        var appBuilder = Program.BuildAvaloniaApp();

        // Assert
        Assert.NotNull(appBuilder);
    }

    [Fact]
    public void Main_MethodExists_AndIsStatic()
    {
        // Arrange
        var methodInfo = typeof(Program).GetMethod("Main");

        // Assert
        Assert.NotNull(methodInfo);
        Assert.True(methodInfo.IsStatic);
    }
}
