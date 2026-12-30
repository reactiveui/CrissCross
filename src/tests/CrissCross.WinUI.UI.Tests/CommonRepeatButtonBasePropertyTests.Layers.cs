// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Markup;
using NativeTemplate = Microsoft.UI.Xaml.Controls.ControlTemplate;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.CommonRepeatButtonBase;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.CommonRepeatButtonBase;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the layers and the focus outline of <c>CommonRepeatButtonBase</c>.</summary>
public sealed partial class CommonRepeatButtonBasePropertyTests
{
    /// <summary>A template that has only the outline part.</summary>
    private const string OutlineTemplate =
        """
        <ControlTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                         xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                         TargetType="Button">
          <Border x:Name="PART_UserHintBorder" Width="40" Height="20" />
        </ControlTemplate>
        """;

    /// <summary>Every layer setting is read back through the contract and its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius1AndCornerRadius2AndFocusBorderThicknessAndFocusBrushAndGlareBrushAndMinorBorderBrush1AndMinorBorderThickness1_AreKept() =>
        await Assert.That(await LayeredChecks.KeepsTheSettings(
            static () => new RepeatProbe(),
            new(
                Subject.CornerRadius1Property,
                Subject.CornerRadius2Property,
                Subject.FocusBorderThicknessProperty,
                Subject.FocusBrushProperty,
                Subject.GlareBrushProperty,
                Subject.MinorBorderBrush1Property,
                Subject.MinorBorderThickness1Property))).IsTrue();

    /// <summary>The template part draws the outline while the button has the focus, and nothing without it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplateAndOnGotFocusAndOnLostFocus_DrawTheOutlineOfTheFocus() =>
        await Assert.That(await LayeredChecks.FollowsTheFocus(
            static () => new RepeatProbe { Template = (NativeTemplate)XamlReader.Load(OutlineTemplate) },
            false)).IsEqualTo(string.Empty);

    /// <summary>A style name that no resource has gives no style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ControlStyle_OfAnUnknownName_IsNothing() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            UiValues.Text,
            static (_, name) => RepeatProbe.StyleNamed($"missing-{name}") is null)).IsTrue();

    /// <summary>Reaches the protected members.</summary>
    private sealed class RepeatProbe : Subject
    {
        /// <summary>Finds a style as the constructor does.</summary>
        /// <param name="name">The name of the style.</param>
        /// <returns>The style, or null.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal static Microsoft.UI.Xaml.Style? StyleNamed(string name) => ControlStyle(name);
    }
}
