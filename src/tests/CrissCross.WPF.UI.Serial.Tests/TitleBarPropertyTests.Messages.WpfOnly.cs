// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Border = System.Windows.Controls.Border;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Border = System.Windows.Controls.Border;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks how <c>TitleBar</c> answers the window messages and button roles.</summary>
public sealed partial class TitleBarPropertyTests
{
    /// <summary>The native hit test message.</summary>
    private const int NonClientHitTest = 0x0084;

    /// <summary>The native message for the pointer leaving the non-client area.</summary>
    private const int NonClientMouseLeave = 0x02A2;

    /// <summary>The native left button press in the non-client area.</summary>
    private const int NonClientButtonDown = 0x00A1;

    /// <summary>The native left button release in the non-client area.</summary>
    private const int NonClientButtonUp = 0x00A2;

    /// <summary>A message the title bar does not read.</summary>
    private const int OtherMessage = 0x0010;

    /// <summary>The hit test result for the caption.</summary>
    private const int CaptionHit = 2;

    /// <summary>The hit test result for the system menu.</summary>
    private const int SystemMenuHit = 3;

    /// <summary>The side of the content placed in the bar.</summary>
    private const double PartSide = 20;

    /// <summary>The bits that one coordinate takes in a packed position.</summary>
    private const int CoordinateBits = 16;

    /// <summary>A screen coordinate that is over no part of the window.</summary>
    private const int FarAway = -30_000;

    /// <summary>Divides a length to find its middle.</summary>
    private const double Halves = 2;

    /// <summary>A button role that does not exist.</summary>
    private const int UndefinedRole = 99;

    /// <summary>Verifies the bar names the caption and system menu, and leaves its own content and other messages alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowMessages_HitTheCaptionAndTheSystemMenu()
    {
        var header = new Border { Width = PartSide, Height = PartSide, Background = Brushes.Red };
        var title = new Border { Width = PartSide, Height = PartSide, Background = Brushes.Green };
        var bar = new TitleBar { Header = header, TitleContent = title, Title = "Caption", Icon = new SymbolIcon(SymbolRegular.Home24) };
        await Assert.That(await InWindow(bar, _ =>
        {
            var caption = CaptionPoint(bar, header, title);
            var overHeader = Centre(header);
            var overTitle = Centre(title);
            var away = Pack(FarAway, FarAway);
            var icon = IconPoint(bar);

            return Task.FromResult(Answers(bar, NonClientHitTest, caption) == Drawn.Of(CaptionHit, true)
                && Answers(bar, NonClientHitTest, overHeader) == Drawn.Of(0, false)
                && Answers(bar, NonClientHitTest, overTitle) == Drawn.Of(0, false)
                && Answers(bar, NonClientHitTest, away) == Drawn.Of(0, false)
                && Answers(bar, NonClientMouseLeave, caption) == Drawn.Of(0, false)
                && Answers(bar, OtherMessage, caption) == Drawn.Of(0, false)
                && SystemMenuFollowsTheSetting(bar, icon));
        })).IsTrue();
    }

    /// <summary>Verifies a press and release over the help button clicks it, and hover moves between buttons.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowMessages_PressTheButtonUnderThePointer()
    {
        var bar = new TitleBar { ShowHelp = true };
        var helped = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        bar.HelpClicked += (_, _) => helped.TrySetResult();
        await Assert.That(await InWindow(bar, async shown =>
        {
            var helpButton = ButtonFor(bar, TitleBarButtonType.Help);
            var closeButton = ButtonFor(bar, TitleBarButtonType.Close);
            var help = Centre(helpButton);

            var overHelp = Answers(bar, NonClientHitTest, help);
            var overClose = Answers(bar, NonClientHitTest, Centre(closeButton));
            var moved = closeButton.IsHovered && !helpButton.IsHovered;
            _ = Answers(bar, NonClientButtonDown, help);
            _ = Answers(bar, NonClientButtonUp, help);

            // The button raises its click from the dispatcher queue.
            return await UiWait.Within(helped.Task) && overHelp.Second && overClose.Second && moved;
        })).IsTrue();
    }

