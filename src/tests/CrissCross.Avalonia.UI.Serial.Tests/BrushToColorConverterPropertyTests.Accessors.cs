// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Converters;
#else
using CrissCross.Avalonia.UI.Converters;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>BrushToColorConverter</c>.</summary>
public sealed partial class BrushToColorConverterPropertyTests
{
    /// <summary>Checks a colour and a brush of it convert to the same colour.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_GivesTheColourOfAColourOrBrush() =>
        await Assert.That(static () => Gen.UInt.Sample(static raw =>
        {
            var colour = Color.FromUInt32(raw);
            var converter = BrushToColorConverter.Instance;
            var culture = System.Globalization.CultureInfo.InvariantCulture;
            return Equals(converter.Convert(colour, typeof(Color), null, culture), colour)
                && Equals(converter.Convert(new global::Avalonia.Media.Immutable.ImmutableSolidColorBrush(colour), typeof(Color), null, culture), colour);
        })).ThrowsNothing();
}
