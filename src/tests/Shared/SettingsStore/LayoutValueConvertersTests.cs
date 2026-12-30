// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json;
using System.Text.Json.Serialization;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Storage;
using Windows.Foundation;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Storage;
using Windows.Foundation;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Storage;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Storage;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the converters of the positions and sizes that WPF and WinUI have in common.</summary>
public sealed class LayoutValueConvertersTests
{
    /// <summary>The settings with the converters, which also write the infinities of an empty size.</summary>
    private static readonly JsonSerializerOptions Options = new() { NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals };

    /// <summary>Initializes static members of the <see cref="LayoutValueConvertersTests"/> class.</summary>
    static LayoutValueConvertersTests() => LayoutValueConverters.AddTo(Options.Converters);

    /// <summary>Verifies a point is written as its two numbers and read back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddTo_KeepsAPoint()
    {
        Point point = new(1, 1);

        var written = JsonSerializer.Serialize(point, Options);

        await Assert.That(written).IsEqualTo("{\"X\":1,\"Y\":1}");
        await Assert.That(JsonSerializer.Deserialize<Point>(written, Options)).IsEqualTo(point);
    }

    /// <summary>Verifies the empty size, which no constructor makes, is read back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddTo_KeepsTheEmptySize()
    {
        var written = JsonSerializer.Serialize(Size.Empty, Options);

        await Assert.That(JsonSerializer.Deserialize<Size>(written, Options)).IsEqualTo(Size.Empty);
    }
}
