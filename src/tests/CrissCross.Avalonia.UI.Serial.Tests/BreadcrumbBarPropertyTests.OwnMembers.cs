// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Input;
using Avalonia.Interactivity;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Control = Avalonia.Controls.Control;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>BreadcrumbBar</c>.</summary>
public sealed partial class BreadcrumbBarPropertyTests
{
    /// <summary>Checks a clicked item is made by the bar, released over it, and reported once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ItemClickedEventAndOnItemClickedAndOnPointerReleasedAndCreateContainerForItemOverrideAndStyleKeyOverride_ReportAClick() =>
        await Assert.That(static () => Gen.Int[1, Registration.Least].Sample(
            static count =>
            {
                CountingBar bar = new();
                for (var index = 0; index < count; index++)
                {
                    _ = bar.Items.Add($"item{index}");
                }

                var routed = 0;
                bar.AddHandler(BreadcrumbBar.ItemClickedEvent, new EventHandler<RoutedEventArgs>((_, _) => routed++));
                using ControlHost host = new(bar);
                host.Click((BreadcrumbBarItem)bar.ContainerFromIndex(count - 1)!);
                return bar.Containers == count && bar.Releases > 0 && bar.Clicks == 1 && routed == 1 && bar.Key.IsInstanceOfType(bar);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>A bar which counts what its overrides hear.</summary>
    [System.Diagnostics.DebuggerDisplay("CountingBar: {Clicks}")]
    private sealed class CountingBar : BreadcrumbBar
    {
        /// <summary>Gets the number of containers made.</summary>
        internal int Containers { get; private set; }

        /// <summary>Gets the number of releases heard.</summary>
        internal int Releases { get; private set; }

        /// <summary>Gets the number of clicks heard.</summary>
        internal int Clicks { get; private set; }

        /// <summary>Gets the style key.</summary>
        internal Type Key => StyleKeyOverride;

        /// <inheritdoc/>
        protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
        {
            Containers++;
            return base.CreateContainerForItemOverride(item, index, recycleKey);
        }

        /// <inheritdoc/>
        protected override void OnPointerReleased(PointerReleasedEventArgs e)
        {
            Releases++;
            base.OnPointerReleased(e);
        }

        /// <inheritdoc/>
        protected override void OnItemClicked(object item, int index)
        {
            Clicks++;
            base.OnItemClicked(item, index);
        }
    }
}
