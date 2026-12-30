// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using AvaloniaWindow = Avalonia.Controls.Window;
using WindowState = Avalonia.Controls.WindowState;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the windows pattern forwarding tests share.</summary>
[SupportedOSPlatform("windows")]
internal static class WindowsPatternForwardingFixtures
{
    /// <summary>The number set through the native side.</summary>
    internal const double NativeNumber = 7;

    /// <summary>The percentage scrolled to through the native side.</summary>
    internal const double NativePercent = 25;

    /// <summary>The native invoke identifier.</summary>
    internal const int InvokePatternId = 10_000;

    /// <summary>The native selection identifier.</summary>
    internal const int SelectionPatternId = 10_001;

    /// <summary>The native value identifier.</summary>
    internal const int ValuePatternId = 10_002;

    /// <summary>The native range value identifier.</summary>
    internal const int RangeValuePatternId = 10_003;

    /// <summary>The native scroll identifier.</summary>
    internal const int ScrollPatternId = 10_004;

    /// <summary>The native expand and collapse identifier.</summary>
    internal const int ExpandCollapsePatternId = 10_005;

    /// <summary>The native window identifier.</summary>
    internal const int WindowPatternId = 10_009;

    /// <summary>The native selection item identifier.</summary>
    internal const int SelectionItemPatternId = 10_010;

    /// <summary>The native toggle identifier.</summary>
    internal const int TogglePatternId = 10_015;

    /// <summary>The native scroll item identifier.</summary>
    internal const int ScrollItemPatternId = 10_017;

    /// <summary>A pattern that no control offers.</summary>
    internal const int UnknownPatternId = 1;

    /// <summary>A selection provider that no peer offers.</summary>
    internal sealed class DetachedSelection : ISelectionProvider
    {
        /// <inheritdoc/>
        public bool CanSelectMultiple => false;

        /// <inheritdoc/>
        public bool IsSelectionRequired => false;

        /// <inheritdoc/>
        public IReadOnlyList<AutomationPeer> GetSelection() => [];
    }

    /// <summary>A peer that offers every pattern and records what it is asked to do.</summary>
    /// <param name="owner">The control the peer describes.</param>
    internal sealed class EveryPatternPeer(global::Avalonia.Controls.Control owner) : ControlAutomationPeer(owner),
        IInvokeProvider, ISelectionProvider, IValueProvider, IRangeValueProvider, IScrollProvider,
        IExpandCollapseProvider, ISelectionItemProvider, IToggleProvider
    {
        /// <summary>The smallest value.</summary>
        internal const double Low = 1;

        /// <summary>The largest value.</summary>
        internal const double High = 100;

        /// <summary>The small step.</summary>
        internal const double Small = 2;

        /// <summary>The large step.</summary>
        internal const double Large = 10;

        /// <inheritdoc/>
        public bool CanSelectMultiple => true;

        /// <inheritdoc/>
        public bool IsSelectionRequired => true;

        /// <inheritdoc/>
        public bool IsReadOnly => true;

        /// <inheritdoc/>
        string? IValueProvider.Value => ValueText;

        /// <inheritdoc/>
        double IRangeValueProvider.Value => RangeNumber;

        /// <inheritdoc/>
        public double Minimum => Low;

        /// <inheritdoc/>
        public double Maximum => High;

        /// <inheritdoc/>
        public double SmallChange => Small;

        /// <inheritdoc/>
        public double LargeChange => Large;

        /// <inheritdoc/>
        public bool HorizontallyScrollable => true;

        /// <inheritdoc/>
        public bool VerticallyScrollable => false;

        /// <inheritdoc/>
        public double HorizontalScrollPercent { get; private set; }

        /// <inheritdoc/>
        public double VerticalScrollPercent { get; private set; }

        /// <inheritdoc/>
        public double HorizontalViewSize => Low;

        /// <inheritdoc/>
        public double VerticalViewSize => High;

        /// <inheritdoc/>
        public ExpandCollapseState ExpandCollapseState { get; private set; }

        /// <inheritdoc/>
        public bool ShowsMenu => false;

        /// <inheritdoc/>
        public bool IsSelected => true;

        /// <inheritdoc/>
        public ISelectionProvider? SelectionContainer => Container;

        /// <inheritdoc/>
        public ToggleState ToggleState => ToggleState.On;

        /// <summary>Gets the actions asked for.</summary>
        internal List<string> Calls { get; } = [];

        /// <summary>Gets the text set.</summary>
        internal string? ValueText { get; private set; }

        /// <summary>Gets the amounts last scrolled by.</summary>
        internal Drawn<ScrollAmount, ScrollAmount> Scrolled { get; private set; }

        /// <summary>Gets or sets the selection container.</summary>
        internal ISelectionProvider? Container { get; set; }

        /// <summary>Gets or sets the number set.</summary>
        private double RangeNumber { get; set; }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Invoke() => Calls.Add(nameof(Invoke));

        /// <inheritdoc/>
        public IReadOnlyList<AutomationPeer> GetSelection() => [this];

        /// <inheritdoc/>
        public void SetValue(string? value) => ValueText = value;

        /// <inheritdoc/>
        public void SetValue(double value) => RangeNumber = value;

        /// <inheritdoc/>
        public void Scroll(ScrollAmount horizontalAmount, ScrollAmount verticalAmount) => Scrolled = new(horizontalAmount, verticalAmount);

        /// <inheritdoc/>
        public void SetScrollPercent(double horizontalPercent, double verticalPercent)
        {
            HorizontalScrollPercent = horizontalPercent;
            VerticalScrollPercent = verticalPercent;
        }

        /// <inheritdoc/>
        public void Expand()
        {
            Calls.Add(nameof(Expand));
            ExpandCollapseState = ExpandCollapseState.Expanded;
        }

        /// <inheritdoc/>
        public void Collapse()
        {
            Calls.Add(nameof(Collapse));
            ExpandCollapseState = ExpandCollapseState.Collapsed;
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Select() => Calls.Add(nameof(Select));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void AddToSelection() => Calls.Add(nameof(AddToSelection));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void RemoveFromSelection() => Calls.Add(nameof(RemoveFromSelection));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Toggle() => Calls.Add(nameof(Toggle));
    }
}
