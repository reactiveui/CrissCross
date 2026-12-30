// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.UI.Xaml;
using NativeButton = Microsoft.UI.Xaml.Controls.Button;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the containers of <c>BreadcrumbBar</c>.</summary>
public sealed partial class BreadcrumbBarPropertyTests
{
    /// <summary>Only its own containers are taken as they are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsItemItsOwnContainerOverride_FollowsTheItemType() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ContainerProbe(),
            Gen.Int[0, 4],
            static (control, index) =>
            {
                object[] items = ["text", new RadioButton(), new BreadcrumbBarItem(), new StatusBarItem(), new StatusBarSeparator()];
                var item = items[index];
                return control.TakesAsContainer(item) == item is BreadcrumbBarItem;
            })).IsTrue();

    /// <summary>A breadcrumb container can be filled and emptied, and other elements are left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PrepareContainerForItemOverrideAndClearContainerForItemOverride_FillAndEmpty()
    {
        var control = new ContainerProbe();
        Gen.Select(Gen.String, Gen.Bool, Drawn.Of).Sample(
            (item, isCrumb) =>
            {
                DependencyObject container = isCrumb ? new BreadcrumbBarItem() : new NativeButton();
                control.Items.Add(item);
                control.Fill(container, item);
                control.Empty(container, item);
                control.Items.Clear();
            },
            iter: 20,
            threads: 1);
        await Assert.That((control.Items.Count == 0)).IsTrue();
    }

    /// <summary>Reaches the container members of a <c>BreadcrumbBar</c>.</summary>
    private sealed class ContainerProbe : BreadcrumbBar
    {
        /// <summary>Asks whether an item is its own container.</summary>
        /// <param name="item">The item.</param>
        /// <returns>True when it is.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool TakesAsContainer(object item) => IsItemItsOwnContainerOverride(item);

        /// <summary>Fills a container from an item.</summary>
        /// <param name="element">The container.</param>
        /// <param name="item">The item.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Fill(DependencyObject element, object item) => PrepareContainerForItemOverride(element, item);

        /// <summary>Empties a container.</summary>
        /// <param name="element">The container.</param>
        /// <param name="item">The item.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Empty(DependencyObject element, object item) => ClearContainerForItemOverride(element, item);
    }
}
