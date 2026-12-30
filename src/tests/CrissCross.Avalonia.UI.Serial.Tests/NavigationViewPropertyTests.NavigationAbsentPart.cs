// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Runtime.CompilerServices;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CsCheck;
using ReactiveUI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using PageControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
using TypedPageControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl<CrissCross.Avalonia.UI.Tests.NavigationAbsentPartPropertyFixtures.PageModel>;
#else
using CrissCross.Avalonia.UI.Controls;
using PageControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
using TypedPageControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl<CrissCross.Avalonia.UI.Tests.NavigationAbsentPartPropertyFixtures.PageModel>;
#endif
using static CrissCross.Avalonia.UI.Tests.NavigationAbsentPartPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigationView</c>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>Checks items which are shown in the view but are not in its menu navigate without being selected, and cannot be gone back to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NavigationView_DoesNotSelectOrReturnToALooseItem()
    {
        Gen.Bool.Sample(
            static clickedThroughTheView =>
            {
                var loose = new NavigationViewItem("loose", typeof(global::Avalonia.Controls.Border), static () => new global::Avalonia.Controls.Border());
                var menu = new NavigationViewItem("menu", typeof(global::Avalonia.Controls.TextBlock), static () => new global::Avalonia.Controls.TextBlock());
                var view = new NavigationView { Template = new FuncControlTemplate<NavigationView>((_, _) => new global::Avalonia.Controls.StackPanel { Children = { loose, menu } }) };
                _ = view.MenuItems.Add(menu);
                using var host = new ControlHost(view);
                if (clickedThroughTheView)
                {
                    loose.RaiseEvent(new(global::Avalonia.Controls.Button.ClickEvent));
                }

                var ignored = view.SelectedItem is null && view.Content is null;

                // An item that calls itself part of the menu is followed, though the view has not registered it.
                loose.IsMenuElement = true;
                loose.RaiseEvent(new(global::Avalonia.Controls.Button.ClickEvent));
                var followed = view.Content is global::Avalonia.Controls.Border;
                menu.RaiseEvent(new(global::Avalonia.Controls.Button.ClickEvent));
                return ignored && followed && view.SelectedItem == menu && !view.GoBack();
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new NavigationView().GoBack()).IsFalse();
    }

    /// <summary>Checks only the buttons of the newest template act.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NavigationView_ListensOnlyToItsNewestButtons()
    {
        Gen.Bool.Sample(
            static hasButtons =>
            {
                List<global::Avalonia.Controls.Button> made = [];
                FuncControlTemplate<NavigationView> Template(bool buttons) => new((_, scope) =>
                {
                    var panel = new global::Avalonia.Controls.StackPanel();
                    if (!buttons)
                    {
                        return panel;
                    }

                    foreach (var name in (string[])["PART_ToggleButton", "PART_BackButton"])
                    {
                        var button = new global::Avalonia.Controls.Button { Name = name };
                        scope.Register(name, button);
                        panel.Children.Add(button);
                        made.Add(button);
                    }

                    return panel;
                });

                var view = new NavigationView { Template = Template(true) };
                using var host = new ControlHost(view);
                view.Template = Template(hasButtons);
                view.ApplyTemplate();
                Dispatcher.UIThread.RunJobs();
                var open = view.IsPaneOpen;
                made[0].RaiseEvent(new(global::Avalonia.Controls.Button.ClickEvent));
                var unmoved = view.IsPaneOpen == open;

                // The toggle of a second set of buttons is the third made.
                made[hasButtons ? NewToggle : 0].RaiseEvent(new(global::Avalonia.Controls.Button.ClickEvent));
                return unmoved && view.IsPaneOpen == (hasButtons ? !open : open);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new NavigationView().Template).IsNull();
    }

    /// <summary>Checks a page whose navigation is cancelled is not remembered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NavigationView_ForgetsACancelledPage()
    {
        Gen.Int[1, Samples].Sample(
            static attempts =>
            {
                var view = new NavigationView();
                view.SetServiceProvider(new Services());
                var asked = 0;
                view.Navigating += (_, e) =>
                {
                    asked++;
                    e.Cancel = true;
                };
                var moved = false;
                for (var i = 0; i < attempts; i++)
                {
                    moved |= view.Navigate(typeof(global::Avalonia.Controls.Border));
                }

                return !moved && asked == attempts && !view.CanGoBack;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new NavigationView().CanGoBack).IsFalse();
    }
}
