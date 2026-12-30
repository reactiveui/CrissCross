// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVELIST_REACTIVE
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewContentPresenter = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewContentPresenter;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewContentPresenter = CrissCross.WinUI.UI.Controls.NavigationViewContentPresenter;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the events and the protected members of <see cref="NavigationView"/>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>The number of kinds of notification.</summary>
    private const int Notices = 10;

    /// <summary>The number of the notification that toggles the pane; the ones below it raise an event of their own.</summary>
    private const int ToggleNotice = 7;

    /// <summary>The longest list of notifications.</summary>
    private const int LongestNotices = 30;

    /// <summary>Each notification raises its own event once, and the pane reports only changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Notifications_RaiseTheirOwnEventOnce() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, Notices - 1].Array[0, LongestNotices], Gen.Bool, Drawn.Of).Sample(
                static (notices, cancel) =>
                {
                    using var view = new NoticeView();
                    var seen = new int[Notices];
                    var page = new object();
                    var pages = new List<object?>();
                    view.PaneOpened += (_, _) => seen[0]++;
                    view.PaneClosed += (_, _) => seen[1]++;
                    view.SelectionChanged += (_, _) => seen[2]++;
                    view.ItemInvoked += (_, _) => seen[3]++;
                    view.BackRequested += (_, _) => seen[4]++;
                    view.Navigating += (_, args) =>
                    {
                        seen[5]++;
                        pages.Add(args.Page);
                        args.Cancel = cancel;
                    };
                    view.Navigated += (_, args) =>
                    {
                        seen[6]++;
                        pages.Add(args.Page);
                    };

                    var expected = new int[Notices];
                    var open = view.IsPaneOpen;
                    foreach (var notice in notices)
                    {
                        if (!view.Raise(notice, page, cancel))
                        {
                            return false;
                        }

                        if (notice == ToggleNotice)
                        {
                            open = !open;
                            expected[open ? 0 : 1]++;
                        }
                        else if (notice < ToggleNotice)
                        {
                            expected[notice]++;
                        }
                    }

                    return view.IsPaneOpen == open && seen.SequenceEqual(expected) && pages.TrueForAll(p => ReferenceEquals(p, page));
                },
                iter: 30,
                threads: 1)).ThrowsNothing();

    /// <summary>A derived view keeps the template parts it sets, and a part that is missing is named.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateParts_KeepTheirValues() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.String[Gen.Char.AlphaNumeric, 1, 8], Drawn.Of).Sample(
                static (present, name) =>
                {
                    using var view = new NoticeView();
                    return view.PartsKeep(present) && view.Missing(name) == name;
                },
                iter: 20,
                threads: 1)).ThrowsNothing();

    /// <summary>The item template reaches every item again when the view is told that it changed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemTemplate_ReachesEveryItemAgain() =>
        await Assert.That(static () => Gen.Int[0, ItemCount].Sample(
                static count =>
                {
                    using var view = new NoticeView();
                    var template = new Microsoft.UI.Xaml.Controls.ControlTemplate();
                    view.ItemTemplate = template;
                    var items = new NavigationViewItem[count];
                    for (var i = 0; i < count; i++)
                    {
                        items[i] = new();
                        _ = view.MenuItems.Add(items[i]);
                        items[i].Template = null;
                    }

                    view.Retemplated();
                    return Array.TrueForAll(items, item => ReferenceEquals(item.Template, template));
                },
                iter: 10,
                threads: 1)).ThrowsNothing();

    /// <summary>The header of a view is kept by its property field.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeaderContentProperty_KeepsItsValue() =>
        await Assert.That(static () => Gen.String.Sample(
                static text =>
                {
                    var view = new NoticeView();
                    view.SetValue(NavigationView.HeaderContentProperty, text);
                    var kept = (string)view.GetValue(NavigationView.HeaderContentProperty) == text;
                    view.Dispose();
                    return kept;
                },
                iter: 20,
                threads: 1)).ThrowsNothing();

    /// <summary>Reaches the notifications and the template parts of the view.</summary>
    private sealed class NoticeView : NavigationView
    {
        /// <summary>Raises one notification.</summary>
        /// <param name="notice">The number of the notification.</param>
        /// <param name="page">The page it names.</param>
        /// <param name="cancel">Whether a handler cancels a navigation.</param>
        /// <returns>False when the view answers wrongly.</returns>
        internal bool Raise(int notice, object page, bool cancel)
        {
            var answered = true;
            Action[] notices =
            [
                OnPaneOpened,
                OnPaneClosed,
                OnSelectionChanged,
                OnItemInvoked,
                OnBackRequested,
                () => answered = OnNavigating(page) == cancel,
                () => OnNavigated(page),
                () => OnToggleButtonClick(this, new()),
                () => OnBackButtonClick(this, new()),
                () =>
                {
                    OnSizeChanged(this, null!);
                    OnPaneDisplayModeChanged();
                    OnUnloaded(this, new());
                    answered = Refuses(() => OnPointerPressed(null!));
                },
            ];
            notices[notice]();
            return answered && !CanGoBack;
        }

        /// <summary>Sets every template part and reads it back.</summary>
        /// <param name="present">Whether there is a part, or none.</param>
        /// <returns>True when every part is kept.</returns>
        internal bool PartsKeep(bool present)
        {
            object?[] parts = [null, null, null, null, null, null];
            if (present)
            {
                parts =
                [
                    new NavigationViewContentPresenter(),
                    new Microsoft.UI.Xaml.Controls.ItemsControl(),
                    new Microsoft.UI.Xaml.Controls.ItemsControl(),
                    new Microsoft.UI.Xaml.Controls.Button(),
                    new Microsoft.UI.Xaml.Controls.Button(),
                    new Microsoft.UI.Xaml.Controls.Button(),
                ];
            }

            SetParts(parts);
            var kept = Parts().SequenceEqual(parts, ReferenceEqualityComparer.Instance);

            // A template without parts leaves every one of them empty.
            OnApplyTemplate();
            return kept && Array.TrueForAll(Parts(), static part => part is null);
        }

        /// <summary>Asks for a part that no template has.</summary>
        /// <param name="name">The name of the part.</param>
        /// <returns>The name that the failure gives.</returns>
        internal string? Missing(string name)
        {
            try
            {
                _ = GetTemplateChild<FrameworkElement>(name, null);
                return null;
            }
            catch (ArgumentNullException exception)
            {
                return exception.ParamName;
            }
        }

        /// <summary>Tells the view that the item template changed.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Retemplated() => OnItemTemplateChanged();

        /// <summary>Tells whether an argument is refused.</summary>
        /// <param name="call">The call.</param>
        /// <returns>True when it is refused.</returns>
        private static bool Refuses(Action call)
        {
            try
            {
                call();
                return false;
            }
            catch (ArgumentNullException)
            {
                return true;
            }
        }

        /// <summary>Sets every template part.</summary>
        /// <param name="parts">The parts.</param>
        private void SetParts(object?[] parts)
        {
            Queue<object?> queue = new(parts);
            NavigationViewContentPresenter = (NavigationViewContentPresenter?)queue.Dequeue();
            MenuItemsItemsControl = (Microsoft.UI.Xaml.Controls.ItemsControl?)queue.Dequeue();
            FooterMenuItemsItemsControl = (Microsoft.UI.Xaml.Controls.ItemsControl?)queue.Dequeue();
            BackButton = (Microsoft.UI.Xaml.Controls.Button?)queue.Dequeue();
            ToggleButton = (Microsoft.UI.Xaml.Controls.Button?)queue.Dequeue();
            AutoSuggestBoxSymbolButton = (Microsoft.UI.Xaml.Controls.Button?)queue.Dequeue();
        }

        /// <summary>Reads every template part.</summary>
        /// <returns>The parts.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private object?[] Parts() =>
            [NavigationViewContentPresenter, MenuItemsItemsControl, FooterMenuItemsItemsControl, BackButton, ToggleButton, AutoSuggestBoxSymbolButton];
    }
}
