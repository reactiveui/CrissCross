// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using Windows.UI.Text;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Generates the values the property tests write to WinUI objects.</summary>
internal static class UiValues
{
    /// <summary>The largest generated number.</summary>
    internal const int Largest = 100;

    /// <summary>The largest generated count.</summary>
    internal const int LargestCount = 20;

    /// <summary>The longest generated text.</summary>
    internal const int LongestText = 8;

    /// <summary>The first year of generated dates.</summary>
    internal const int FirstYear = 2000;

    /// <summary>The last year of generated dates.</summary>
    internal const int LastYear = 2100;

    /// <summary>Either Boolean value.</summary>
    internal static readonly Gen<bool> Flag = Gen.Bool;

    /// <summary>A positive size or measure.</summary>
    internal static readonly Gen<double> Number = Gen.Int[1, Largest].Select(static value => (double)value);

    /// <summary>A small positive count.</summary>
    internal static readonly Gen<int> Count = Gen.Int[1, LargestCount];

    /// <summary>A short text.</summary>
    internal static readonly Gen<string> Text = Gen.String[Gen.Char.AlphaNumeric, 1, LongestText];

    /// <summary>A boxed short text, for properties that take any object.</summary>
    internal static readonly Gen<object> Content = Text.Select(static value => (object)value);

    /// <summary>A uniform thickness.</summary>
    internal static readonly Gen<Thickness> Margin = Gen.Int[0, LargestCount].Select(static value => new Thickness(value));

    /// <summary>A uniform corner radius.</summary>
    internal static readonly Gen<CornerRadius> Corners = Gen.Int[0, LargestCount].Select(static value => new CornerRadius(value));

    /// <summary>Any color.</summary>
    internal static readonly Gen<Color> AnyColor = Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Byte, Color.FromArgb);

    /// <summary>A new brush of one of several colors. A WinUI brush belongs to the thread that made it.</summary>
    internal static readonly Gen<Brush> Paint = Gen.OneOf(Microsoft.UI.Colors.Red, Microsoft.UI.Colors.Blue, Microsoft.UI.Colors.Green)
        .Select(static color => (Brush)new SolidColorBrush(color));

    /// <summary>A new element.</summary>
    internal static readonly Gen<UIElement> Element = Gen.Const(static () => (UIElement)new TextBlock());

    /// <summary>A new framework element.</summary>
    internal static readonly Gen<FrameworkElement> Block = Gen.Const(static () => (FrameworkElement)new TextBlock());

    /// <summary>A new command.</summary>
    internal static readonly Gen<ICommand> Command = ValidValues.Command;

    /// <summary>One of several font families.</summary>
    internal static readonly Gen<FontFamily> Family = Gen.OneOf("Arial", "Consolas").Select(static name => new FontFamily(name));

    /// <summary>One of several font weights.</summary>
    internal static readonly Gen<FontWeight> Weight = Gen.OneOf(FontWeights.Normal, FontWeights.Bold, FontWeights.Light);

    /// <summary>A recent date.</summary>
    internal static readonly Gen<DateTime> Date = Gen.DateTime[
        new(FirstYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified),
        new(LastYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified)];

    /// <summary>A time of day.</summary>
    internal static readonly Gen<TimeSpan> Time = Gen.Int[0, Largest].Select(static value => TimeSpan.FromMinutes(value));
}
