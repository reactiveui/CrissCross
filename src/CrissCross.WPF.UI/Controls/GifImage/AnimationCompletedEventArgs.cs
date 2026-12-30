// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents AnimationCompletedEventArgs.</summary>
/// <param name="source">The source.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="AnimationCompletedEventArgs"/> class.
/// </remarks>
/// <seealso cref="System.Windows.RoutedEventArgs" />
[DebuggerDisplay("{ToString(),nq}")]
public class AnimationCompletedEventArgs(object source) : RoutedEventArgs(AnimationBehavior.AnimationCompletedEvent, source)
{
}
