// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using RichTextBox = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
using TextBlock = CrissCross.Reactive.Avalonia.UI.Controls.TextBlock;
#else
using CrissCross.Avalonia.UI.Controls;
using RichTextBox = CrissCross.Avalonia.UI.Controls.RichTextBox;
using TextBlock = CrissCross.Avalonia.UI.Controls.TextBlock;
#endif
using Border = Avalonia.Controls.Border;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the enum rule tests share.</summary>
internal static class EnumRulePropertyFixtures
{
    /// <summary>The number of samples of the properties which show a window.</summary>
    internal const int Samples = 30;

    /// <summary>Gets each enum's highest value and its names in the order of their numbers.</summary>
    /// <returns>The rows.</returns>
    internal static Drawn<Enum, string>[] Numbered() =>
    [
        new(ClockIdentifier.Clock24Hour, "Clock12Hour Clock24Hour"),
        new(DisabledState.Checked, "Ignore UnChecked Checked"),
        new(ElementPlacement.Right, "Left Right"),
        new(FontTypography.Display, "Caption Body BodyStrong Subtitle Title TitleLarge Display"),
        new(
            Icons.TenSolid,
            "None Tick Cross StopSign Bin Hand ThumbsDown ZeroCircle OneCircle TwoCircle ThreeCircle FourCircle FiveCircle SixCircle SevenCircle EightCircle "
            + "NineCircle TenCircle ZeroSolid OneSolid TwoSolid ThreeSolid FourSolid FiveSolid SixSolid SevenSolid EightSolid NineSolid TenSolid"),
        new(InfoBarSeverity.Error, "Informational Success Warning Error"),
        new(ListViewViewState.GridView, "Default GridView"),
        new(TextColor.Disabled, "Primary Secondary Tertiary Disabled"),
    ];

    /// <summary>Compares an enum's names with their numbers in order.</summary>
    /// <param name="last">The value with the highest number.</param>
    /// <param name="names">The names in the order of their numbers, from nought.</param>
    /// <returns><see langword="true"/> when they match.</returns>
    internal static bool IsNumbered(Enum last, string names)
    {
        var expected = names.Split(' ');
        var type = last.GetType();
        for (var number = 0; number < expected.Length; number++)
        {
            if (Enum.GetName(type, number) != expected[number])
            {
                return false;
            }
        }

        return Enum.GetValuesAsUnderlyingType(type).Length == expected.Length && last.ToString() == expected[^1];
    }

    /// <summary>Shows a control and reads the colours its template paints.</summary>
    /// <param name="control">The control.</param>
    /// <returns>The colours of its borders and of itself.</returns>
    internal static string Painted(global::Avalonia.Controls.Primitives.TemplatedControl control)
    {
        using ControlHost host = new(control);
        var colours = new System.Text.StringBuilder($"{(control.Background as ISolidColorBrush)?.Color};");
        foreach (var visual in global::Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(control))
        {
            if (visual is Border { Background: ISolidColorBrush brush })
            {
                _ = colours.Append(brush.Color).Append(';');
            }
        }

        return colours.ToString();
    }
}
