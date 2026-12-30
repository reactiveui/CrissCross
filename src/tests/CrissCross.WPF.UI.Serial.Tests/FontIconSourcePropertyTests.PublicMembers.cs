// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Public member properties of <c>FontIconSource</c>.</summary>
public sealed partial class FontIconSourcePropertyTests
{
    /// <summary>The created icon takes the glyph and foreground of its source.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateIconElement_CarriesTheForeground()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.String[Gen.Char['a', 'z'], 1, 3], PickerContract.Colours, Drawn.Of).Sample(
                static (glyph, colour) =>
                {
                    SolidColorBrush brush = new(colour);
                    FontIconSource source = new() { Glyph = glyph };
                    source.SetValue(FontIconSource.ForegroundProperty, brush);
                    return ReferenceEquals(source.Foreground, brush)
                        && source.CreateIconElement() is FontIcon icon
                        && icon.Glyph == glyph
                        && ReferenceEquals(icon.Foreground, brush);
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }
}
