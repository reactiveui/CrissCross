// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json;
using Avalonia;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="AvaloniaValueConverters"/>.</summary>
public sealed class AvaloniaValueConvertersTests
{
    /// <summary>The second coordinate of the test point.</summary>
    private const double Second = 2D;

    /// <summary>The options with the converters.</summary>
    private static readonly JsonSerializerOptions Options = new();

    /// <summary>Initializes static members of the <see cref="AvaloniaValueConvertersTests"/> class.</summary>
    static AvaloniaValueConvertersTests() => AvaloniaValueConverters.AddTo(Options.Converters);

    /// <summary>Checks a point is written with its two coordinates.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddTo_WritesAPointByName()
    {
        using var document = JsonDocument.Parse(JsonSerializer.Serialize(new Point(1, Second), Options));

        await Assert.That(document.RootElement.GetProperty(nameof(Point.X)).GetDouble()).IsEqualTo(1D);
        await Assert.That(document.RootElement.GetProperty(nameof(Point.Y)).GetDouble()).IsEqualTo(Second);
    }
}
