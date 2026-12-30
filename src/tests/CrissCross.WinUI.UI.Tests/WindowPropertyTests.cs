// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;
using Grid = CrissCross.Reactive.WinUI.UI.Controls.Grid;
using Window = CrissCross.Reactive.WinUI.UI.Controls.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Grid = CrissCross.WinUI.UI.Controls.Grid;
using Window = CrissCross.WinUI.UI.Controls.Window;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="Window"/>.</summary>
public sealed partial class WindowPropertyTests
{
    /// <summary>Lengths in steps of this are a whole number of pixels at each usual display scale.</summary>
    private const int PixelStep = 4;

    /// <summary>The narrowest generated width. It is above each generated smallest width.</summary>
    private const int NarrowestWidth = 600;

    /// <summary>The widest generated width.</summary>
    private const int WidestWidth = 800;

    /// <summary>The lowest generated height. It is above each generated smallest height.</summary>
    private const int LowestHeight = 400;

    /// <summary>The highest generated height.</summary>
    private const int HighestHeight = 600;

    /// <summary>The narrowest generated smallest width.</summary>
    private const int NarrowestMinimumWidth = 200;

    /// <summary>The widest generated smallest width.</summary>
    private const int WidestMinimumWidth = 500;

    /// <summary>The lowest generated smallest height.</summary>
    private const int LowestMinimumHeight = 100;

    /// <summary>The highest generated smallest height.</summary>
    private const int HighestMinimumHeight = 300;

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => SubjectWindows.Replace(OpenedWindows.Track(new Window())),
                SettingCheck.Of<Window, Brush?>(
                    nameof(Window.Background),
                    GeneratedColors.Brush.Null(),
                    static (owner, value) => owner.Background = value,
                    static owner => owner.Background),
                SettingCheck.Of<Window, UIElement?>(
                    nameof(Window.Content),
                    Gen.Const(static () => (UIElement)new Grid()).Null(),
                    static (owner, value) => owner.Content = value,
                    static owner => owner.Content),
                SettingCheck.Of<Window, string>(
                    nameof(Window.Name),
                    Gen.String.Where(static text => !string.IsNullOrWhiteSpace(text)),
                    static (owner, value) => owner.Name = value,
                    static owner => owner.Name),
                SettingCheck.Of<Window, double>(nameof(Window.Width), Lengths(NarrowestWidth, WidestWidth), static (owner, value) => owner.Width = value, static owner => owner.Width),
                SettingCheck.Of<Window, double>(nameof(Window.Height), Lengths(LowestHeight, HighestHeight), static (owner, value) => owner.Height = value, static owner => owner.Height),
                SettingCheck.Of<Window, double>(
                    nameof(Window.MinWidth),
                    Lengths(NarrowestMinimumWidth, WidestMinimumWidth),
                    static (owner, value) => owner.MinWidth = value,
                    static owner => owner.MinWidth),
                SettingCheck.Of<Window, double>(
                    nameof(Window.MinHeight),
                    Lengths(LowestMinimumHeight, HighestMinimumHeight),
                    static (owner, value) => owner.MinHeight = value,
                    static owner => owner.MinHeight)) > 0)).IsTrue();

    /// <summary>Generates lengths that a window takes exactly. A window limits sizes to what the screen and it allow.</summary>
    /// <param name="shortest">The shortest length, a multiple of the step.</param>
    /// <param name="longest">The longest length, a multiple of the step.</param>
    /// <returns>The lengths.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static Gen<double> Lengths(int shortest, int longest) =>
        ValidValues.Between(shortest / PixelStep, longest / PixelStep).Select(static steps => (double)steps * PixelStep);
}
