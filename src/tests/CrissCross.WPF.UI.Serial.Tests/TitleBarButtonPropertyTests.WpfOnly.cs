// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Interop;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Interop;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>TitleBarButton</c>.</summary>
public sealed partial class TitleBarButtonPropertyTests
{
    /// <summary>A title bar button takes every window message.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReactToHwndHook_WithoutThePointer_TakesNoMessage()
    {
        var button = new TitleBarButton();
        var taken = 0;
        foreach (var message in Enum.GetValues<User32.WindowMessage>())
        {
            taken += button.ReactToHwndHook(message, IntPtr.Zero, out _) ? 1 : 0;
        }

        const int PastTheLastMessage = 0x500;
        for (var message = 0; message < PastTheLastMessage; message++)
        {
            taken += button.ReactToHwndHook((User32.WindowMessage)message, IntPtr.Zero, out _) ? 1 : 0;
        }

        await Assert.That(taken == 0).IsTrue();
    }

    /// <summary>A button ignores a press that is not over it, and follows its color while hovered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Hover_UsesTheHoverColorUntilRemoved()
    {
        var button = new TitleBarButton { MouseOverButtonsForeground = Brushes.Red };
        var down = button.ReactToHwndHook(User32.WindowMessage.NCLBUTTONDOWN, IntPtr.Zero, out _);
        var up = button.ReactToHwndHook(User32.WindowMessage.NCLBUTTONUP, IntPtr.Zero, out _);
        button.RaiseEvent(new(FrameworkElement.LoadedEvent));
        button.Hover();
        button.ButtonsForeground = Brushes.Blue;
        var hovered = button.RenderButtonsForeground;
        button.RemoveHover();
        button.ButtonsForeground = Brushes.Green;
        button.RaiseEvent(new(FrameworkElement.UnloadedEvent));
        await Assert.That(!down && !up && ReferenceEquals(hovered, Brushes.Red) && ReferenceEquals(button.RenderButtonsForeground, Brushes.Green)).IsTrue();
    }

    /// <summary>A hovered button with no hover brush keeps the normal brush when that brush changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Hover_WithoutAHoverBrush_KeepsTheNormalBrush()
    {
        var button = new TitleBarButton { MouseOverButtonsForeground = null };
        button.RaiseEvent(new(FrameworkElement.LoadedEvent));
        button.Hover();
        button.ButtonsForeground = Brushes.Blue;
        var hovered = button.RenderButtonsForeground;
        button.RemoveHover();
        button.RaiseEvent(new(FrameworkElement.UnloadedEvent));
        await Assert.That(ReferenceEquals(hovered, Brushes.Blue)).IsTrue();
    }

    /// <summary>The hover brush is used only by a hovered button that has one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForegroundFor_PrefersTheHoverBrushOnlyWhileHovered()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (hovered, hasHover, hasNormal) =>
                {
                    var hover = hasHover ? Brushes.Red : null;
                    var normal = hasNormal ? Brushes.Blue : null;
                    var expected = hovered && hasHover ? hover : normal;
                    return ReferenceEquals(TitleBarButton.ForegroundFor(hovered, hover, normal), expected);
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>A button pressed inside and released outside is not clicked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Release_OutsideAfterAPressInside_DoesNotClick()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const double Side = 60D;
            const int HighWord = 16;
            const int Far = 2000;
            const double Halves = 2D;
            var clicks = 0;
            var button = new TitleBarButton { Width = Side, Height = Side };
            button.Click += (_, _) => clicks++;
            var window = new Window { Content = button, SizeToContent = SizeToContent.WidthAndHeight, Left = 0, Top = 0 };
            window.Show();
            try
            {
                window.UpdateLayout();
                var centre = button.PointToScreen(new(Side / Halves, Side / Halves));
                IntPtr inside = ((int)centre.Y << HighWord) | ((int)centre.X & ushort.MaxValue);
                IntPtr outside = ((Far << HighWord) | Far);
                var missed = button.ReactToHwndHook(User32.WindowMessage.NCLBUTTONDOWN, outside, out _);
                var down = !missed && button.ReactToHwndHook(User32.WindowMessage.NCLBUTTONDOWN, inside, out _);
                var up = button.ReactToHwndHook(User32.WindowMessage.NCLBUTTONUP, outside, out _);
                return down && !up && clicks == 0;
            }
            finally
            {
                window.Close();
            }
        }
    }
}
