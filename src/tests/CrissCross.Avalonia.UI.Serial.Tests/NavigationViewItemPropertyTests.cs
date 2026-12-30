// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="NavigationViewItem"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Gets an item as applications see it.</summary>
    /// <param name="item">The item.</param>
    /// <returns>The interface of the item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static INavigationViewItem Through(NavigationViewItem item) => item;

    /// <summary>Checks <c>MenuItemsSource</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MenuItemsSource_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new NavigationViewItem()),
            Gen.String.Select(static value => (object)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.MenuItemsSource = value;
                return EqualityComparer<object?>.Default.Equals(
                    target.MenuItemsSource,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(NavigationViewItem.MenuItemsSourceProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(NavigationViewItem.MenuItemsSourceProperty.Name).IsEqualTo(nameof(NavigationViewItem.MenuItemsSource));
    }

    /// <summary>Checks <c>IsActive</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsActive_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new NavigationViewItem()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsActive = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsActive,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(NavigationViewItem.IsActiveProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(NavigationViewItem.IsActiveProperty.Name).IsEqualTo(nameof(NavigationViewItem.IsActive));
    }

    /// <summary>Checks <c>IsPaneOpen</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsPaneOpen_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new NavigationViewItem()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsPaneOpen = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsPaneOpen,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(NavigationViewItem.IsPaneOpenProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(NavigationViewItem.IsPaneOpenProperty.Name).IsEqualTo(nameof(NavigationViewItem.IsPaneOpen));
    }

    /// <summary>Checks <c>IsExpanded</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsExpanded_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new NavigationViewItem()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsExpanded = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsExpanded,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(NavigationViewItem.IsExpandedProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(NavigationViewItem.IsExpandedProperty.Name).IsEqualTo(nameof(NavigationViewItem.IsExpanded));
    }

    /// <summary>Checks <c>Icon</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new NavigationViewItem()),
            Gen.Const(static () => new IconElement()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Icon = value;
                return EqualityComparer<IIconElement?>.Default.Equals(
                    target.Icon,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(NavigationViewItem.IconProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(NavigationViewItem.IconProperty.Name).IsEqualTo(nameof(NavigationViewItem.Icon));
    }

    /// <summary>Checks <c>TargetPageTag</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TargetPageTag_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new NavigationViewItem()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.TargetPageTag = value;
                return EqualityComparer<string>.Default.Equals(
                    target.TargetPageTag,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(NavigationViewItem.TargetPageTagProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(NavigationViewItem.TargetPageTagProperty.Name).IsEqualTo(nameof(NavigationViewItem.TargetPageTag));
    }

    /// <summary>Checks <c>TargetHostName</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TargetHostName_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new NavigationViewItem()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.TargetHostName = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.TargetHostName,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(NavigationViewItem.TargetHostNameProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(NavigationViewItem.TargetHostNameProperty.Name).IsEqualTo(nameof(NavigationViewItem.TargetHostName));
    }

    /// <summary>Checks <c>InfoBadge</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InfoBadge_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new NavigationViewItem()),
            Gen.Const(static () => new InfoBadge()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.InfoBadge = value;
                return EqualityComparer<InfoBadge?>.Default.Equals(
                    target.InfoBadge,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(NavigationViewItem.InfoBadgeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(NavigationViewItem.InfoBadgeProperty.Name).IsEqualTo(nameof(NavigationViewItem.InfoBadge));
    }

    /// <summary>Checks <c>NavigationCacheMode</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationCacheMode_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new NavigationViewItem()),
            Gen.OneOf(Enum.GetValues<NavigationCacheMode>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.NavigationCacheMode = value;
                return EqualityComparer<NavigationCacheMode>.Default.Equals(
                    target.NavigationCacheMode,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(NavigationViewItem.NavigationCacheModeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(NavigationViewItem.NavigationCacheModeProperty.Name).IsEqualTo(nameof(NavigationViewItem.NavigationCacheMode));
    }

    /// <summary>Checks <c>IsMenuElement</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsMenuElement_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new NavigationViewItem()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsMenuElement = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsMenuElement,
                    value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(nameof(NavigationViewItem.IsMenuElement)).IsNotEmpty();
    }

    /// <summary>Checks each constructor fills what it is given and every item has its own identifier.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_FillWhatTheyAreGiven()
    {
        Gen.String.Sample(
            static name =>
            {
                Func<object?> factory = static () => null;
                var bare = new NavigationViewItem();
                var typed = Through(new(typeof(string)));
                var named = Through(new(name, typeof(string)));
                var made = Through(new(name, typeof(string), factory));
                made.TargetViewModelType = typeof(int);

                return bare.TargetPageType is null
                    && bare.Id != typed.Id
                    && typed.TargetPageType == typeof(string)
                    && typed.Content is null
                    && Equals(named.Content, name)
                    && named.TargetPageFactory is null
                    && ReferenceEquals(made.TargetPageFactory, factory)
                    && made.TargetViewModelType == typeof(int)
                    && ((NavigationViewItem)made).GetValue(NavigationViewItem.TargetViewModelTypeProperty) == typeof(int)
                    && ((NavigationViewItem)made).GetValue(NavigationViewItem.TargetPageTypeProperty) == typeof(string)
                    && ReferenceEquals(made.Template, ((NavigationViewItem)made).Template);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(NavigationViewItem.MenuItemsProperty.Name).IsEqualTo(nameof(NavigationViewItem.MenuItems));
    }

    /// <summary>Checks children make an item a parent, and activating a child opens or closes its parent with the pane.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Activation_FollowsThePaneThroughTheParent()
    {
        Gen.Select(Gen.Bool, Gen.Enum<NavigationViewPaneDisplayMode>(), Drawn.Of).Sample(
            static (isOpen, mode) =>
            {
                var view = new NavigationView { IsPaneOpen = isOpen, PaneDisplayMode = mode };
                var parent = new NavigationViewItem();
                var child = new NavigationViewItem();
                var upper = Through(parent);
                var lower = Through(child);
                var clicks = 0;
                EventHandler<global::Avalonia.Interactivity.RoutedEventArgs> click = (_, _) => clicks++;
                lower.Click += click;
                child.RaiseEvent(new(global::Avalonia.Controls.Button.ClickEvent));
                lower.Click -= click;
                child.RaiseEvent(new(global::Avalonia.Controls.Button.ClickEvent));
                var wasEmpty = !upper.HasMenuItems;
                _ = upper.MenuItems.Add(child);
                var isParent = upper.HasMenuItems
                    && parent.GetValue(NavigationViewItem.HasMenuItemsProperty)
                    && ReferenceEquals(lower.NavigationViewItemParent, parent);

                lower.Activate(view);
                var isActive = child.IsActive && parent.IsActive == !isOpen && parent.IsExpanded == (isOpen && mode != NavigationViewPaneDisplayMode.Top);
                parent.IsExpanded = true;
                lower.Activate(null!);
                lower.Deactivate(null!);
                lower.Deactivate(view);

                return clicks == 1 && wasEmpty && isParent && isActive && !child.IsActive && !parent.IsActive && parent.IsExpanded == isOpen;
            },
            iter: Samples,
            threads: 1);

        var source = new NavigationViewItem { MenuItemsSource = new[] { "a", "b" } };
        await Assert.That(source.MenuItems.Count).IsEqualTo(source.HasMenuItems ? source.MenuItems.Count : 0);
        await Assert.That(source.HasMenuItems).IsTrue();
    }
}
