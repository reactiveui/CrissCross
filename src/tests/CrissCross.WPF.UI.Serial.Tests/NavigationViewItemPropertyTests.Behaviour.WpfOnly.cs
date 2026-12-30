// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using static CrissCross.Reactive.WPF.UI.Tests.NavigationViewItemPropertyTests;
using Border = System.Windows.Controls.Border;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using static CrissCross.WPF.UI.Tests.NavigationViewItemPropertyTests;
using Border = System.Windows.Controls.Border;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the behaviour of <c>NavigationViewItem</c>.</summary>
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>Verifies a blank page tag is filled from the content when the item is initialized.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task OnInitialized_TagsTheItemFromItsContent()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            string[] words = ["Home", "Settings Page", " Padded ", "UPPER"];
            string[] tags = [string.Empty, " ", "own"];
            Gen.Select(Gen.Int[0, words.Length - 1], Gen.Int[0, tags.Length - 1], Gen.Bool, Drawn.Of).Sample(
                (word, choice, asObject) =>
                {
                    var text = words[word];
                    var tag = tags[choice];
                    object content = asObject ? new System.Text.StringBuilder(text) : text;
                    using var item = new ExposedNavigationViewItem { Content = content, TargetPageTag = tag };
                    item.ExposedOnInitialized();
                    var expected = tag;
                    if (string.IsNullOrWhiteSpace(tag))
                    {
                        expected = asObject ? text.ToLower(System.Globalization.CultureInfo.CurrentCulture).Trim() : text;
                    }

                    using var empty = new ExposedNavigationViewItem();
                    empty.ExposedOnInitialized();
                    return expected.AsSpan().SequenceEqual(item.TargetPageTag) && empty.TargetPageTag.Length == 0;
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a click navigates the owning view and expands a parent item while the pane is open.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnClick_NavigatesTheOwningView()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (open, hasViewModel) =>
                {
                    var view = new NavigationScene().View;
                    view.IsPaneOpen = open;
                    using var item = new ExposedNavigationViewItem { TargetPageType = typeof(Grid) };
                    _ = item.MenuItems.Add(new NavigationViewItem());
                    if (hasViewModel)
                    {
                        // No view model is registered, so the page type is used.
                        item.TargetViewModelType = typeof(TrackedModel);
                    }

                    var invoked = 0;
                    view.ItemInvoked += (_, _) => invoked++;
                    item.ExposedOnClick();
                    var ignored = invoked == 0 && !item.IsExpanded;
                    item.SetValue(NavigationView.NavigationParentProperty, view);
                    item.ExposedOnClick();
                    return ignored && invoked == 1 && item.IsExpanded == open && view.ExposedPresenter is not null;
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies an item follows its view's pane again after it is unloaded and loaded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Loading_FollowsThePaneAgainAfterUnloading()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Array[1, 5].Sample(
                static moves =>
                {
                    var view = new NavigationView();
                    using var item = new NavigationViewItem();
                    using var child = new NavigationViewItem();
                    _ = item.MenuItems.Add(child);
                    item.SetValue(NavigationView.NavigationParentProperty, view);
                    foreach (var open in moves)
                    {
                        item.RaiseEvent(new(FrameworkElement.LoadedEvent));
                        var adopted = ReferenceEquals(child.NavigationViewItemParent, item) && item.IsPaneOpen == view.IsPaneOpen;
                        view.IsPaneOpen = open;
                        var followed = item.IsPaneOpen == open;
                        child.RaiseEvent(new(FrameworkElement.UnloadedEvent));
                        item.RaiseEvent(new(FrameworkElement.UnloadedEvent));
                        view.IsPaneOpen = !open;
                        if (!adopted || !followed || item.IsPaneOpen != open || child.NavigationViewItemParent is not null)
                        {
                            return false;
                        }
                    }

                    using var alone = new NavigationViewItem();
                    alone.RaiseEvent(new(FrameworkElement.LoadedEvent));
                    return !alone.IsPaneOpen;
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the item templates of the theme supply the chevron the control looks for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThemeTemplates_SupplyTheChevron()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.OneOf(Gen.Const("LeftCompactNavigationViewItemTemplate"), Gen.Const("TopCompactNavigationViewItemTemplate")).Sample(
                static key =>
                {
                    using var item = new ExposedNavigationViewItem { Template = (ControlTemplate)Application.Current.FindResource(key) };
                    _ = item.ApplyTemplate();
                    return item.ExposedChevron is not null;
                },
                iter: 4,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the chevron comes from the template and presses outside it are left to the button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Template_SuppliesTheChevron()
    {
        using var bare = new ExposedNavigationViewItem { Template = new(typeof(NavigationViewItem)) };
        _ = bare.ApplyTemplate();
        bare.OnApplyTemplate();
        var grid = new FrameworkElementFactory(typeof(Controls.Grid)) { Name = "PART_ChevronGrid" };
        using var item = new ExposedNavigationViewItem { Template = new(typeof(NavigationViewItem)) { VisualTree = grid } };
        _ = item.ApplyTemplate();
        var args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Right) { RoutedEvent = UIElement.MouseDownEvent };
        item.ExposedOnMouseDown(args);
        _ = item.MenuItems.Add(new NavigationViewItem());
        item.ExposedOnMouseDown(args);
        await Assert.That(bare.ExposedChevron is null && item.ExposedChevron is not null && !args.Handled && !item.IsExpanded).IsTrue();
    }

    /// <summary>Verifies disposal can be repeated.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_CanBeRepeated()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Array[1, 5].Sample(
                static calls =>
                {
                    var item = new ExposedNavigationViewItem();
                    item.RaiseEvent(new(FrameworkElement.LoadedEvent));
                    foreach (var disposing in calls)
                    {
                        item.ExposedDispose(disposing);
                    }

                    item.Dispose();
                    return item.Id.Length > 0;
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }
}
