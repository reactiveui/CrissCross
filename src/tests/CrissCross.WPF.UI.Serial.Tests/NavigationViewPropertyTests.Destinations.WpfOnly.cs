// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Border = System.Windows.Controls.Border;
using Button = System.Windows.Controls.Button;
using Canvas = System.Windows.Controls.Canvas;
using TextBlock = System.Windows.Controls.TextBlock;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Border = System.Windows.Controls.Border;
using Button = System.Windows.Controls.Button;
using Canvas = System.Windows.Controls.Canvas;
using TextBlock = System.Windows.Controls.TextBlock;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks how the view finds destinations from its search box and forgets the ones that leave its menus.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>Verifies a chosen suggestion or a query opens the matching item of either menu, and nothing otherwise.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SearchBox_OpensTheItemItNames()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.OneOf(Gen.Const("Home"), Gen.Const("Settings"), Gen.Const("Absent")), Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (title, byQuery, listOpen) =>
                {
                    var search = ExposedAutoSuggestBox.Templated();
                    var scene = new NavigationScene(search);
                    scene.View.RaiseEvent(new(FrameworkElement.LoadedEvent));
                    if (byQuery)
                    {
                        search.ExposedQuery(title.ToUpperInvariant());
                    }
                    else
                    {
                        search.IsSuggestionListOpen = listOpen;
                        search.ExposedChoose(title);
                        search.IsSuggestionListOpen = false;

                        // Neither a sender that is not a search box nor an answer that is not text names a page.
                        search.ExposedChoose(listOpen);
                    }

                    var expected = Drawn.Of(title, byQuery || !listOpen) switch
                    {
                        ("Home", true) => 0,
                        ("Settings", true) => scene.Items.Count - 1,
                        _ => -1,
                    };
                    return scene.Selected == expected;
                },
                iter: 40,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies pages opened by their type are kept, and removed items leave the path and the selection.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemovedItems_LeaveThePathAndTheSelection()
    {
        var scene = new NavigationScene();
        var child = new NavigationViewItem("Child", typeof(Canvas)) { TargetPageTag = "Child" };
        var parent = scene.Items[1];
        _ = parent.MenuItems.Add(child);
        scene.View.RaiseEvent(new(FrameworkElement.LoadedEvent));
        scene.View.IsPaneOpen = true;
        var opened = scene.View.Navigate(typeof(System.Windows.Controls.Grid))
            && scene.View.Navigate(parent.Id)
            && scene.View.Navigate(child.Id)
            && scene.View.Navigate(scene.Items[0].Id)
            && scene.View.Navigate(child.Id);
        var path = scene.Trail().Count;
        parent.MenuItems.Remove(child);
        var trimmed = scene.Trail();
        scene.View.IsPaneOpen = false;
        scene.View.MenuItems.Remove(parent);

        // An item that left the menus no longer hears changes to its own menu.
        _ = parent.MenuItems.Add(child);
        await Assert.That(opened && path > trimmed.Count && !trimmed.Contains(child.Id) && !scene.View.Navigate(child.Id)
            && scene.View.Navigate(typeof(System.Windows.Controls.Grid))).IsTrue();
    }

    /// <summary>Verifies the pane can close on a page whose item has left the menus.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClosingThePane_AfterTheItemLeftActivatesNothing()
    {
        var scene = new NavigationScene();
        scene.View.RaiseEvent(new(FrameworkElement.LoadedEvent));
        scene.View.IsPaneOpen = true;
        _ = scene.View.Navigate(scene.Items[0].Id);
        scene.View.MenuItems.Clear();
        scene.View.IsPaneOpen = false;
        await Assert.That(scene.View.SelectedItem is null && !scene.Items[0].IsActive).IsTrue();
    }

    /// <summary>Verifies the parts of the view that have nothing to act on do nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Handlers_DoNothingWithoutATarget()
    {
        var scene = new NavigationScene();
        var view = scene.View;
        var before = view.IsPaneOpen;
        view.ExposedSearchButtonClick();
        view.ExposedBreadcrumbClicked(new(BreadcrumbBar.ItemClickedRoutedEvent, view, new object(), 0));
        NavigationView.SetHeaderContent(null!, view);
        var refused = false;
        try
        {
            view.PaneDisplayMode = (NavigationViewPaneDisplayMode)int.MaxValue;
        }
        catch (ArgumentOutOfRangeException)
        {
            refused = true;
        }

        await Assert.That(view.IsPaneOpen != before && view.SelectedItem is null && NavigationView.GetHeaderContent(null!) is null && refused).IsTrue();
    }
}
