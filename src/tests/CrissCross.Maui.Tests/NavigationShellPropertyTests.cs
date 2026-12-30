// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.Maui.Controls;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui;
#else
using CrissCross.Maui;
#endif

using static CrissCross.Maui.Tests.NavigationShellDoubles;

namespace CrissCross.Maui.Tests;

/// <summary>Property tests for the public members of the MAUI navigation shell and the decisions behind them.</summary>
public sealed partial class NavigationShellPropertyTests
{
    /// <summary>The longest history considered when choosing a stack operation.</summary>
    private const int MaximumHistory = 5;

    /// <summary>Generates an optional flag.</summary>
    private static readonly Gen<bool?> _flag = Gen.OneOf<bool?>(null, false, true);

    /// <summary>Verifies the flags and the view locator hold what they are given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FlagsAndViewLocator_HoldWhatTheyAreGiven()
    {
        Gen.Select(_flag, _flag, Gen.Bool, Drawn.Of).Sample(
            static (canGoBack, enabled, useLocator) =>
            {
                using var shell = new NavigationShell();
                var locator = useLocator ? new RecordingViewLocator() : null;
                shell.CanNavigateBack = canGoBack;
                shell.NavigateBackIsEnabled = enabled;
                shell.ViewLocator = locator;
                return shell.CanNavigateBack == canGoBack
                    && (bool?)shell.GetValue(NavigationShell.CanNavigateBackProperty) == canGoBack
                    && shell.NavigateBackIsEnabled == enabled
                    && (bool?)shell.GetValue(NavigationShell.NavigateBackIsEnabledProperty) == enabled
                    && ReferenceEquals(shell.ViewLocator, locator);
            },
            threads: 1);

        await Task.CompletedTask;
    }

    /// <summary>Verifies only pages survive the projection to a page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToPage_ReturnsOnlyPages()
    {
        Gen.OneOf(
                Gen.Const(static () => (object)new ContentPage()),
                Gen.Const(static () => (object)new PlainView()),
                _text.Select(static text => (object)text))
            .Sample(static value => ReferenceEquals(NavigationShellProbe.ProjectPage(value), value as Page), threads: 1);

        await Task.CompletedTask;
    }

    /// <summary>Verifies the classification of shell navigation sources and when a back navigation is canceled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationSources_AreClassifiedAndOnlyUserBackNavigationIsCancelled()
    {
        Gen.Select(Gen.Enum<ShellNavigationSource>(), _flag, Gen.Bool, Drawn.Of).Sample(static (source, canGoBack, hostNavigating) =>
        {
            var back = source.ToString().StartsWith("Pop", StringComparison.Ordinal);
            var forward = source.ToString() is "Push" or "Insert" or "ShellItemChanged" or "ShellSectionChanged";
            return NavigationShell.IsBackNavigation(source) == back
                && NavigationShell.IsForwardNavigation(source) == forward
                && NavigationShell.ShouldCancelNavigation(source, canGoBack, hostNavigating) == (back && canGoBack == false && !hostNavigating);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a lone history entry returns to the root unless going back to a pushed page, going back pops, and anything else pushes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChoosePageOperation_FollowsHistoryAndDirection()
    {
        Gen.Select(Gen.Int[0, MaximumHistory], Gen.Enum<NavigationType>(), Gen.Bool, Drawn.Of).Sample(static (count, type, pushed) =>
        {
            var isBack = type == NavigationType.Back;
            var expected = isBack ? "Pop" : "Push";
            if (count == 1 && (!isBack || !pushed))
            {
                expected = "PopToRoot";
            }

            return NavigationShell.ChoosePageOperation(count, type, pushed).ToString() == expected;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a page takes the active view model only when it already holds one of the same type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReplaceViewModel_ReplacesOnlyAViewModelOfTheSameType()
    {
        var model = Gen.OneOf<Func<IRxObject?>>(
            static () => null,
            static () => new TestViewModel(),
            static () => new OtherViewModel());
        Gen.Select(model, model, Gen.Bool, Drawn.Of).Sample(
            static (makeHeld, makeActive, isView) =>
            {
                var held = makeHeld();
                var active = makeActive();
                var view = new PlainView { ViewModel = held };
                NavigationShell.ReplaceViewModel(isView ? view : new object(), active);
                var replaced = isView && held is not null && active is not null && held.GetType() == active.GetType();
                return ReferenceEquals(view.ViewModel, replaced ? active : held);
            },
            threads: 1);

        await Task.CompletedTask;
    }
}
