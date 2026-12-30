// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI.Storage;
#endif
using Size = Avalonia.Size;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="AvaloniaValueConverters"/>.</summary>
public sealed class AvaloniaValueConvertersPropertyTests
{
    /// <summary>The largest number of a sample.</summary>
    private const int Largest = 100_000;

    /// <summary>The parts of a whole that a sample counts in.</summary>
    private const double Quarters = 4D;

    /// <summary>The options with the converters.</summary>
    private static readonly JsonSerializerOptions Options = new();

    /// <summary>Initializes static members of the <see cref="AvaloniaValueConvertersPropertyTests"/> class.</summary>
    static AvaloniaValueConvertersPropertyTests() => AvaloniaValueConverters.AddTo(Options.Converters);

    /// <summary>Checks every converted value comes back equal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Values_RoundTrip()
    {
        var number = Gen.Int[0, Largest].Select(static value => value / Quarters);
        var numbers = Gen.Select(number, number, number, number, Drawn.Of);

        await Assert.That(() => numbers.Sample(static drawn =>
        {
            var (first, second, third, fourth) = drawn;
            return Holds(new Point(first, second))
            && Holds(new Size(first, second))
            && Holds(new Rect(first, second, third, fourth))
            && Holds(new Thickness(first, second, third, fourth))
            && Holds(new PixelPoint((int)first, (int)second))
            && Holds(new PixelSize((int)first, (int)second))
            && Holds(new GridLength(first, GridUnitType.Star))
            && Holds(new GridLength(second, GridUnitType.Pixel));
        })).ThrowsNothing();
    }

    /// <summary>Writes a value and reads it back.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when it came back equal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Holds<T>(T value) =>
        EqualityComparer<T>.Default.Equals(value, JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value, Options), Options));
}
