// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the virtualizing items control virtualization tests share.</summary>
internal static class VirtualizingItemsControlVirtualizationPropertyFixtures
{
    /// <summary>The number of lists sampled.</summary>
    internal const int Samples = 15;

    /// <summary>The fewest items, many more than fit.</summary>
    internal const int Fewest = 300;

    /// <summary>The most items.</summary>
    internal const int Most = 900;

    /// <summary>The parts the list is divided in to find its middle.</summary>
    internal const int Parts = 2;

    /// <summary>The height of the list.</summary>
    internal const double Height = 200;

    /// <summary>Scrolls a long list to its middle and its end, with the cache asked for before or after it is shown.</summary>
    /// <param name="count">The number of items.</param>
    /// <param name="isSetFirst">Whether the cache is asked for before the list is shown.</param>
    /// <returns><see langword="true"/> when only the items near the viewport are made.</returns>
    internal static bool MakesNearTheViewport(int count, bool isSetFirst)
    {
        var items = new string[count];
        Array.Fill(items, "item");
        var list = new VirtualizingItemsControl { ItemsSource = items, Height = Height, CacheLengthUnit = isSetFirst };
        using var host = new ControlHost(list);
        list.ScrollIntoView(count / Parts);
        Dispatcher.UIThread.RunJobs();
        var first = Made(list);
        list.CacheLengthUnit = !isSetFirst;
        Dispatcher.UIThread.RunJobs();
        list.ScrollIntoView((count / Parts) + first);
        Dispatcher.UIThread.RunJobs();
        var second = Made(list);
        list.ScrollIntoView(count - 1);
        Dispatcher.UIThread.RunJobs();
        var cached = isSetFirst ? first : second;
        var plain = isSetFirst ? second : first;

        // A cache holds about one viewport more on each side.
        return plain > 0 && cached >= plain * Parts && cached < Fewest && list.ContainerFromIndex(count - 1) is not null;
    }

    /// <summary>Counts the items the list has made.</summary>
    /// <param name="list">The list.</param>
    /// <returns>The number of item containers in its panel.</returns>
    internal static int Made(VirtualizingItemsControl list)
    {
        var made = 0;
        foreach (var container in list.GetRealizedContainers())
        {
            made += container.IsVisible ? 1 : 0;
        }

        return made;
    }

    /// <summary>A list which counts changes of its cache setting and can be measured directly.</summary>
    internal sealed class ExposedList : VirtualizingItemsControl
    {
        /// <summary>Gets the changes of the cache setting.</summary>
        internal int Changes { get; private set; }

        /// <summary>Measures the list.</summary>
        /// <param name="available">The size offered.</param>
        /// <returns>The size wanted.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal global::Avalonia.Size MeasureAt(global::Avalonia.Size available) => MeasureOverride(available);

        /// <summary>Tells the list of a change.</summary>
        /// <param name="change">The change.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Hear(global::Avalonia.AvaloniaPropertyChangedEventArgs change) => OnPropertyChanged(change);

        /// <inheritdoc/>
        protected override void OnPropertyChanged(global::Avalonia.AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            Changes += change.Property == CacheLengthUnitProperty ? 1 : 0;
        }
    }
}
