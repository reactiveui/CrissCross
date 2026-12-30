// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using Color = Windows.UI.Color;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Converters;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using Color = Windows.UI.Color;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI.Converters;
using Color = System.Windows.Media.Color;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Media;
using CrissCross.WPF.UI.Converters;
using Color = System.Windows.Media.Color;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks colors and hexadecimal text convert both ways.</summary>
#if CRISSCROSS_WINUI
public sealed partial class ColorToHexConverterPropertyTests
#else
public sealed class ColorToHexConverterPropertyTests
#endif
{
    /// <summary>The length of <c>#AARRGGBB</c>.</summary>
    private const int ArgbTextLength = 9;

    /// <summary>The digits of a short RGB color.</summary>
    private const int ShortRgbDigits = 3;

    /// <summary>The digits of a short ARGB color.</summary>
    private const int ShortArgbDigits = 4;

    /// <summary>The digits of an RGB color.</summary>
    private const int RgbDigits = 6;

    /// <summary>The digits of an ARGB color.</summary>
    private const int ArgbDigits = 8;

    /// <summary>The longest generated text.</summary>
    private const int LongestText = 12;

    /// <summary>Verifies only the digit counts of a color are accepted, whatever else is typed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToArgbText_AcceptsOnlyTheDigitCountsOfAColor()
    {
        Gen.Select(Gen.String[Gen.Char["0123456789abcdefABCDEF#g -"], 0, LongestText], Gen.Bool, Drawn.Of).Sample(static (text, allowAlpha) =>
        {
            var count = 0;
            foreach (var character in text)
            {
                count += Uri.IsHexDigit(character) ? 1 : 0;
            }

            var valid = count is ShortRgbDigits or RgbDigits || (allowAlpha && count is ShortArgbDigits or ArgbDigits);
            var argb = ColorToHexConverter.ToArgbText(text, allowAlpha);
            return valid ? argb is { Length: ArgbTextLength } && argb[0] == '#' : argb is null;
        });

        await Task.CompletedTask;
    }
}
