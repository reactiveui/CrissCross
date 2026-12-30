// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A <c>CommonToggleButtonBase</c> that lets the tests reach its protected members.</summary>
[DebuggerDisplay("ExposedCommonToggleButton: {Content}")]
public sealed class ExposedCommonToggleButton : CommonToggleButtonBase
{
    /// <summary>Initializes a new instance of the <see cref="ExposedCommonToggleButton"/> class with an embedded style.</summary>
    public ExposedCommonToggleButton()
        : base(typeof(BezelToggleButton).FullName!)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ExposedCommonToggleButton"/> class.</summary>
    /// <param name="styleName">The embedded style name.</param>
    public ExposedCommonToggleButton(string styleName)
        : base(styleName)
    {
    }

    /// <summary>Loads an embedded style.</summary>
    /// <param name="styleName">The embedded style name.</param>
    /// <returns>The style, or null.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Style? ExposedControlStyle(string styleName) => ControlStyle(styleName);

    /// <summary>Handles losing the focus.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnLostFocus() => OnLostFocus(new(LostFocusEvent));

    /// <summary>Handles the pointer arriving.</summary>
    /// <param name="args">The event.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnMouseEnter(MouseEventArgs args) => OnMouseEnter(args);

    /// <summary>Handles the pointer leaving.</summary>
    /// <param name="args">The event.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnMouseLeave(MouseEventArgs args) => OnMouseLeave(args);

    /// <summary>Asks whether a property is written out.</summary>
    /// <param name="property">The property.</param>
    /// <returns>True when it is.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool ExposedShouldSerialize(DependencyProperty property) => ShouldSerializeProperty(property);
}
