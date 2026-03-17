using Xunit;
using System;
using System.IO;

namespace Homework1.Tests;

/// <summary>
/// Тесты для файла App.axaml
/// </summary>
public class AppAxamlTests
{
    private readonly string _axamlPath;
    private readonly string _axamlContent;

    public AppAxamlTests()
    {
        var solutionDir = Directory.GetParent(Environment.CurrentDirectory)?.Parent?.Parent?.Parent?.FullName;
        _axamlPath = Path.Combine(solutionDir!, "ConsoleApp1", "App.axaml");
        _axamlContent = File.ReadAllText(_axamlPath);
    }

    [Fact]
    public void AppAxaml_Exists()
    {
        // Assert
        Assert.True(File.Exists(_axamlPath));
    }

    [Fact]
    public void AppAxaml_HasApplicationElement()
    {
        // Assert
        Assert.Contains("<Application", _axamlContent);
    }

    [Fact]
    public void AppAxaml_HasXamlNamespace()
    {
        // Assert
        Assert.Contains(@"xmlns=""https://github.com/avaloniaui""", _axamlContent);
    }

    [Fact]
    public void AppAxaml_HasXClass()
    {
        // Assert
        Assert.Contains(@"x:Class=""ConsoleApp1.App""", _axamlContent);
    }

    [Fact]
    public void AppAxaml_HasFluentTheme()
    {
        // Assert
        Assert.Contains("<FluentTheme", _axamlContent);
    }

    [Fact]
    public void AppAxaml_HasRequestedThemeVariantLight()
    {
        // Assert
        Assert.Contains(@"RequestedThemeVariant=""Light""", _axamlContent);
    }
}
