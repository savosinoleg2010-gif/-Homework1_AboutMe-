using Xunit;
using System;
using System.IO;

namespace Homework1.Tests;

/// <summary>
/// Тесты для файла MainWindow.axaml
/// </summary>
public class MainWindowAxamlTests
{
    private readonly string _axamlPath;
    private readonly string _axamlContent;

    public MainWindowAxamlTests()
    {
        var solutionDir = Directory.GetParent(Environment.CurrentDirectory)?.Parent?.Parent?.Parent?.FullName;
        _axamlPath = Path.Combine(solutionDir!, "ConsoleApp1", "MainWindow.axaml");
        _axamlContent = File.ReadAllText(_axamlPath);
    }

    [Fact]
    public void MainWindowAxaml_Exists()
    {
        // Assert
        Assert.True(File.Exists(_axamlPath));
    }

    [Fact]
    public void MainWindowAxaml_HasCorrectTitle()
    {
        // Assert
        Assert.Contains(@"Title=""Портфолио: [Савосин Олег]""", _axamlContent);
    }

    [Fact]
    public void MainWindowAxaml_HasCorrectWidth()
    {
        // Assert
        Assert.Contains(@"Width=""300""", _axamlContent);
    }

    [Fact]
    public void MainWindowAxaml_HasCorrectHeight()
    {
        // Assert
        Assert.Contains(@"Height=""450""", _axamlContent);
    }

    [Fact]
    public void MainWindowAxaml_CanResizeIsFalse()
    {
        // Assert
        Assert.Contains(@"CanResize=""False""", _axamlContent);
    }

    [Fact]
    public void MainWindowAxaml_UsesStackPanel()
    {
        // Assert
        Assert.Contains("<StackPanel", _axamlContent);
    }

    [Fact]
    public void MainWindowAxaml_HasSecretTextBlockWithIsVisibleFalse()
    {
        // Assert
        Assert.Contains(@"IsVisible=""False""", _axamlContent);
    }

    [Fact]
    public void MainWindowAxaml_HasTextWrappingWrap()
    {
        // Assert
        Assert.Contains(@"TextWrapping=""Wrap""", _axamlContent);
    }

    [Fact]
    public void MainWindowAxaml_HasShowSecretButton()
    {
        // Assert
        Assert.Contains(@"Content=""Показать секрет""", _axamlContent);
    }

    [Fact]
    public void MainWindowAxaml_HasExitButton()
    {
        // Assert
        Assert.Contains(@"Content=""Выход""", _axamlContent);
    }

    [Fact]
    public void MainWindowAxaml_HasSecretTextBlockWithName()
    {
        // Assert
        Assert.Contains(@"x:Name=""SecretTextBlock""", _axamlContent);
    }
}
