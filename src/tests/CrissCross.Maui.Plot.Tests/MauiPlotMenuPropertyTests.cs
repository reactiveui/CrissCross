// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="MauiPlotMenu"/>.</summary>
public sealed partial class MauiPlotMenuPropertyTests
{
    /// <summary>The largest number of pieces joined into a typed name.</summary>
    private const int NameParts = 4;

    /// <summary>The number of typed names checked.</summary>
    private const int NameIterations = 10_000;

    /// <summary>The length of a serial or printer port name, such as COM1.</summary>
    private const int PortNameLength = 4;

    /// <summary>Checks the file name keeps the typed name and gets the chosen extension.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetFileName_UsesTheChosenExtension()
    {
        var name = Gen.OneOf(null, string.Empty, "  ", "chart", DottedName, "old.png", "old.JPG");

        Gen.Select(name, Gen.OneOf(".png", ".svg"), Drawn.Of).Sample(static (typed, extension) =>
        {
            var file = MauiPlotMenu.GetFileName(typed, "Plot", extension);
            return file.EndsWith(extension, StringComparison.Ordinal) && Path.GetFileName(file) == file && file.Length > extension.Length;
        });

        await Assert.That(MauiPlotMenu.GetFileName(DottedName, "Plot", ".png")).IsEqualTo($"{DottedName}.png");
    }

    /// <summary>Checks the offered name of a picture is dated by the Gregorian calendar in every culture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task GetDefaultFileName_IsDatedTheSameInEveryCulture() =>
        await Assert.That(MauiPlotMenu.GetDefaultFileName(new(2026, 3, 9, 14, 5, 7, TimeSpan.Zero))).IsEqualTo("Plot_20260309_140507");

    /// <summary>Checks a typed name is refused exactly when Windows could not use it as the name of a file in the folder.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetFileNameError_RefusesWhatWindowsCannotSave()
    {
        var reserved = Gen.OneOf("CON", "PRN", "AUX", "NUL", "COM0", "COM1", "COM9", "COM\u00B9", "LPT0", "LPT5", "LPT\u00B3", "CONIN$", "CONOUT$");
        var cased = Gen.Select(reserved, Gen.Bool, static (name, isLower) => isLower ? name.ToLowerInvariant() : name);
        var part = Gen.OneOf(
            cased,
            Gen.OneOf("chart", "CONSOLE", "COM10", "LPT", "a", "\u00E9", ".", " ", ".png", "-", "_", "$"),
            Gen.OneOf("<", ">", ":", "\"", "/", "\\", "|", "?", "*", "\0", "\t", "\u001F"));

        part.Array[0, NameParts].Select(string.Concat).Sample(
            static name => MauiPlotMenu.GetFileNameError(name) is not null == (!string.IsNullOrWhiteSpace(name) && (HasForbiddenCharacter(name) || IsDeviceName(name))),
            iter: NameIterations);

        await Task.CompletedTask;
    }

    /// <summary>Finds a character that Windows does not allow in a file name, in the plainest way.</summary>
    /// <param name="name">The typed name.</param>
    /// <returns>Whether the name holds such a character.</returns>
    private static bool HasForbiddenCharacter(string name)
    {
        foreach (var character in name)
        {
            if (character < ' ' || "<>:\"/\\|?*".Contains(character, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Finds a name that Windows reserves for a device, from the text before the first dot.</summary>
    /// <param name="name">The typed name.</param>
    /// <returns>Whether the name is a device name.</returns>
    private static bool IsDeviceName(string name)
    {
        var stem = name.Split('.')[0].TrimEnd(' ').ToUpperInvariant();
        if (stem is "CON" or "PRN" or "AUX" or "NUL" or "CONIN$" or "CONOUT$")
        {
            return true;
        }

        return stem.Length == PortNameLength && stem[..^1] is "COM" or "LPT" && "0123456789\u00B9\u00B2\u00B3".Contains(stem[^1], StringComparison.Ordinal);
    }
}
