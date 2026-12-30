// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using NativeWindow = Microsoft.UI.Xaml.Window;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.FluentNavigationWindow;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.FluentNavigationWindow;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the frame and the chrome of <c>FluentNavigationWindow</c>.</summary>
public sealed partial class FluentNavigationWindowPropertyTests
{
    /// <summary>The smallest minimum size that is asked for.</summary>
    private const int SmallestMinimum = 100;

    /// <summary>The largest minimum size that is asked for.</summary>
    private const int LargestMinimum = 300;

    /// <summary>The largest size that is asked for, which fits the desktop of the test machine.</summary>
    private const int LargestSize = 700;

    /// <summary>Sizes are kept to within the rounding to physical pixels.</summary>
    private const double PixelRounding = 1D;

    /// <summary>The size and the smallest size are read back, to within a pixel for the size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WidthAndHeightAndMinWidthAndMinHeight_AreKept() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Subject(),
            Gen.Select(
                Gen.Int[SmallestMinimum, LargestMinimum],
                Gen.Int[SmallestMinimum, LargestMinimum],
                Gen.Int[LargestMinimum, LargestSize],
                Gen.Int[LargestMinimum, LargestSize],
                static (minWidth, minHeight, width, height) => new SizeAndMinimum(minWidth, minHeight, width, height)),
            static (window, size) =>
            {
                window.MinWidth = size.MinWidth;
                window.MinHeight = size.MinHeight;
                window.Width = size.Width;
                window.Height = size.Height;
                return DoubleComparison.AreClose(window.MinWidth, size.MinWidth)
                    && DoubleComparison.AreClose(window.MinHeight, size.MinHeight)
                    && Math.Abs(window.Width - size.Width) <= PixelRounding
                    && Math.Abs(window.Height - size.Height) <= PixelRounding;
            })).IsTrue();

    /// <summary>A name with text is kept, and a blank one is refused and leaves the old name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Name_KeepsTextAndRefusesBlanks() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Subject(),
            Gen.OneOf(Gen.String[Gen.Char[" \tab"], 0, UiValues.LongestText], UiValues.Text),
            static (window, name) =>
            {
                var before = window.Name;
                try
                {
                    window.Name = name;
                }
                catch (ArgumentException)
                {
                    return string.IsNullOrWhiteSpace(name) && window.Name == before && before.Length > 0;
                }

                return !string.IsNullOrWhiteSpace(name) && window.Name == name;
            })).IsTrue();

    /// <summary>The title of the window is also the title of the chrome.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_IsShownByTheChrome() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Subject(),
            UiValues.Text,
            static (window, title) =>
            {
                window.Title = title;
                return window.Title == title && window.Chrome.Title == title;
            })).IsTrue();

    /// <summary>The background and the content are those of the chrome, which stays the same object.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChromeAndBackgroundAndContent_AreThoseOfTheChrome() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Subject(),
            UiValues.Text,
            static (window, text) =>
            {
                var chrome = window.Chrome;
                var brush = new SolidColorBrush(Microsoft.UI.Colors.Teal);
                var content = new Microsoft.UI.Xaml.Controls.TextBlock { Text = text };
                window.Background = brush;
                window.Content = content;
                return ReferenceEquals(window.Chrome, chrome)
                    && ReferenceEquals(window.Background, brush)
                    && ReferenceEquals(window.Chrome.Element.Background, brush)
                    && ReferenceEquals(window.Content, content)
                    && ReferenceEquals(window.Chrome.Element.Content, content);
            })).IsTrue();

    /// <summary>Hiding the title bar extends the content into it, however often it was shown again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HideTitleBar_ExtendsTheContentIntoTheTitleBar() =>
        await Assert.That(await UiProperty.Sample(
            static () => new FrameProbe(),
            Gen.Bool.Array[1, 4],
            static (window, shownFirst) =>
            {
                NativeWindow native = window;
                foreach (var shown in shownFirst)
                {
                    native.ExtendsContentIntoTitleBar = !shown;
                    window.Hide();
                    if (!native.ExtendsContentIntoTitleBar)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>Reaches the protected members.</summary>
    private sealed partial class FrameProbe : Subject
    {
        /// <summary>Hides the title bar.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Hide() => HideTitleBar();
    }
}
