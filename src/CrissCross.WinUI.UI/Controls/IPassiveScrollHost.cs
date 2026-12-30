// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The members of a viewer that the shared scrolling behaviour uses.</summary>
internal interface IPassiveScrollHost : IPassiveScrollViewer
{
    /// <summary>Gets the state of the viewer.</summary>
    ref PassiveScrollViewerState ScrollState { get; }

    /// <summary>Records which scroll bars are needed.</summary>
    /// <param name="vertical">The vertical scroll bar.</param>
    /// <param name="horizontal">The horizontal scroll bar.</param>
    void SetComputedScrollBarVisibility(Visibility vertical, Visibility horizontal);

    /// <summary>Reports that the view moved.</summary>
    /// <param name="e">The event data.</param>
    void RaiseScrollChanged(ScrollChangedEventArgs e);
}
