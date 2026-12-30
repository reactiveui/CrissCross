// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
#endif
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>NavigationViewItem</c>.</summary>
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>The number of generated cases, each opening a window.</summary>
    private const int CasesForNavigationViewHistory = 15;

    /// <summary>The largest generated limit.</summary>
    private const int LargestLimit = 5;

    /// <summary>The number of menu items above the footer.</summary>
    private const int TopItems = 3;

    /// <summary>The changes to the menus: each top item, emptying the menu, and the child.</summary>
    private const int MenuChanges = TopItems + 2;

    /// <summary>Verifies only items still in the menus, or under them, can be reached, and a reused tag finds the new one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_ReachesOnlyTheItemsStillInTheMenus()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int Longest = 12;
            Gen.Int[0, MenuChanges - 1].Array[1, Longest].Sample(
                static steps => InWindow(LargestLimit, scene => ReachesOnlyWhatIsThere(scene, steps)),
                iter: CasesForNavigationViewHistory,
                threads: 1);
            return true;
        }
    }

    /// <summary>Changes the menus step by step and tries every item after each change.</summary>
    /// <param name="scene">The view in its window.</param>
    /// <param name="steps">For each step, a top item to take out or put back, emptying the menu, or changing the child.</param>
    /// <returns>True when only what was in the menus could ever be reached.</returns>
    private static bool ReachesOnlyWhatIsThere(NavigationScene scene, int[] steps)
    {
        var present = new bool[TopItems];
        Array.Fill(present, true);
        NavigationViewItem? child = null;
        var follows = true;
        foreach (var step in steps)
        {
            if (step < TopItems)
            {
                Toggle(scene, present, step);
            }
            else if (step == TopItems)
            {
                scene.View.MenuItems.Clear();
                Array.Clear(present, 0, TopItems);
            }
            else
            {
                follows &= ToggleChild(scene, ref child);
            }

            for (var i = 0; i < TopItems; i++)
            {
                _ = scene.View.Navigate(scene.Items[i].Id);
                follows &= Shows(scene, scene.Items[i]) == present[i];
            }

            // Going back never stops on an item that has left.
            while (scene.View.CanGoBack && scene.View.GoBack())
            {
                follows &= ShowsNothingGone(scene, present, child);
            }
        }

        return follows;
    }

    /// <summary>Takes a top item out of the menu, or puts it back.</summary>
    /// <param name="scene">The view in its window.</param>
    /// <param name="present">Which top items are in the menu.</param>
    /// <param name="item">The item to change.</param>
    private static void Toggle(NavigationScene scene, bool[] present, int item)
    {
        present[item] = !present[item];
        if (present[item])
        {
            _ = scene.View.MenuItems.Add(scene.Items[item]);
            return;
        }

        scene.View.MenuItems.Remove(scene.Items[item]);
    }

    /// <summary>Adds a child under the footer item and opens it by its tag, or takes it away and tries the tag.</summary>
    /// <param name="scene">The view in its window.</param>
    /// <param name="child">The child that is there, or null.</param>
    /// <returns>True when the tag finds the child that is there and nothing once it has gone.</returns>
    private static bool ToggleChild(NavigationScene scene, ref NavigationViewItem? child)
    {
        const string Tag = "child";
        if (child is null)
        {
            child = new("Child", typeof(System.Windows.Controls.Grid)) { TargetPageTag = Tag };
            _ = scene.Items[TopItems].MenuItems.Add(child);
            _ = scene.View.Navigate(Tag);
            return Shows(scene, child);
        }

        scene.Items[TopItems].MenuItems.Remove(child);
        var gone = !scene.View.Navigate(Tag) && !Shows(scene, child);
        child = null;
        return gone;
    }

    /// <summary>Checks whether an item is on the breadcrumb path.</summary>
    /// <param name="scene">The view in its window.</param>
    /// <param name="item">The item.</param>
    /// <returns>True when it is.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Shows(NavigationScene scene, NavigationViewItem item) => scene.Trail().Contains(item.Id);

    /// <summary>Checks every step of the breadcrumb path is still in a menu.</summary>
    /// <param name="scene">The view in its window.</param>
    /// <param name="present">Which top items are in the menu.</param>
    /// <param name="child">The child that is there, or null.</param>
    /// <returns>True when nothing on the path has left.</returns>
    private static bool ShowsNothingGone(NavigationScene scene, bool[] present, NavigationViewItem? child)
    {
        foreach (var shown in scene.Trail())
        {
            var index = 0;
            while (index < scene.Items.Count && scene.Items[index].Id != shown)
            {
                index++;
            }

            var there = index < TopItems ? present[index] : index == TopItems || shown == child?.Id;
            if (!there)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Shows a navigation scene with a history limit and runs work on it.</summary>
    /// <param name="limit">The history limit.</param>
    /// <param name="work">The work.</param>
    /// <returns>The work's result.</returns>
    private static bool InWindow(int limit, Func<NavigationScene, bool> work)
    {
        var scene = new NavigationScene();
        scene.View.ResourceLimits = new() { MaximumNavigationHistory = limit };
        var window = new Window { Content = scene.View };
        try
        {
            window.Show();
            return work(scene);
        }
        finally
        {
            window.Close();
        }
    }
}
