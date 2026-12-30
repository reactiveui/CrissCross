// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Runtime.CompilerServices;
using CrissCross.ControlRules;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Rotating loading ring.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(ProgressRing), "ProgressRing.bmp")]
[DebuggerDisplay("{ToString(),nq}")]
public partial class ProgressRing : System.Windows.Controls.Control
{
    /// <summary>Gets the arc end angle when indeterminate.</summary>
    public double IndeterminateAngle
    {
        get => (double)GetValue(IndeterminateAngleProperty);
    }

    /// <summary>Gets or sets background ring fill.</summary>
    public Brush CoverRingStroke
    {
        get => (Brush)GetValue(CoverRingStrokeProperty);
        set => SetValue(CoverRingStrokeProperty, value);
    }

    /// <summary>Re-draws end angle depending on <see cref="Progress"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void UpdateProgressAngle() => EngAngle = ProgressArc.EndAngle(Progress);

    /// <summary>The default and the change callback of <see cref="IsIndeterminate"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata IsIndeterminateMetadata() =>
        new(false, Callbacks.OnIsIndeterminateChanged);

    /// <summary>The default and the change callback of <see cref="IsActive"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata IsActiveMetadata() =>
        new(false, Callbacks.OnIsActiveChanged);

    /// <summary>The default and the change callback of <see cref="CoverRingStroke"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static FrameworkPropertyMetadata CoverRingStrokeMetadata() =>
        new(
            Brushes.Black,
            FrameworkPropertyMetadataOptions.AffectsRender
                | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender
                | FrameworkPropertyMetadataOptions.Inherits);

    /// <summary>The default and the change callback of <see cref="CoverRingVisibility"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata CoverRingVisibilityMetadata() =>
        new(System.Windows.Visibility.Visible);

    /// <summary>Contains dependency-property callbacks that must run after static field initialization.</summary>
    private static class Callbacks
    {
        /// <summary>Keeps <see cref="IsActive"/> synchronized with <see cref="IsIndeterminate"/>.</summary>
        /// <param name="dependencyObject">The progress ring.</param>
        /// <param name="e">The property-change data.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void OnIsIndeterminateChanged(
            DependencyObject dependencyObject,
            DependencyPropertyChangedEventArgs e) =>
            ((ProgressRing)dependencyObject).SetCurrentValue(IsActiveProperty, e.NewValue);

        /// <summary>Keeps <see cref="IsIndeterminate"/> synchronized with <see cref="IsActive"/>.</summary>
        /// <param name="dependencyObject">The progress ring.</param>
        /// <param name="e">The property-change data.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void OnIsActiveChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e) =>
            ((ProgressRing)dependencyObject).SetCurrentValue(IsIndeterminateProperty, e.NewValue);
    }
}
