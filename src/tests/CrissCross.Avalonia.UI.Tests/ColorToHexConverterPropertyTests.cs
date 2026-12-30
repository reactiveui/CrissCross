// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Input;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Converters;
#else
using CrissCross.Avalonia.UI.Converters;
#endif
using static CrissCross.Avalonia.UI.Tests.ConverterContractPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ColorToHexConverter</c>.</summary>
public sealed class ColorToHexConverterPropertyTests
{
    /// <summary>Checks the colour and brush converters against each other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Colours_PassBetweenTheirForms()
    {
        var colour = Gen.UInt.Select(Color.FromUInt32);

        colour.Sample(static value =>
        {
            var brush = new ColorToBrushConverter();
            var color = new BrushToColorConverter();
            var hex = new ColorToHexConverter();
            var text = (string)Forward(hex, value)!;
            return Every.One(
                Forward(brush, value) is SolidColorBrush made && made.Color == value,
                Back(color, value) is SolidColorBrush back && back.Color == value,
                Equals(Forward(color, new SolidColorBrush(value)), value),
                Equals(Back(brush, new SolidColorBrush(value)), value),
                Equals(Back(hex, text), value),
                Equals(Back(hex, "not a colour"), Colors.Transparent),
                Equals(Forward(hex, text), "#00000000"),
                Forward(brush, text) is null,
                Back(color, text) is null,
                Equals(Forward(color, text), Colors.Red),
                Equals(Back(brush, text), Colors.Transparent));
        });

        await Assert.That(ColorToHexConverter.Instance.Convert(null, typeof(string), null, CultureInfo.InvariantCulture)).IsEqualTo("#00000000");
    }
}