    /// <summary>Verifies a role that names no button is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateButtonCommand_RefusesAnUnknownRole()
    {
        var bar = new TitleBar();
        await Assert.That(await InWindow(bar, async _ =>
        {
            var failure = new TaskCompletionSource<Exception>(TaskCreationOptions.RunContinuationsAsynchronously);
            using var subscription = bar.TemplateButtonCommand.ThrownExceptions.Subscribe(new Observed(error => failure.TrySetResult(error)));
            ((System.Windows.Input.ICommand)bar.TemplateButtonCommand).Execute((TitleBarButtonType)UndefinedRole);
            return await UiWait.Within(failure.Task) && await failure.Task is ArgumentOutOfRangeException;
        })).IsTrue();
    }

    /// <summary>Verifies the window buttons run the replacement actions and respect the maximize setting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateButtonCommand_UsesTheOverrideActions()
    {
        var bar = new TitleBar();
        await Assert.That(await InWindow(bar, window =>
        {
            var press = (System.Windows.Input.ICommand)bar.TemplateButtonCommand;
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                (canMaximize, replaced) =>
                {
                    var maximized = 0;
                    var minimized = 0;
                    window.WindowState = WindowState.Normal;
                    bar.CanMaximize = canMaximize;
                    bar.MaximizeActionOverride = replaced ? (_, _) => maximized++ : null;
                    bar.MinimizeActionOverride = replaced ? (_, _) => minimized++ : null;

                    press.Execute(TitleBarButtonType.Maximize);
                    var grew = window.WindowState == WindowState.Maximized;
                    window.WindowState = WindowState.Normal;
                    press.Execute(TitleBarButtonType.Minimize);
                    var shrank = window.WindowState == WindowState.Minimized;

                    return grew == (canMaximize && !replaced)
                        && maximized == (canMaximize && replaced ? 1 : 0)
                        && shrank == !replaced
                        && minimized == (replaced ? 1 : 0);
                },
                iter: 8,
                threads: 1);
            return Task.FromResult(true);
        })).IsTrue();
    }

    /// <summary>Shows a bar in a window, waits until it has loaded, then runs the work.</summary>
    /// <param name="bar">The title bar.</param>
    /// <param name="work">The work to run on the shown window.</param>
    /// <returns>Whether the bar loaded and the work held.</returns>
    private static async Task<bool> InWindow(TitleBar bar, Func<System.Windows.Window, Task<bool>> work)
    {
        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        bar.Loaded += (_, _) => loaded.TrySetResult();
        var window = new System.Windows.Window { Content = bar, Left = 0, Top = 0 };
        try
        {
            window.Show();
            if (!await UiWait.Within(loaded.Task))
            {
                return false;
            }

            window.UpdateLayout();
            return await work(window);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Sends one message to the bar.</summary>
    /// <param name="bar">The title bar.</param>
    /// <param name="message">The message.</param>
    /// <param name="position">The packed screen position.</param>
    /// <returns>The hit test result and whether the bar took the message.</returns>
    private static Drawn<int, bool> Answers(TitleBar bar, int message, IntPtr position)
    {
        var handled = false;
        TitleBarButton?[] buttons =
        [
            FindButton(bar, TitleBarButtonType.Maximize),
            FindButton(bar, TitleBarButtonType.Minimize),
            FindButton(bar, TitleBarButtonType.Close),
            FindButton(bar, TitleBarButtonType.Help),
        ];
        var icon = bar.Template.FindName("PART_Icon", bar) as UIElement;
        var parts = new TitleBarFrameParts(bar, icon, bar.CloseWindowByDoubleClickOnIcon, bar.Header, bar.TitleContent);
        var result = TitleBar.HandleWindowMessage(buttons, parts, message, position, ref handled);
        return Drawn.Of((int)result, handled);
    }

    /// <summary>Checks the icon is the system menu only while double clicking it closes the window.</summary>
    /// <param name="bar">The title bar.</param>
    /// <param name="icon">The position of the icon.</param>
    /// <returns>Whether the setting decides the result.</returns>
    private static bool SystemMenuFollowsTheSetting(TitleBar bar, IntPtr icon)
    {
        bar.CloseWindowByDoubleClickOnIcon = true;
        var menu = Answers(bar, NonClientHitTest, icon).First;
        bar.CloseWindowByDoubleClickOnIcon = false;
        return menu == SystemMenuHit && Answers(bar, NonClientHitTest, icon).First != SystemMenuHit;
    }

    /// <summary>Packs a screen position the way Windows passes it with a mouse message.</summary>
    /// <param name="x">The horizontal position.</param>
    /// <param name="y">The vertical position.</param>
    /// <returns>The packed position.</returns>
    private static IntPtr Pack(int x, int y) => (y << CoordinateBits) | (x & ushort.MaxValue);

    /// <summary>Packs the screen position of the middle of an element.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The packed position.</returns>
    private static IntPtr Centre(FrameworkElement element)
    {
        var point = element.PointToScreen(new(element.ActualWidth / Halves, element.ActualHeight / Halves));
        return Pack((int)point.X, (int)point.Y);
    }

    /// <summary>Packs the screen position of the icon of a bar.</summary>
    /// <param name="bar">The title bar.</param>
    /// <returns>The packed position.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static IntPtr IconPoint(TitleBar bar) => Centre((FrameworkElement)bar.Template.FindName("PART_Icon", bar));

    /// <summary>Finds a position inside the bar that is over neither of its contents.</summary>
    /// <param name="bar">The title bar.</param>
    /// <param name="header">The header content.</param>
    /// <param name="title">The title content.</param>
    /// <returns>The packed position.</returns>
    private static IntPtr CaptionPoint(TitleBar bar, FrameworkElement header, FrameworkElement title)
    {
        // The title content sits at the start of the bar and the header beside the buttons, so the gap follows the title.
        var titleRight = title.TranslatePoint(new(title.ActualWidth, 0), bar).X;
        var headerLeft = header.TranslatePoint(default, bar).X;
        var point = bar.PointToScreen(new((titleRight + headerLeft) / Halves, bar.ActualHeight / Halves));
        return Pack((int)point.X, (int)point.Y);
    }

    /// <summary>Finds the template button with a role.</summary>
    /// <param name="bar">The title bar.</param>
    /// <param name="role">The role.</param>
    /// <returns>The button.</returns>
    /// <exception cref="InvalidOperationException">The bar has no button with the role.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static TitleBarButton ButtonFor(TitleBar bar, TitleBarButtonType role) =>
        FindButton(bar, role) ?? throw new InvalidOperationException($"The bar has no {role} button.");

    /// <summary>Walks the visual tree for the button with a role.</summary>
    /// <param name="root">The element to start from.</param>
    /// <param name="role">The role.</param>
    /// <returns>The button, or null if there is none.</returns>
    private static TitleBarButton? FindButton(DependencyObject root, TitleBarButtonType role)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is TitleBarButton button && button.ButtonType == role)
            {
                return button;
            }

            if (FindButton(child, role) is { } nested)
            {
                return nested;
            }
        }

        return null;
    }

    /// <summary>Passes each error a command reports to an action.</summary>
    /// <param name="report">The action.</param>
    private sealed class Observed(Action<Exception> report) : IObserver<Exception>
    {
        /// <inheritdoc />
        public void OnCompleted()
        {
        }

        /// <inheritdoc />
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void OnError(Exception error) => report(error);

        /// <inheritdoc />
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void OnNext(Exception value) => report(value);
    }
}
