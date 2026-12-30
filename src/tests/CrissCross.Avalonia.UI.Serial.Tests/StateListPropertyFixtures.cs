// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the state list tests share.</summary>
internal static class StateListPropertyFixtures
{
    /// <summary>The most items in a state.</summary>
    internal const int Most = 5;

    /// <summary>Gives a segmented control a series of selections.</summary>
    /// <param name="picks">For each step, the key chosen and whether it is chosen by its item.</param>
    /// <returns><see langword="true"/> when the key and item always agree.</returns>
    internal static bool Selects(Drawn<int, bool>[] picks)
    {
        const int count = 3;
        var items = new SegmentItem[count];
        for (var i = 0; i < count; i++)
        {
            items[i] = new($"key{i}", $"Item {i}", i != 1);
        }

        var segments = new ExposedSegments { SelectionState = new(items) };
        var selected = segments.SelectedKey;
        foreach (var (key, byItem) in picks)
        {
            if (byItem)
            {
                segments.SelectedItem = items[key];

                // A disabled item does not become the selected key.
                selected = items[key].IsEnabled ? items[key].Key : selected;
            }
            else
            {
                segments.SelectedKey = items[key].Key;
                selected = items[key].Key;
            }

            if (segments.SelectedKey != selected || segments.ItemCount != count)
            {
                return false;
            }
        }

        return segments.Changes >= 0 && (picks.Length == 0 || segments.Changes > 0);
    }

    /// <summary>Gives each list a series of states.</summary>
    /// <param name="sizes">The number of items in each state.</param>
    /// <param name="endsEmpty">Whether the state is taken away at the end.</param>
    /// <returns><see langword="true"/> when each list shows its state.</returns>
    internal static bool Shows(int[] sizes, bool endsEmpty)
    {
        var summary = new ExposedSummary();
        var filters = new ExposedFilters();
        var chips = new ExposedChips();
        foreach (var size in sizes)
        {
            if (!Gives(summary, filters, chips, size))
            {
                return false;
            }
        }

        if (endsEmpty)
        {
            summary.SummaryState = null;
            filters.QueryState = null;
            chips.GroupState = null;
        }

        var left = endsEmpty ? 0 : sizes[^1];
        return Every.One(
            summary.ItemCount == left && filters.ItemCount == left && chips.ItemCount == left,
            !endsEmpty || chips.SelectionMode == default,
            summary.Key == typeof(ValidationSummary),
            filters.Key == typeof(FilterBar),
            chips.Key == typeof(ChipGroup),
            summary.Changes > 0 && filters.Changes > 0 && chips.Changes > 0);
    }

    /// <summary>Gives each list a state of one size.</summary>
    /// <param name="summary">The validation summary.</param>
    /// <param name="filters">The filter bar.</param>
    /// <param name="chips">The chip group.</param>
    /// <param name="size">The number of items.</param>
    /// <returns><see langword="true"/> when each shows them.</returns>
    internal static bool Gives(ValidationSummary summary, FilterBar filters, ChipGroup chips, int size)
    {
        var messages = new ValidationMessage[size];
        var tokens = new FilterToken[size];
        var models = new ChipModel[size];
        for (var i = 0; i < size; i++)
        {
            messages[i] = new("field", "Field", $"message {i}");
            tokens[i] = new("field", default, i, $"filter {i}");
            models[i] = new($"chip{i}", $"Chip {i}");
        }

        var mode = (ChipGroupSelectionMode)(size % Enum.GetValues<ChipGroupSelectionMode>().Length);
        summary.SummaryState = new(messages);
        filters.QueryState = new(filters: tokens);
        chips.GroupState = new(models, mode);
        return Every.One(summary.ItemCount == size, filters.ItemCount == size, chips.ItemCount == size, chips.SelectionMode == mode);
    }

    /// <summary>A validation summary which shows its theme key and counts its states.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedSummary: {Changes}")]
    internal sealed class ExposedSummary : ValidationSummary
    {
        /// <summary>Gets the changes of state.</summary>
        internal int Changes { get; private set; }

        /// <summary>Gets the key its theme is found by.</summary>
        internal Type Key => StyleKeyOverride;

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == SummaryStateProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A filter bar which shows its theme key and counts its states.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedFilters: {Changes}")]
    internal sealed class ExposedFilters : FilterBar
    {
        /// <summary>Gets the changes of state.</summary>
        internal int Changes { get; private set; }

        /// <summary>Gets the key its theme is found by.</summary>
        internal Type Key => StyleKeyOverride;

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == QueryStateProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A chip group which shows its theme key and counts its states.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedChips: {Changes}")]
    internal sealed class ExposedChips : ChipGroup
    {
        /// <summary>Gets the changes of state.</summary>
        internal int Changes { get; private set; }

        /// <summary>Gets the key its theme is found by.</summary>
        internal Type Key => StyleKeyOverride;

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == GroupStateProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A segmented control which counts changes of its key.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedSegments: {SelectedKey}")]
    internal sealed class ExposedSegments : SegmentedControl
    {
        /// <summary>Gets the changes of the key or state.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == SelectedKeyProperty || change.Property == SelectionStateProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A tree grid which counts its notifications.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedGrid: {HeaderChanges}")]
    internal sealed class ExposedGrid : TreeGrid
    {
        /// <summary>Gets the changes of headers.</summary>
        internal int HeaderChanges { get; private set; }

        /// <summary>Gets the changes of content.</summary>
        internal int ContentChanges { get; private set; }

        /// <summary>Gets the changes of the headers property heard.</summary>
        internal int Notices { get; private set; }

        /// <summary>Reports a change of content.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void ContentChanged() => OnContentChanged();

        /// <inheritdoc/>
        protected override void OnHeadersChanged()
        {
            if (Every.Ran(base.OnHeadersChanged))
            {
                HeaderChanges++;
            }
        }

        /// <inheritdoc/>
        protected override void OnContentChanged()
        {
            if (Every.Ran(base.OnContentChanged))
            {
                ContentChanges++;
            }
        }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == HeadersProperty)
            {
                Notices++;
            }

            base.OnPropertyChanged(change);
        }
    }
}
