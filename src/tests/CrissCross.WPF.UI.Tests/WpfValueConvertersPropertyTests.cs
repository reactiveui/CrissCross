// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
using CrissCross.Reactive.WPF.UI.Extensions;
using CrissCross.Reactive.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.BBCode;
using CrissCross.WPF.UI.Extensions;
using CrissCross.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the rules of <c>WpfValueConverters</c>.</summary>
public sealed class WpfValueConvertersPropertyTests
{
    /// <summary>The options that hold the converters.</summary>
    private static readonly JsonSerializerOptions Options = WpfValueConvertersTests.Options();

    /// <summary>A thickness and a point written to JSON are read back unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddTo_RoundTripsValues() =>
        await Assert.That(static () => Gen.Select(Gen.Int, Gen.Int, Gen.Int, Gen.Int, Drawn.Of).Sample(static (a, b, c, d) =>
        {
            var thickness = new Thickness(a, b, c, d);
            var point = new Point(a, b);
            return JsonSerializer.Deserialize<Thickness>(JsonSerializer.Serialize(thickness, Options), Options) == thickness
                && JsonSerializer.Deserialize<Point>(JsonSerializer.Serialize(point, Options), Options) == point;
        })).ThrowsNothing();

    /// <summary>A weight, stretch or style that was never written reads as normal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddTo_ReadsAnEmptyEntryAsNormal()
    {
        await Assert.That(JsonSerializer.Deserialize<FontWeight>("{}", Options)).IsEqualTo(FontWeights.Normal);
        await Assert.That(JsonSerializer.Deserialize<FontStretch>("{}", Options)).IsEqualTo(FontStretches.Normal);
        await Assert.That(JsonSerializer.Deserialize<FontStyle>("{}", Options)).IsEqualTo(FontStyles.Normal);
    }
}
