// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>VirtualizingWrapPanel</c> that only a derived panel can reach, over lists of any length.</summary>
public sealed partial class VirtualizingWrapPanelPropertyTests
{
    /// <summary>The side of the list a hosted panel is laid out in.</summary>
    private const int HostSide = 100;

    /// <summary>The side of each item of a hosted panel.</summary>
    private const int HostItemSide = 20;

    /// <summary>The most items a hosted panel is given.</summary>
    private const int HostItems = 40;

    /// <summary>The number of lists each property is tried on.</summary>
    private const int HostRuns = 10;

    /// <summary>The most changes of the virtualization mode in one run.</summary>
    private const int MostModes = 6;

    /// <summary>Verifies the children of an unscrolled list are numbered in item order, each at the start of its own place in the generator.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetItemIndexFromChildIndexAndGetGeneratorPositionFromChildIndex_NumberTheChildrenInItemOrder()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, HostItems], Gen.Bool, Drawn.Of).Sample(
                static (count, recycling) =>
                {
                    var panel = Host(count, recycling).Panel;
                    for (var child = 0; child < panel.Children.Count; child++)
                    {
                        var position = panel.ExposedGeneratorPosition(child);
                        if (panel.ExposedItemIndex(child) != child || position.Index != child || position.Offset != 0)
                        {
                            return false;
                        }
                    }

                    return panel.Children.Count > 0;
                },
                iter: HostRuns,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the panel recycles its containers exactly while its list asks for recycling, through any run of changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsRecycling_FollowsTheVirtualizationModeOfTheList()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, HostItems], Gen.Bool.Array[1, MostModes], Drawn.Of).Sample(
                static (count, modes) =>
                {
                    var host = Host(count, false);
                    foreach (var recycling in modes)
                    {
                        VirtualizingPanel.SetVirtualizationMode(host.List, recycling ? VirtualizationMode.Recycling : VirtualizationMode.Standard);
                        host.Panel.InvalidateMeasure();
                        host.Layout();
                        if (host.Panel.ExposedIsRecycling != recycling)
                        {
                            return false;
                        }
                    }

                    return true;
                },
                iter: HostRuns,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the owner of the items is the list, and the generator is the one generator of that list on every read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemsOwnerAndRecyclingItemContainerGenerator_AreTheListAndItsOneGenerator()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, HostItems], Gen.Bool, Drawn.Of).Sample(
                static (count, recycling) =>
                {
                    var host = Host(count, recycling);
                    var generator = host.Panel.ExposedGenerator;
                    return ReferenceEquals(host.Panel.ExposedItemsOwner, host.List)
                        && ReferenceEquals(host.Panel.ExposedGenerator, generator)
                        && generator.IndexFromGeneratorPosition(new(0, 0)) == 0
                        && generator.IndexFromGeneratorPosition(new(host.Panel.Children.Count - 1, 0)) == host.Panel.Children.Count - 1;
                },
                iter: HostRuns,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the panel always scrolls and virtualizes inside groups, whatever its list holds and however it is laid out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CanHierarchicallyScrollAndVirtualizeCore_IsOnForEveryList()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, HostItems], Gen.Bool, Gen.Enum<Orientation>(), Drawn.Of).Sample(
                static (count, recycling, orientation) =>
                {
                    var host = Host(count, recycling);
                    host.Panel.Orientation = orientation;
                    host.Layout();
                    return host.Panel.ExposedCanHierarchicallyScrollAndVirtualize;
                },
                iter: HostRuns,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies arranging takes all the room it is given, whatever that is, and gives each child a slot of the item size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ArrangeOverride_TakesTheRoomGivenAndGivesEachChildTheItemSize()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, HostItems], Gen.Int[1, Longest], Gen.Int[1, Longest], Drawn.Of).Sample(
                static (count, width, height) =>
                {
                    var panel = Host(count, false).Panel;
                    Size room = new(width, height);
                    if (panel.ExposedArrangeOverride(room) != room)
                    {
                        return false;
                    }

                    foreach (FrameworkElement child in panel.Children)
                    {
                        if (LayoutInformation.GetLayoutSlot(child).Size != new Size(HostItemSide, HostItemSide))
                        {
                            return false;
                        }
                    }

                    return true;
                },
                iter: HostRuns,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies virtualizing removes exactly the children whose items are outside the item range, and keeps the others in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task VirtualizeItems_RemovesOnlyTheChildrenOutsideTheItemRange()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, HostItems], Gen.Bool, Gen.Int[0, HostItems], Gen.Int[0, HostItems], Drawn.Of).Sample(
                static (count, recycling, first, second) =>
                {
                    var panel = Host(count, recycling).Panel;
                    var start = Math.Min(first, second) % count;
                    var end = Math.Max(Math.Max(first, second) % count, start);
                    var expected = ItemsOf(panel).FindAll(item => item >= start && item <= end);
                    panel.ExposedItemRange = new(start, end);
                    panel.ExposedVirtualizeItems();
                    var kept = ItemsOf(panel);
                    return kept.Count == expected.Count && kept.TrueForAll(item => item == expected[kept.IndexOf(item)]);
                },
                iter: HostRuns,
                threads: 1);
            return true;
        }
    }

    /// <summary>Lays out a list of numbered items in a wrap panel.</summary>
    /// <param name="count">The number of items.</param>
    /// <param name="recycling">Whether the list recycles its containers.</param>
    /// <returns>The list and its panel.</returns>
    private static WrapPanelHost Host(int count, bool recycling)
    {
        var host = new WrapPanelHost(count, new(HostSide, HostSide), static panel => panel.ItemSize = new(HostItemSide, HostItemSide));
        VirtualizingPanel.SetVirtualizationMode(host.List, recycling ? VirtualizationMode.Recycling : VirtualizationMode.Standard);
        host.Panel.InvalidateMeasure();
        host.Layout();
        return host;
    }

    /// <summary>Reads the items the children of a panel show.</summary>
    /// <param name="panel">The panel.</param>
    /// <returns>The items, in the order of the children.</returns>
    private static List<int> ItemsOf(ExposedWrapPanel panel)
    {
        List<int> items = [];
        foreach (ListBoxItem child in panel.Children)
        {
            items.Add((int)child.Content);
        }

        return items;
    }
}
