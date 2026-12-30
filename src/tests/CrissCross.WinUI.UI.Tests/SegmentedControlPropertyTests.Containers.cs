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

/// <summary>Checks the containers of <c>SegmentedControl</c>.</summary>
public sealed partial class SegmentedControlPropertyTests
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
                return control.TakesAsContainer(item) == item is RadioButton;
            })).IsTrue();

    /// <summary>A segment container takes its state from the segment, and lets go of it when cleared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PrepareContainerForItemOverrideAndClearContainerForItemOverride_FollowTheSegment()
    {
        var control = new ContainerProbe();
        var holds = true;
        Gen.Select(Gen.String, Gen.Bool, Drawn.Of).Sample(
            (key, enabled) =>
            {
                var segment = new SegmentItem(key, key, enabled);
                var container = new RadioButton();
                control.Fill(container, segment);
                holds = holds
                    && ReferenceEquals(container.Tag, segment)
                    && container.IsEnabled == enabled
                    && Equals(container.CommandParameter, key);
                control.Empty(container, segment);
                holds = holds && container.Tag is null && container.Command is null && container.IsChecked != true;

                // Another element or item is left as it is.
                control.Fill(new NativeButton(), segment);
                control.Empty(container, key);
            },
            iter: 30,
            threads: 1);
        await Assert.That(holds).IsTrue();
    }

    /// <summary>Reaches the container members of a <c>SegmentedControl</c>.</summary>
    private sealed class ContainerProbe : SegmentedControl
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
