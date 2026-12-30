// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
using TextBlock = Avalonia.Controls.TextBlock;
using Window = Avalonia.Controls.Window;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
#else
using CrissCross.Avalonia;
#endif

namespace CrissCross.Avalonia.Tests;

/// <summary>Checks the control shows its newest content whatever happened before.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ReactiveTransitioningContentControlPropertyTests
{
    /// <summary>The number of controls that can be shown.</summary>
    private const int ControlCount = 3;

    /// <summary>The step that takes the control out of the window.</summary>
    private const int Detach = -1;

    /// <summary>The step that puts the control back into the window.</summary>
    private const int Attach = -2;

    /// <summary>The step that shows nothing.</summary>
    private const int Clear = -3;

    /// <summary>The step that shows a piece of text.</summary>
    private const int Text = -4;

    /// <summary>The number of the transition step, counted from zero, that reaches full visibility.</summary>
    private const int LastTick = 12;

    /// <summary>The most steps in one history.</summary>
    private const int MostSteps = 12;

    /// <summary>Checks that after any mix of content changes and moves, only the newest content shows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Content_IsTheOnlyThingShown() =>
        await Assert.That(static () => Gen.Int[Text, ControlCount - 1].Array[0, MostSteps].Sample(ShowsTheNewestContent, threads: 1))
            .ThrowsNothing();

    /// <summary>Checks each step of a transition is more visible than the one before, up to fully visible.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Opacity_RisesToFullyVisible() =>
        await Assert.That(static () => Gen.Long[0, 1_000].Sample(
            static tick =>
            {
                var opacity = ContentTransition.GetOpacity(tick);
                return opacity is > 0D and <= 1D
                    && ContentTransition.GetOpacity(tick + 1) >= opacity
                    && (opacity >= 1D) == (tick >= LastTick);
            })).ThrowsNothing();

    /// <summary>Checks a disposed control takes new content without failing, and stays disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisposedControl_StillAcceptsContent() =>
        await Assert.That(static () => Gen.String.Array[1, 4].Sample(
            static contents =>
            {
                var control = new ReactiveTransitioningContentControl();
                using var host = new ControlHost(control);
                control.Dispose();
                control.Dispose();
                foreach (var content in contents)
                {
                    control.Content = content;
                    host.Window.UpdateLayout();
                }

                return control.IsDisposed && Equals(control.Content, contents[^1]);
            },
            iter: 20,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks only presenters with the two names of the template are taken.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Presenters_AreTakenByName() =>
        await Assert.That(static () => NavigationTestDoubles.PresenterNames.Sample(
            static name =>
            {
                using var control = new NavigationTestDoubles.OpenTransitionControl();
                return control.Register(new() { Name = name }) == (name is "PART_ContentPresenter" or "PART_ContentPresenter2");
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the control is disposed once any disposal released managed resources, however often it was called.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_ReleasesOnlyWhenManagedResourcesAreReleased() =>
        await Assert.That(static () => Gen.Bool.Array[1, MostSteps].Sample(
            static calls =>
            {
                using var control = new NavigationTestDoubles.OpenTransitionControl();
                var isReleased = false;
                foreach (var disposing in calls)
                {
                    control.Release(disposing);
                    isReleased |= disposing;
                    if (control.IsDisposed != isReleased)
                    {
                        return false;
                    }
                }

                return true;
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Runs steps against a control in a window.</summary>
    /// <param name="steps">The steps.</param>
    /// <returns>Whether only the newest content showed after every step.</returns>
    private static bool ShowsTheNewestContent(int[] steps)
    {
        TextBlock[] pages = [new() { Text = "0" }, new() { Text = "1" }, new() { Text = "2" }];
        using var control = new ReactiveTransitioningContentControl();
        var window = new Window { Content = control };
        window.Show();
        try
        {
            foreach (var step in steps)
            {
                Apply(step, window, control, pages);
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                if (window.Content is not null && !IsShowing(control, window, pages))
                {
                    return false;
                }
            }

            return true;
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Does one step.</summary>
    /// <param name="step">The step, or the index of the control to show.</param>
    /// <param name="window">The window holding the control.</param>
    /// <param name="control">The control.</param>
    /// <param name="pages">The controls that can be shown.</param>
    private static void Apply(int step, Window window, ReactiveTransitioningContentControl control, TextBlock[] pages)
    {
        if (step is Detach or Attach)
        {
            window.Content = step == Attach ? control : null;
            return;
        }

        control.Content = step switch
        {
            Clear => null,
            Text => "text",
            _ => pages[step],
        };
    }

    /// <summary>Gets whether the control shows its content and nothing else.</summary>
    /// <param name="control">The control.</param>
    /// <param name="window">The window holding the control.</param>
    /// <param name="pages">The controls that can be shown.</param>
    /// <returns>Whether the screen matches the content.</returns>
    private static bool IsShowing(ReactiveTransitioningContentControl control, Window window, TextBlock[] pages) =>
        HasOnePresenterShowingContent(control) && OnlyCurrentPageIsOnScreen(control.Content, window, pages);

    /// <summary>Gets whether one presenter shows the content and the others hold nothing.</summary>
    /// <param name="control">The control.</param>
    /// <returns>Whether the presenters match the content.</returns>
    private static bool HasOnePresenterShowingContent(ReactiveTransitioningContentControl control)
    {
        var visible = 0;
        foreach (var visual in control.GetVisualDescendants())
        {
            if (visual is not ContentPresenter { Name: "PART_ContentPresenter" or "PART_ContentPresenter2" } presenter)
            {
                continue;
            }

            if (!Equals(presenter.Content, presenter.IsVisible ? control.Content : null))
            {
                return false;
            }

            visible += presenter.IsVisible ? 1 : 0;
        }

        return visible == 1;
    }

    /// <summary>Gets whether the page that is the content is on screen, and no other page is.</summary>
    /// <param name="content">The content of the control.</param>
    /// <param name="window">The window holding the control.</param>
    /// <param name="pages">The controls that can be shown.</param>
    /// <returns>Whether the pages match the content.</returns>
    private static bool OnlyCurrentPageIsOnScreen(object? content, Window window, TextBlock[] pages)
    {
        foreach (var page in pages)
        {
            var isCurrent = ReferenceEquals(page, content);
            if (!ReferenceEquals(TopLevel.GetTopLevel(page), isCurrent ? window : null) || (isCurrent && !page.IsEffectivelyVisible))
            {
                return false;
            }
        }

        return true;
    }
}
