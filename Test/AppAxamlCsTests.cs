using Xunit;
using System;
using System.IO;

namespace Homework1.Tests;

/// <summary>
/// Тесты для файла App.axaml.cs
/// </summary>
public class AppAxamlCsTests
{
    private readonly string _csPath;
    private readonly string _csContent;

    public AppAxamlCsTests()
    {
        var solutionDir = Directory.GetParent(Environment.CurrentDirectory)?.Parent?.Parent?.Parent?.FullName;
        _csPath = Path.Combine(solutionDir!, "ConsoleApp1", "App.axaml.cs");
        _csContent = File.ReadAllText(_csPath);
    }

    [Fact]
    public void AppAxamlCs_Exists()
    {
        // Assert
        Assert.True(File.Exists(_csPath));
    }

    [Fact]
    public void AppAxamlCs_HasAppClass()
    {
        // Assert
        Assert.Contains("public partial class App", _csContent);
    }

    [Fact]
    public void AppAxamlCs_InheritsFromApplication()
    {
        // Assert
        Assert.Contains(": Application", _csContent);
    }

    [Fact]
    public void AppAxamlCs_HasInitializeMethod()
    {
        // Assert
        Assert.Contains("public override void Initialize()", _csContent);
    }

    [Fact]
    public void AppAxamlCs_HasOnFrameworkInitializationCompletedMethod()
    {
        // Assert
        Assert.Contains("public override void OnFrameworkInitializationCompleted()", _csContent);
    }

    [Fact]
    public void AppAxamlCs_UsesAvaloniaXamlLoader()
    {
        // Assert
        Assert.Contains("AvaloniaXamlLoader.Load(this)", _csContent);
    }

    [Fact]
    public void AppAxamlCs_SetsMainWindow()
    {
        // Assert
        Assert.Contains("desktop.MainWindow = new MainWindow()", _csContent);
    }

    [Fact]
    public void AppAxamlCs_HasNamespaceConsoleApp1()
    {
        // Assert
        Assert.Contains("namespace ConsoleApp1", _csContent);
    }
}
