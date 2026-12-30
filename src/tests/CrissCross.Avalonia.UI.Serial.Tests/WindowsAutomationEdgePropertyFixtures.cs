// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the windows automation edge tests share.</summary>
[SupportedOSPlatform("windows")]
internal static class WindowsAutomationEdgePropertyFixtures
{
    /// <summary>The number of values each property is given.</summary>
    internal const int Samples = 200;

    /// <summary>The first property identifier.</summary>
    internal const int FirstProperty = 30_000;

    /// <summary>The last property identifier.</summary>
    internal const int LastProperty = 30_180;

    /// <summary>The identifier of the text pattern.</summary>
    internal const int TextPatternId = 10_014;

    /// <summary>The identifier of the selection item pattern.</summary>
    internal const int SelectionItemPatternId = 10_010;

    /// <summary>The first pattern identifier.</summary>
    internal const int FirstPattern = 10_000;

    /// <summary>The last pattern identifier.</summary>
    internal const int LastPattern = 10_020;

    /// <summary>A value which names no control type or direction.</summary>
    internal const int Unknown = 999;

    /// <summary>The control type UI Automation calls custom.</summary>
    internal const int Custom = 50_025;

    /// <summary>The first control type identifier.</summary>
    internal const int FirstControl = 50_000;

    /// <summary>The last control type identifier.</summary>
    internal const int LastControl = 50_040;

    /// <summary>The identifier of the control type property.</summary>
    internal const int ControlTypeProperty = 30_003;

    /// <summary>The handle a window is given.</summary>
    internal const int Handle = 42;

    /// <summary>The identifier of the value pattern's text.</summary>
    internal const int TextValueProperty = 30_045;

    /// <summary>The first identifier of a range or scroll number.</summary>
    internal const int FirstNumberProperty = 30_047;

    /// <summary>The last identifier of a range or scroll number.</summary>
    internal const int LastNumberProperty = 30_056;

    /// <summary>The identifier of the grouping pattern, which every control has.</summary>
    internal const int AlwaysGivenPattern = 10_017;

    /// <summary>The identifier of the read only value flag.</summary>
    internal const int IsReadOnlyProperty = 30_046;

    /// <summary>The identifier of the read only range flag.</summary>
    internal const int RangeIsReadOnlyProperty = 30_048;

    /// <summary>The identifier of the horizontally scrollable flag.</summary>
    internal const int HorizontallyScrollableProperty = 30_057;

    /// <summary>The identifier of the vertically scrollable flag.</summary>
    internal const int VerticallyScrollableProperty = 30_058;

    /// <summary>The identifier of the selection of several items flag.</summary>
    internal const int CanSelectMultipleProperty = 30_060;

    /// <summary>The identifier of the required selection flag.</summary>
    internal const int IsSelectionRequiredProperty = 30_061;

    /// <summary>The identifier of the selected item flag.</summary>
    internal const int IsSelectedProperty = 30_079;

    /// <summary>Gets the identifiers which answer a flag that is set.</summary>
    internal static ReadOnlySpan<int> FlagProperties => new[]
    {
        IsReadOnlyProperty, RangeIsReadOnlyProperty, HorizontallyScrollableProperty,
        VerticallyScrollableProperty, CanSelectMultipleProperty, IsSelectionRequiredProperty, IsSelectedProperty,
    };

    /// <summary>Gets the flags which lie between the numbers.</summary>
    internal static ReadOnlySpan<int> NumberGaps => new[] { RangeIsReadOnlyProperty };

    /// <summary>Gets what the peer with every pattern answers.</summary>
    /// <param name="identifier">The property.</param>
    /// <returns>The value, or <see langword="null"/> for a property which belongs to no pattern.</returns>
    internal static object? Expected(int identifier)
    {
        if (identifier == TextValueProperty)
        {
            return FullPeer.Text;
        }

        if (FlagProperties.IndexOf(identifier) >= 0)
        {
            return true;
        }

        return identifier is >= FirstNumberProperty and <= LastNumberProperty && NumberGaps.IndexOf(identifier) < 0 ? FullPeer.Number : null;
    }

