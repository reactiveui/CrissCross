// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Storage;
using CrissCross.ControlRules;

namespace CrissCross.Avalonia.UI.Benchmarks;

/// <summary>Measures the shared control rules, the number entry and snackbar queue rules, the JSON settings store and icon creation.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("SharedRuleBenchmark")]
public class SharedRuleBenchmark
{
    /// <summary>A number outside its limits.</summary>
    private const double Entered = 12.345D;

    /// <summary>The greatest number allowed.</summary>
    private const double Greatest = 10D;

    /// <summary>The decimal places kept.</summary>
    private const int Places = 2;

    /// <summary>The rating stepped from.</summary>
    private const double Stars = 2D;

    /// <summary>The number of stars.</summary>
    private const int StarCount = 5;

    /// <summary>The red part of the colour.</summary>
    private const double Red = 0.2D;

    /// <summary>The green part of the colour.</summary>
    private const double Green = 0.4D;

    /// <summary>The blue part of the colour.</summary>
    private const double Blue = 0.6D;

    /// <summary>The settings saved and read.</summary>
    private static readonly Dictionary<string, object?> Settings = new(StringComparer.OrdinalIgnoreCase) { ["Name"] = "Operator", ["Enabled"] = true };

    /// <summary>The snackbars waiting to be shown.</summary>
    private readonly Queue<string> _waiting = new();

    /// <summary>The folder of the settings store.</summary>
    private string _folder = string.Empty;

    /// <summary>The settings store.</summary>
    private JsonFileStore _store = null!;

    /// <summary>The icon source element.</summary>
    private IconSourceElement _icon = null!;

    /// <summary>Creates the store, saves the settings once and creates the icon source.</summary>
    [GlobalSetup]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Setup()
    {
        _folder = Directory.CreateTempSubdirectory("crisscross-benchmark").FullName;
        _store = new(_folder);
        _store.SetData("page", Settings);
        _icon = new() { IconSource = new PlainIconSource() };
    }

    /// <summary>Removes the settings folder.</summary>
    [GlobalCleanup]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Cleanup() => Directory.Delete(_folder, true);

    /// <summary>Types a digit and a separator into a number.</summary>
    /// <returns>The length of the text.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int NumberEntryKeys() => NumberEntry.AppendSeparator(NumberEntry.AppendDigit("12", "3"), ".").Length;

    /// <summary>Queues a snackbar and takes it again.</summary>
    /// <returns>The snackbar taken.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string? SnackbarQueueTakeNext()
    {
        _waiting.Enqueue("saved");
        return SnackbarQueue.TakeNext(null, _waiting);
    }

    /// <summary>Decides the state of a text box.</summary>
    /// <returns>The length of the masked text.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int TextBoxState() =>
        TextBoxRules.ShowsPlaceholder(true, 0) && TextBoxRules.RevealClearButton(true, true, 1) == true
            ? TextBoxRules.Mask("password").Length
            : 0;

    /// <summary>Limits and rounds a number and steps a rating.</summary>
    /// <returns>The sum of the results.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double NumberRules() =>
        (NumberLimits.Limit(Entered, 0D, Greatest) ?? 0D) + NumberLimits.Round(Entered, Places) + RatingScale.Step(Stars, 1, StarCount, true);

    /// <summary>Reads a BBCode link and alignment.</summary>
    /// <returns>Whether the link is allowed.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool BbCodeRules() =>
        BbCodeTags.Alignment("center", null) != default
        && BbCodeTags.TryCreateAllowedUri(BbCodeTags.LinkAddress("url", "https://example.com"), out _);

    /// <summary>Converts a colour to the other colour models.</summary>
    /// <returns>The hue.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double ColourConversions() => ColorConversions.RgbToHsv(Red, Green, Blue).Hue + ColorConversions.RgbToHsl(Red, Green, Blue).Hue;

    /// <summary>Saves the settings.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SaveSettings() => _store.SetData("page", Settings);

    /// <summary>Reads the settings.</summary>
    /// <returns>The number of settings.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int ReadSettings() => _store.GetData("page").Count;

    /// <summary>Creates an icon from an icon source element.</summary>
    /// <returns>The icon.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object? CreateIcon() => IconElement.Coerce(_icon, _icon);

    /// <summary>An icon source that creates a plain icon.</summary>
    private sealed class PlainIconSource : IconSource
    {
        /// <inheritdoc/>
        public override IIconElement CreateIconElement() => new IconElement { Foreground = Foreground };
    }
}
