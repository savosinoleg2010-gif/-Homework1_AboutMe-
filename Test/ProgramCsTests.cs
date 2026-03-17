using Xunit;
using System;
using System.IO;

namespace Homework1.Tests;

/// <summary>
/// Тесты для файла Program.cs
/// </summary>
public class ProgramCsTests
{
    private readonly string _csPath;
    private readonly string _csContent;

    public ProgramCsTests()
    {
        var solutionDir = Directory.GetParent(Environment.CurrentDirectory)?.Parent?.Parent?.Parent?.FullName;
        _csPath = Path.Combine(solutionDir!, "ConsoleApp1", "Program.cs");
        _csContent = File.ReadAllText(_csPath);
    }

    [Fact]
    public void ProgramCs_Exists()
    {
        // Assert
        Assert.True(File.Exists(_csPath));
    }

    [Fact]
    public void ProgramCs_HasProgramClass()
    {
        // Assert
        Assert.Contains("class Program", _csContent);
    }

    [Fact]
    public void ProgramCs_HasMainMethod()
    {
        // Assert
        Assert.Contains("public static void Main", _csContent);
    }

    [Fact]
    public void ProgramCs_HasSTAThreadAttribute()
    {
        // Assert
        Assert.Contains("[STAThread]", _csContent);
    }

    [Fact]
    public void ProgramCs_HasBuildAvaloniaAppMethod()
    {
        // Assert
        Assert.Contains("BuildAvaloniaApp", _csContent);
    }

    [Fact]
    public void ProgramCs_UsesAppBuilder()
    {
        // Assert
        Assert.Contains("AppBuilder.Configure<App>", _csContent);
    }

    [Fact]
    public void ProgramCs_UsesPlatformDetect()
    {
        // Assert
        Assert.Contains("UsePlatformDetect", _csContent);
    }

    [Fact]
    public void ProgramCs_HasNamespaceConsoleApp1()
    {
        // Assert
        Assert.Contains("namespace ConsoleApp1", _csContent);
    }
}