    /// <summary>A provider which is not one of this library's.</summary>
    internal sealed class ForeignProvider : IWindowsRawElementProviderSimple
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int GetProviderOptions() => 0;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object? GetPatternProvider(int patternId) => null;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object? GetPropertyValue(int propertyId) => null;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IWindowsRawElementProviderSimple? GetHostRawElementProvider() => null;
    }

    /// <summary>A peer with a parent and a type that can be chosen.</summary>
    internal class PlainPeer : ControlAutomationPeer
    {
        /// <summary>Initializes a new instance of the <see cref="PlainPeer"/> class.</summary>
        internal PlainPeer()
            : base(new global::Avalonia.Controls.Border())
        {
        }

        /// <summary>Gets the control type.</summary>
        internal AutomationControlType Type { get; init; } = AutomationControlType.Group;

        /// <summary>Gets the parent.</summary>
        internal AutomationPeer? Parent { get; init; }

        /// <inheritdoc/>
        protected override AutomationPeer? GetParentCore() => Parent;

        /// <inheritdoc/>
        protected override AutomationControlType GetAutomationControlTypeCore() => Type;
    }

    /// <summary>A peer with every value pattern.</summary>
    internal sealed class FullPeer : PlainPeer, IValueProvider, IRangeValueProvider, IScrollProvider, ISelectionProvider, ISelectionItemProvider
    {
        /// <summary>The text of the value.</summary>
        internal const string Text = "value";

        /// <summary>Every number.</summary>
        internal const double Number = 7;

        /// <inheritdoc/>
        public bool IsReadOnly => true;

        /// <inheritdoc/>
        public string? Value => Text;

        /// <inheritdoc/>
        double IRangeValueProvider.Value => Number;

        /// <inheritdoc/>
        public double Minimum => Number;

        /// <inheritdoc/>
        public double Maximum => Number;

        /// <inheritdoc/>
        public double LargeChange => Number;

        /// <inheritdoc/>
        public double SmallChange => Number;

        /// <inheritdoc/>
        public bool HorizontallyScrollable => true;

        /// <inheritdoc/>
        public bool VerticallyScrollable => true;

        /// <inheritdoc/>
        public double HorizontalScrollPercent => Number;

        /// <inheritdoc/>
        public double VerticalScrollPercent => Number;

        /// <inheritdoc/>
        public double HorizontalViewSize => Number;

        /// <inheritdoc/>
        public double VerticalViewSize => Number;

        /// <inheritdoc/>
        public bool CanSelectMultiple => true;

        /// <inheritdoc/>
        public bool IsSelectionRequired => true;

        /// <inheritdoc/>
        public bool IsSelected => true;

        /// <inheritdoc/>
        public ISelectionProvider? SelectionContainer => null;

        /// <inheritdoc/>
        public void SetValue(string? value)
        {
        }

        /// <inheritdoc/>
        public void SetValue(double value)
        {
        }

        /// <inheritdoc/>
        public void Scroll(ScrollAmount horizontalAmount, ScrollAmount verticalAmount)
        {
        }

        /// <inheritdoc/>
        public void SetScrollPercent(double horizontalPercent, double verticalPercent)
        {
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IReadOnlyList<AutomationPeer> GetSelection() => [];

        /// <inheritdoc/>
        public void AddToSelection()
        {
        }

        /// <inheritdoc/>
        public void RemoveFromSelection()
        {
        }

        /// <inheritdoc/>
        public void Select()
        {
        }
    }

    /// <summary>A selection provider which is not a peer.</summary>
    internal sealed class SeparateSelection : ISelectionProvider
    {
        /// <inheritdoc/>
        public bool CanSelectMultiple => false;

        /// <inheritdoc/>
        public bool IsSelectionRequired => false;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IReadOnlyList<AutomationPeer> GetSelection() => [];
    }

    /// <summary>A peer which hands out a selection provider it does not implement.</summary>
    /// <param name="selection">The provider.</param>
    internal sealed class ComposedPeer(ISelectionProvider selection) : PlainPeer
    {
        /// <inheritdoc/>
        protected override object? GetProviderCore(Type providerType) =>
            providerType == typeof(ISelectionProvider) ? selection : base.GetProviderCore(providerType);
    }

    /// <summary>A selectable item whose container is given.</summary>
    /// <param name="container">The container.</param>
    internal sealed class ItemPeer(ISelectionProvider container) : PlainPeer, ISelectionItemProvider
    {
        /// <inheritdoc/>
        public bool IsSelected => false;

        /// <inheritdoc/>
        public ISelectionProvider SelectionContainer => container;

        /// <inheritdoc/>
        public void AddToSelection()
        {
        }

        /// <inheritdoc/>
        public void RemoveFromSelection()
        {
        }

        /// <inheritdoc/>
        public void Select()
        {
        }
    }
}
