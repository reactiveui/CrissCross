// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json;
using CsCheck;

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
using Rect = System.Windows.Rect;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Storage;
using Rect = System.Windows.Rect;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the shared converters over many values.</summary>
public sealed class LayoutValueConvertersPropertyTests
{
    /// <summary>The largest generated number.</summary>
    private const int Largest = 10_000;

    /// <summary>The settings with the converters.</summary>
    private static readonly JsonSerializerOptions Options = new();

    /// <summary>Initializes static members of the <see cref="LayoutValueConvertersPropertyTests"/> class.</summary>
    static LayoutValueConvertersPropertyTests() => LayoutValueConverters.AddTo(Options.Converters);

    /// <summary>Verifies every rectangle is read back as it was written.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddTo_KeepsEveryRectangle()
    {
        var number = Gen.Int[0, Largest];

        await Assert.That(() => Gen.Select(number, number, number, number, Drawn.Of).Sample(static (x, y, width, height) =>
        {
            Rect rect = new(x, y, width, height);
            return JsonSerializer.Deserialize<Rect>(JsonSerializer.Serialize(rect, Options), Options).Equals(rect);
        })).ThrowsNothing();
    }
}
