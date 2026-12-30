// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what a <see cref="TitleBar"/> tells Windows about, and how it uses its template.</summary>
public sealed partial class TitleBarTests
{
    /// <summary>The title of the bars.</summary>
    private const string BarTitle = "Title";

    /// <summary>The part of the help button.</summary>
    private const string HelpName = "PART_HelpButton";

    /// <summary>The width of an element in the title bar.</summary>
    private const double ItemWidth = 60D;

    /// <summary>The height of an element in the title bar.</summary>
    private const double ItemHeight = 20D;

    /// <summary>A report before and after the listener is heard twice.</summary>
    private const int BothReports = 2;

    /// <summary>A click that Windows delivers on the maximize area clicks the button, unless Windows changed the window itself.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task OnMaximizeRegionClick_ReportsTheClickOrClicksTheButton()
    {
        var (bar, window) = await ShowBar(new TitleBar { Title = BarTitle, CanMaximize = true });
        var presenter = (OverlappedPresenter)window.AppWindow.Presenter;
        var heard = 0;

        // Without a listener the report is harmless.
        bar.OnMaximizeRegionClick(true);
        bar.MaximizeClicked += (_, _) => heard++;
        bar.OnMaximizeRegionClick(true);
        var afterReport = presenter.State;
        bar.OnMaximizeRegionClick(false);
        var maximized = await TestWindow.WaitUntil(() => presenter.State == OverlappedPresenterState.Maximized);

        await Assert.That(afterReport).IsEqualTo(OverlappedPresenterState.Restored);
        await Assert.That(maximized).IsTrue();
        await Assert.That(heard).IsEqualTo(BothReports);
    }

    /// <summary>A title bar that has no window has no maximize button to click.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task OnMaximizeRegionClick_WithoutAButton_DoesNothing()
    {
        var bar = new TitleBar();
        var heard = 0;
        bar.MaximizeClicked += (_, _) => heard++;

        bar.OnMaximizeRegionClick(false);

        await Assert.That(heard).IsEqualTo(0);
    }

    /// <summary>The elements in the title bar receive ordinary input, so Windows is told where they are.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Content_IsLeftForOrdinaryInput()
    {
        var item = new Microsoft.UI.Xaml.Controls.Button { Content = "Item", Width = ItemWidth, Height = ItemHeight };
        var bar = new TitleBar { Title = BarTitle, ShowMinimize = false, ShowMaximize = false, ShowClose = false };
        bar.Content.Add(item);
        var (_, window) = await ShowBar(bar);
        var source = InputNonClientPointerSource.GetForWindowId(window.AppWindow.Id);

        var withItem = await TestWindow.WaitUntil(() => Count(source, NonClientRegionKind.Passthrough) == 1);
        bar.Content = null!;
        var withoutContent = await TestWindow.WaitUntil(() => Count(source, NonClientRegionKind.Passthrough) == 0);

        await Assert.That(withItem).IsTrue();
        await Assert.That(withoutContent).IsTrue();
    }

    /// <summary>The icon acts as the window icon only when a double click on it closes the window.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CloseWindowByDoubleClickOnIcon_MakesTheIconAWindowIcon()
    {
        var bar = new TitleBar { Title = BarTitle, Icon = new Microsoft.UI.Xaml.Controls.SymbolIcon(Symbol.Home) };
        var (_, window) = await ShowBar(bar);
        var source = InputNonClientPointerSource.GetForWindowId(window.AppWindow.Id);
        var before = Count(source, NonClientRegionKind.Icon);

        bar.CloseWindowByDoubleClickOnIcon = true;
        bar.InvalidateMeasure();
        var made = await TestWindow.WaitUntil(() => Count(source, NonClientRegionKind.Icon) == 1);

        await Assert.That(before).IsEqualTo(0);
        await Assert.That(made).IsTrue();
    }

    /// <summary>A second template takes the place of the first, and only its buttons are heard.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task OnApplyTemplate_Again_HearsOnlyTheNewButtons()
    {
        var (bar, _) = await ShowBar(new TitleBar { Title = BarTitle, ShowHelp = true });
        var old = Part(bar, HelpName)!;
        var template = bar.Template;
        var heard = 0;
        bar.HelpClicked += (_, _) => heard++;

        bar.Template = null;
        bar.Template = template;
        _ = bar.ApplyTemplate();
        bar.UpdateLayout();
        var replaced = await TestWindow.WaitUntil(() => Part(bar, HelpName) is { } now && !ReferenceEquals(now, old));
        old.InvokeClick();
        Click(bar, HelpName);
        var clicked = await TestWindow.WaitUntil(() => heard > 0);

        await Assert.That(replaced).IsTrue();
        await Assert.That(clicked).IsTrue();
        await Assert.That(heard).IsEqualTo(1);
    }

