// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Reports which button the user activated in a content dialog.</summary>
/// <param name="routedEvent">The button click event that carries these details.</param>
/// <param name="source">The dialog that raised the event.</param>
/// <seealso cref="RoutedEventArgs" />
[DebuggerDisplay("{ToString(),nq}")]
public class ContentDialogButtonClickEventArgs(RoutedEvent routedEvent, object source) : RoutedEventArgs(routedEvent, source)
{
    /// <summary>Gets the dialog button that raised the event: primary, secondary, or close.</summary>
    public required ContentDialogButton Button { get; init; }
}
