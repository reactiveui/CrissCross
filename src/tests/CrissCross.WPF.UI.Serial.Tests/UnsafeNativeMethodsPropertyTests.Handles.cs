// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Automation;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Interop;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Interop;
#endif
using Border = System.Windows.Controls.Border;
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how the window calls answer for handles that are gone, foreign or not yet made.</summary>
public sealed partial class UnsafeNativeMethodsPropertyTests
{
    /// <summary>The system build that first had system backdrops.</summary>
    private const int BackdropBuild = 22_621;

    /// <summary>The window style of a child window.</summary>
    private const int ChildStyle = 0x4000_0000;

    /// <summary>Verifies no value of the dark title bar can be set without a window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetWindowDarkMode_WithoutAWindow_ReturnsFalse()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int.Sample(static value => !UnsafeNativeMethods.SetWindowDarkMode(IntPtr.Zero, value), threads: 1);
            return true;
        }
    }

    /// <summary>Verifies every call refuses the handle of a window that has been destroyed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Calls_WithADestroyedWindow_ReturnFalse()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var closed = new Window();
            var gone = new WindowInteropHelper(closed).EnsureHandle();
            closed.Close();
            Gen.Select(Gen.Enum<WindowCornerPreference>(), Gen.Enum<WindowBackdropType>(), Drawn.Of).Sample(
                (corner, backdrop) =>
                {
                    bool[] answers =
                    [
                        UnsafeNativeMethods.ApplyWindowCornerPreference(gone, corner),
                        UnsafeNativeMethods.ApplyWindowDarkMode(gone),
                        UnsafeNativeMethods.RemoveWindowDarkMode(gone),
                        UnsafeNativeMethods.RemoveWindowTitlebarContents(gone),
                        UnsafeNativeMethods.ApplyWindowBackdrop(gone, backdrop),
                        UnsafeNativeMethods.IsWindowHasBackdrop(gone, backdrop),
                        UnsafeNativeMethods.IsWindowHasLegacyMica(gone),
                        UnsafeNativeMethods.ApplyWindowLegacyMicaEffect(gone),
                        UnsafeNativeMethods.ApplyWindowLegacyAcrylicEffect(gone),
                        UnsafeNativeMethods.RemoveWindowCaption(gone),
                        UnsafeNativeMethods.ExtendClientAreaIntoTitleBar(gone),
                        WindowBackdrop.ApplyBackdrop(gone, backdrop),
                        WindowBackdrop.ApplyBackdrop(IntPtr.Zero, backdrop),
                        WindowBackdrop.RemoveBackdrop(gone),
                        WindowBackdrop.ApplyBackdropForBuild(gone, backdrop, BackdropBuild),
                    ];
                    return Array.TrueForAll(answers, static answer => !answer);
                },
                iter: 20,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a backdrop is set for every kind but none, and a shown window loses its title bar contents.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Calls_WithAShownWindow_AnswerByKind()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var window = new Window();
            try
            {
                window.Show();
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                var handle = new WindowInteropHelper(window).Handle;
                var applied = Array.TrueForAll(
                    Enum.GetValues<WindowBackdropType>(),
                    kind => UnsafeNativeMethods.ApplyWindowBackdrop(handle, kind) == (kind != WindowBackdropType.None));
                return applied
                    && UnsafeNativeMethods.RemoveWindowTitlebarContents(window)
                    && WindowBackdrop.RemoveBackground(window)
                    && WindowBackdrop.RemoveTitlebarBackground(window);
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies work put off until a window loads does nothing when the window still has no handle then.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Calls_BeforeAWindowHasAHandle_DoNothing()
    {
        var window = new Window();
        var accepted = UnsafeNativeMethods.RemoveWindowTitlebarContents(window) && WindowBackdrop.ApplyBackdrop(window, WindowBackdropType.Mica);
        WindowBackdrop.ShowBackdropWhenReady(window, WindowBackdropType.Mica);
        window.RaiseEvent(new(FrameworkElement.LoadedEvent));
        await Assert.That(accepted
            && new WindowInteropHelper(window).Handle == IntPtr.Zero
            && !WindowBackdrop.RemoveBackground(window)
            && !WindowBackdrop.RemoveTitlebarBackground(window)).IsTrue();
    }

    /// <summary>Verifies a backdrop is set whichever theme the window is matched to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyThemedBackdrop_TakesEveryTheme()
    {
        var window = new Window();
        var handle = new WindowInteropHelper(window).EnsureHandle();
        var taken = Array.TrueForAll(
            Enum.GetValues<ApplicationTheme>(),
            theme => WindowBackdrop.ApplyThemedBackdrop(handle, WindowBackdropType.Mica, theme));
        window.Close();
        await Assert.That(taken).IsTrue();
    }

    /// <summary>Verifies the frame is left alone when a window will not give up its title bar elements.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExtendClientAreaIntoTitleBar_StopsWhenTheElementsStay()
    {
        var window = new Window();
        var handle = new WindowInteropHelper(window).EnsureHandle();
        var asked = IntPtr.Zero;
        var extended = UnsafeNativeMethods.ExtendClientAreaIntoTitleBar(
            handle,
            candidate =>
            {
                asked = candidate;
                return false;
            });
        window.Close();
        await Assert.That(!extended && asked == handle).IsTrue();
    }

    /// <summary>Verifies the registry gives the colorization value as a number, or nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadRegistryColor_GivesANumberOrNothing() =>
        await Assert.That(UnsafeNativeMethods.ReadRegistryColor() is null or int).IsTrue();

    /// <summary>Verifies the frame cannot be extended into the title bar of a child window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExtendClientAreaIntoTitleBar_RefusesAChildWindow()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var owner = new Window();
            try
            {
                HwndSourceParameters parameters = new("child") { WindowStyle = ChildStyle, ParentWindow = new WindowInteropHelper(owner).EnsureHandle() };
                using HwndSource child = new(parameters);
                return !UnsafeNativeMethods.ExtendClientAreaIntoTitleBar(child.Handle);
            }
            finally
            {
                owner.Close();
            }
        }
    }

    /// <summary>Verifies removing a backdrop restores the background of a window source, whatever it shows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveBackdrop_RestoresTheBackgroundOfAnySource()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var window = new Window { Background = Brushes.Transparent };
            var own = new SolidColorBrush(Colors.Teal);
            try
            {
                using HwndSource bare = new(new HwndSourceParameters("bare")) { RootVisual = new Border() };
                window.Show();
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                var handle = new WindowInteropHelper(window).Handle;
                _ = WindowBackdrop.RemoveBackdrop(bare.Handle);

                // The desktop is a window that WPF did not make.
                _ = WindowBackdrop.RemoveBackdrop((IntPtr)AutomationElement.RootElement.Current.NativeWindowHandle);
                var fallback = WindowBackdrop.RemoveBackdrop(handle) && window.Background is SolidColorBrush;
                window.Resources["ApplicationBackgroundBrush"] = own;
                return fallback && WindowBackdrop.RemoveBackdrop(handle) && ReferenceEquals(window.Background, own);
            }
            finally
            {
                window.Close();
            }
        }
    }
}
