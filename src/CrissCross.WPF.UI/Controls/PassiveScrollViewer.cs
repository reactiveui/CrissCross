// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Input;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Leaves wheel input unhandled when another scroll viewer should receive it.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public class PassiveScrollViewer : ScrollViewer, IScrollSpillControl
{
    /// <summary>Identifies the <see cref="IsScrollSpillEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty IsScrollSpillEnabledProperty = DependencyProperty.Register(
        nameof(IsScrollSpillEnabled),
        typeof(bool),
        typeof(PassiveScrollViewer),
        new(true));

    /// <summary>Gets or sets a value indicating whether blocked inner scrolling should be propagated forward.</summary>
    public bool IsScrollSpillEnabled
    {
        get => (bool)GetValue(IsScrollSpillEnabledProperty);
        set => SetValue(IsScrollSpillEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Scrolls with the wheel unless the viewer cannot move or should pass the input to a parent.</summary>
    /// <param name="e">The wheel event data, including the direction of travel.</param>
    /// <exception cref="ArgumentNullException"><paramref name="e"/> is null.</exception>
    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);

        if (ScrollSpill.LeavesWheel(this, IsScrollSpillEnabled, e.Delta))
        {
            return;
        }

        base.OnMouseWheel(e);
    }
}
