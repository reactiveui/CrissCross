// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using NativeImage = Microsoft.UI.Xaml.Controls.Image;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays a GIF with playback controls, an optional border and rounded corners.</summary>
/// <remarks>
/// To follow downloads, failures and playback, add handlers to the control with <see cref="AnimationBehavior"/>.
/// </remarks>
[TemplatePart(Name = ImagePartName, Type = typeof(NativeImage))]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class GifImage : Control
{
    /// <summary>Property for <see cref="Source"/>.</summary>
    public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
        nameof(Source),
        typeof(Uri),
        typeof(GifImage),
        new(null, OnPlaybackSettingChanged));

    /// <summary>Property for <see cref="Stretch"/>.</summary>
    public static readonly DependencyProperty StretchProperty = DependencyProperty.Register(
        nameof(Stretch),
        typeof(Stretch),
        typeof(GifImage),
        new(Stretch.Uniform));

    /// <summary>Property for <see cref="StretchDirection"/>.</summary>
    public static readonly DependencyProperty StretchDirectionProperty = DependencyProperty.Register(
        nameof(StretchDirection),
        typeof(StretchDirection),
        typeof(GifImage),
        new(StretchDirection.Both));

    /// <summary>Property for <see cref="InnerCornerRadius"/>. The control sets it.</summary>
    public static readonly DependencyProperty InnerCornerRadiusProperty = DependencyProperty.Register(
        nameof(InnerCornerRadius),
        typeof(CornerRadius),
        typeof(GifImage),
        new(default(CornerRadius)));

    /// <summary>Property for <see cref="RepeatBehavior"/>.</summary>
    public static readonly DependencyProperty RepeatBehaviorProperty = DependencyProperty.Register(
        nameof(RepeatBehavior),
        typeof(RepeatBehavior),
        typeof(GifImage),
        new(default(RepeatBehavior), OnPlaybackSettingChanged));

    /// <summary>Property for <see cref="AnimationSpeedRatio"/>.</summary>
    public static readonly DependencyProperty AnimationSpeedRatioProperty = DependencyProperty.Register(
        nameof(AnimationSpeedRatio),
        typeof(double?),
        typeof(GifImage),
        new(null, OnPlaybackSettingChanged));

    /// <summary>Property for <see cref="AnimationDuration"/>.</summary>
    public static readonly DependencyProperty AnimationDurationProperty = DependencyProperty.Register(
        nameof(AnimationDuration),
        typeof(Duration?),
        typeof(GifImage),
        new(null, OnPlaybackSettingChanged));

    /// <summary>Property for <see cref="AnimateInDesignMode"/>.</summary>
    public static readonly DependencyProperty AnimateInDesignModeProperty = DependencyProperty.Register(
        nameof(AnimateInDesignMode),
        typeof(bool),
        typeof(GifImage),
        new(false, OnPlaybackSettingChanged));

    /// <summary>Property for <see cref="AutoStart"/>.</summary>
    public static readonly DependencyProperty AutoStartProperty = DependencyProperty.Register(
        nameof(AutoStart),
        typeof(bool),
        typeof(GifImage),
        new(true, OnPlaybackSettingChanged));

    /// <summary>Property for <see cref="ResourceLimits"/>.</summary>
    public static readonly DependencyProperty ResourceLimitsProperty = DependencyProperty.Register(
        nameof(ResourceLimits),
        typeof(ControlResourceLimits),
        typeof(GifImage),
        new(null, OnPlaybackSettingChanged));

    /// <summary>The name of the image in the template.</summary>
    private const string ImagePartName = "PART_Image";

    /// <summary>Updates the inner radii when the border changes.</summary>
    private static readonly DependencyPropertyChangedCallback BorderShapeChanged = OnBorderShapeChanged;

    /// <summary>The values that change.</summary>
    private GifImageState _state;

    /// <summary>Initializes a new instance of the <see cref="GifImage"/> class.</summary>
    public GifImage()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(GifImage));
        _ = RegisterPropertyChangedCallback(CornerRadiusProperty, BorderShapeChanged);
        _ = RegisterPropertyChangedCallback(BorderThicknessProperty, BorderShapeChanged);
    }

    /// <summary>Gets or sets the file, application file or web address of the image.</summary>
    /// <value>The image URI, or null to clear the source.</value>
    /// <remarks>
    /// Use <c>ms-appx:///</c> for a file of the application. A relative address starts at the markup that holds the control.
    /// </remarks>
    public Uri? Source
    {
        get => (Uri?)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <summary>Gets the radii that round the image inside the border.</summary>
    public CornerRadius InnerCornerRadius
    {
        get => (CornerRadius)GetValue(InnerCornerRadiusProperty);
        private set => SetValue(InnerCornerRadiusProperty, value);
    }

    /// <summary>Subtracts half the border thickness from the outer radii.</summary>
    /// <param name="outer">The outer radii.</param>
    /// <param name="thickness">The border thickness. Each corner uses the side that starts at it, clockwise.</param>
    /// <returns>The inner radii in whole units. They are not below zero.</returns>
    internal static CornerRadius GetInnerCornerRadius(CornerRadius outer, Thickness thickness) =>
        new(
            GetInnerRadius(outer.TopLeft, thickness.Left),
            GetInnerRadius(outer.TopRight, thickness.Top),
            GetInnerRadius(outer.BottomRight, thickness.Right),
            GetInnerRadius(outer.BottomLeft, thickness.Bottom));

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _state = _state with { Image = GetTemplateChild(ImagePartName) as NativeImage };
        UpdateImage();
    }

    /// <summary>Subtracts half the border thickness from an outer radius.</summary>
    /// <param name="outer">The outer radius.</param>
    /// <param name="thickness">The border thickness.</param>
    /// <returns>The inner radius in whole units. It is not below zero.</returns>
    private static double GetInnerRadius(double outer, double thickness)
    {
        const double borderMidpointDivisor = 2.0;

        return Math.Max(0, Math.Round(outer - (thickness / borderMidpointDivisor)));
    }

    /// <summary>Updates the inner radii after the border changed.</summary>
    /// <param name="sender">The control.</param>
    /// <param name="property">The changed property.</param>
    private static void OnBorderShapeChanged(DependencyObject sender, DependencyProperty property)
    {
        var control = (GifImage)sender;
        control.InnerCornerRadius = GetInnerCornerRadius(control.CornerRadius, control.BorderThickness);
    }

    /// <summary>Passes a changed setting to the template image.</summary>
    /// <param name="d">The control.</param>
    /// <param name="e">The property change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnPlaybackSettingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((GifImage)d).UpdateImage();

    /// <summary>Copies the playback settings to the template image. Settings that did not change have no effect.</summary>
    private void UpdateImage()
    {
        if (_state.Image is null)
        {
            return;
        }

        AnimationBehavior.SetAnimateInDesignMode(_state.Image, AnimateInDesignMode);
        AnimationBehavior.SetAutoStart(_state.Image, AutoStart);
        AnimationBehavior.SetRepeatBehavior(_state.Image, RepeatBehavior);
        AnimationBehavior.SetAnimationSpeedRatio(_state.Image, AnimationSpeedRatio);
        AnimationBehavior.SetAnimationDuration(_state.Image, AnimationDuration);
        AnimationBehavior.SetResourceLimits(_state.Image, ResourceLimits);
        var source = UriLoader.Resolve(Source, BaseUri);
        if (AnimationBehavior.GetSourceUri(_state.Image) == source)
        {
            // The framework treats an equal address as a change, which would load the image again.
            return;
        }

        AnimationBehavior.SetSourceUri(_state.Image, source);
    }
}