    /// <summary>A template without any part is accepted, and the title bar keeps working.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task OnApplyTemplate_WithoutParts_IsAccepted()
    {
        var (bar, _) = await ShowBar(new TitleBar { Title = BarTitle });

        bar.Template = (ControlTemplate)XamlReader.Load(
            "<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><Grid Height=\"20\"/></ControlTemplate>");
        _ = bar.ApplyTemplate();
        bar.IsMaximized = true;
        bar.UpdateLayout();

        await Assert.That(Part(bar, CloseName)).IsNull();
        await Assert.That(bar.IsMaximized).IsTrue();
    }

    /// <summary>A click without a command to run it does nothing.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Click_WithoutACommand_IsIgnored()
    {
        var (bar, _) = await ShowBar(new TitleBar { Title = BarTitle, ShowHelp = true });
        var heard = 0;
        bar.HelpClicked += (_, _) => heard++;
        bar.SetValue(TitleBar.TemplateButtonCommandProperty, null);

        Click(bar, HelpName);
        await Task.Yield();

        await Assert.That(heard).IsEqualTo(0);
    }

    /// <summary>A help click that nobody listens to does nothing.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Click_OnHelpWithoutAListener_LeavesTheWindowOpen()
    {
        var (bar, window) = await ShowBar(new TitleBar { Title = BarTitle, ShowHelp = true });
        var closed = false;
        window.Closed += (_, _) => closed = true;

        Click(bar, HelpName);
        await Task.Yield();

        await Assert.That(closed).IsFalse();
    }

    /// <summary>The maximize button changes the window also when nobody listens for the click.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Click_OnMaximizeWithoutAListener_MaximizesTheWindow()
    {
        var (bar, window) = await ShowBar(new TitleBar { Title = BarTitle, CanMaximize = true });
        var presenter = (OverlappedPresenter)window.AppWindow.Presenter;

        Click(bar, Maximize);
        var maximized = await TestWindow.WaitUntil(() => presenter.State == OverlappedPresenterState.Maximized);

        await Assert.That(maximized).IsTrue();
    }

    /// <summary>With forced shutdown the close button exits the application instead of closing the window.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Click_OnCloseWithForceShutdown_ExitsTheApplication()
    {
        var exits = 0;
        var (bar, window) = await ShowBar(new TitleBar { Title = BarTitle, ForceShutdown = true });
        bar.Shutdown = () => exits++;
        var closed = false;
        window.Closed += (_, _) => closed = true;

        Click(bar, CloseName);
        var asked = await TestWindow.WaitUntil(() => exits == 1);

        await Assert.That(asked).IsTrue();
        await Assert.That(closed).IsFalse();
    }

    /// <summary>A replacing action needs a registered window.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task RequireRegistered_WithoutAWindow_Throws()
    {
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());

        await Assert.That(TitleBar.RequireRegistered(window)).IsSameReferenceAs(window);
        await Assert.That(static () => TitleBar.RequireRegistered(null)).Throws<InvalidOperationException>();
    }

    /// <summary>A designer does not let the title bar take over the window that shows it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Connect_InADesigner_LeavesTheWindowAlone()
    {
        var bar = new TitleBar { Title = BarTitle };
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window { Content = bar });
        UiApplication.Current.RegisterWindow(window);
        window.Activate();
        _ = await TestWindow.WaitUntil(() => window.ExtendsContentIntoTitleBar);
        window.ExtendsContentIntoTitleBar = false;

        bar.Connect(true);
        var inDesigner = window.ExtendsContentIntoTitleBar;
        bar.Connect(false);

        await Assert.That(inDesigner).IsFalse();
        await Assert.That(window.ExtendsContentIntoTitleBar).IsTrue();
    }

    /// <summary>Counts the areas of one kind. A kind that was never set has no list.</summary>
    /// <param name="source">The pointer source of the window.</param>
    /// <param name="kind">The kind of area.</param>
    /// <returns>The number of areas.</returns>
    private static int Count(InputNonClientPointerSource source, NonClientRegionKind kind) => source.GetRegionRects(kind)?.Length ?? 0;

    /// <summary>Shows a title bar in a window of its own and waits for its template.</summary>
    /// <param name="bar">The title bar.</param>
    /// <returns>The title bar and its window.</returns>
    private static async Task<ShownBar> ShowBar(TitleBar bar)
    {
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window { Content = bar });
        window.Activate();
        _ = await TestWindow.WaitUntil(() => bar.IsLoaded && Part(bar, CloseName) is not null);
        return new(bar, window);
    }

    /// <summary>A title bar and the window that shows it.</summary>
    /// <param name="Bar">The title bar.</param>
    /// <param name="Window">The window.</param>
    private readonly record struct ShownBar(TitleBar Bar, Microsoft.UI.Xaml.Window Window);
}
