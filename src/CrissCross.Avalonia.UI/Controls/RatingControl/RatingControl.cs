// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Shows a rating as a row of stars. The user can change the rating with the pointer.</summary>
[System.Diagnostics.DebuggerDisplay("RatingControl: {Value}")]
public class RatingControl : TemplatedControl
{
    /// <summary>Property for <see cref="Value"/>.</summary>
    public static readonly StyledProperty<double> ValueProperty = AvaloniaProperty.Register<RatingControl, double>(
        nameof(Value),
        coerce: static (control, value) => CoerceRating(value, ((RatingControl)control).MaxRating));

    /// <summary>Property for <see cref="MaxRating"/>.</summary>
    public static readonly StyledProperty<int> MaxRatingProperty = AvaloniaProperty.Register<RatingControl, int>(
        nameof(MaxRating),
        5,
        coerce: static (_, value) => RatingScale.StarCount(value));

    /// <summary>Property for <see cref="HalfStarEnabled"/>.</summary>
    public static readonly StyledProperty<bool> HalfStarEnabledProperty = AvaloniaProperty.Register<
        RatingControl,
        bool
    >(nameof(HalfStarEnabled), true);

    /// <summary>Property for <see cref="StarSize"/>.</summary>
    public static readonly StyledProperty<double> StarSizeProperty = AvaloniaProperty.Register<RatingControl, double>(
        nameof(StarSize),
        24.0);

    /// <summary>Property for <see cref="StarSpacing"/>.</summary>
    public static readonly StyledProperty<double> StarSpacingProperty = AvaloniaProperty.Register<
        RatingControl,
        double
    >(nameof(StarSpacing), 4.0);

    /// <summary>Property for <see cref="FilledBrush"/>.</summary>
    public static readonly StyledProperty<IBrush> FilledBrushProperty = AvaloniaProperty.Register<
        RatingControl,
        IBrush
    >(nameof(FilledBrush), Brushes.Gold);

    /// <summary>Property for <see cref="UnfilledBrush"/>.</summary>
    public static readonly StyledProperty<IBrush> UnfilledBrushProperty = AvaloniaProperty.Register<
        RatingControl,
        IBrush
    >(nameof(UnfilledBrush), Brushes.Gray);

    /// <summary>Property for <see cref="IsReadOnly"/>.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<RatingControl, bool>(
        nameof(IsReadOnly),
        false);

    /// <summary>The outline of a star, shared by every star.</summary>
    private static readonly Geometry Star = Geometry.Parse("M 12,0 L 15,9 L 24,9 L 17,15 L 20,24 L 12,18 L 4,24 L 7,15 L 0,9 L 9,9 Z");

    /// <summary>The template part.</summary>
    private RatingControlState _state;

    /// <summary>Initializes static members of the <see cref="RatingControl"/> class. The control takes the focus, for the arrow keys.</summary>
    static RatingControl() => FocusableProperty.OverrideDefaultValue<RatingControl>(true);

    /// <summary>Gets or sets the rating, in stars. The default is 0. The property setter limits the value to the range from 0 to <see cref="MaxRating"/>.</summary>
    public double Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the highest rating, which is also the number of stars. The default is 5.</summary>
    public int MaxRating
    {
        get => GetValue(MaxRatingProperty);
        set => SetValue(MaxRatingProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether half of a star can be selected. The default is <see langword="true"/>.</summary>
    public bool HalfStarEnabled
    {
        get => GetValue(HalfStarEnabledProperty);
        set => SetValue(HalfStarEnabledProperty, value);
    }

    /// <summary>Gets or sets the width and height of each star, in device-independent pixels. The default is 24.</summary>
    public double StarSize
    {
        get => GetValue(StarSizeProperty);
        set => SetValue(StarSizeProperty, value);
    }

    /// <summary>Gets or sets the space after each star, in device-independent pixels. The default is 4.</summary>
    public double StarSpacing
    {
        get => GetValue(StarSpacingProperty);
        set => SetValue(StarSpacingProperty, value);
    }

    /// <summary>Gets or sets the brush for the filled part of the stars. The default is gold.</summary>
    public IBrush FilledBrush
    {
        get => GetValue(FilledBrushProperty);
        set => SetValue(FilledBrushProperty, value);
    }

    /// <summary>Gets or sets the brush for the unfilled part of the stars. The default is gray.</summary>
    public IBrush UnfilledBrush
    {
        get => GetValue(UnfilledBrushProperty);
        set => SetValue(UnfilledBrushProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether pointer input is ignored. The default is <see langword="false"/>.</summary>
    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>Works out the rating at a position. A half star counts once the pointer is a fifth of the way into it.</summary>
    /// <param name="position">The distance from the left edge of the first star.</param>
    /// <param name="starWidth">The width of a star and the space after it.</param>
    /// <param name="starCount">The number of stars.</param>
    /// <param name="allowHalves">Whether half stars can be chosen.</param>
    /// <returns>The rating, from zero to the number of stars.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double GetRating(double position, double starWidth, int starCount, bool allowHalves) =>
        RatingScale.Units(RatingScale.Percentage(position, starWidth * starCount), starCount, allowHalves) / (double)RatingScale.UnitsPerStar;

    /// <summary>Keeps a rating between zero and the largest one.</summary>
    /// <param name="value">The requested rating.</param>
    /// <param name="largest">The largest rating.</param>
    /// <returns>The rating to use.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double CoerceRating(double value, int largest) =>
        RatingScale.Limit(value, largest);

    /// <summary>Gets the clip that shows the left part of a star.</summary>
    /// <param name="current">The clip the star has, or <see langword="null"/>.</param>
    /// <param name="width">The width to show.</param>
    /// <param name="height">The height of the star.</param>
    /// <returns>The current clip when it already shows that part; otherwise a new one.</returns>
    internal static Geometry ClipFor(Geometry? current, double width, double height)
    {
        var shown = new Rect(0, 0, width, height);
        return current is RectangleGeometry clip && clip.Rect == shown ? clip : new RectangleGeometry(shown);
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);

        base.OnApplyTemplate(e);

        _state = new(e.NameScope.Find<global::Avalonia.Controls.StackPanel>("PART_StarsPanel"));
        CreateStars();
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentExceptionHelper.ThrowIfNull(change);

        base.OnPropertyChanged(change);

        if (change.Property == MaxRatingProperty)
        {
            CoerceValue(ValueProperty);
        }

        if (change.Property == ValueProperty)
        {
            UpdateFill();
        }
        else if (change.Property == MaxRatingProperty
            || change.Property == FilledBrushProperty
            || change.Property == UnfilledBrushProperty
            || change.Property == StarSizeProperty
            || change.Property == StarSpacingProperty)
        {
            CreateStars();
        }
    }

    /// <inheritdoc/>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);

        base.OnPointerPressed(e);

        if (IsReadOnly || _state.StarsPanel is not { } panel)
        {
            return;
        }

        SetCurrentValue(ValueProperty, GetRating(e.GetPosition(panel).X, StarSize + StarSpacing, MaxRating, HalfStarEnabled));
    }

    /// <inheritdoc/>
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);

        base.OnPointerMoved(e);

        if (IsReadOnly || _state.StarsPanel is not { } panel || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        SetCurrentValue(ValueProperty, GetRating(e.GetPosition(panel).X, StarSize + StarSpacing, MaxRating, HalfStarEnabled));
    }

    /// <inheritdoc/>
    protected override void OnKeyUp(KeyEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);

        base.OnKeyUp(e);

        var direction = e.Key switch
        {
            Key.Right or Key.Up => 1,
            Key.Left or Key.Down => -1,
            _ => 0,
        };
        if (IsReadOnly || direction == 0)
        {
            return;
        }

        SetCurrentValue(ValueProperty, RatingScale.Step(Value, direction, MaxRating, HalfStarEnabled));
        e.Handled = true;
    }

    /// <summary>Creates every star again, after a change to their number, size or colors.</summary>
    private void CreateStars()
    {
        if (_state.StarsPanel is not { } panel)
        {
            return;
        }

        panel.Children.Clear();
        for (var i = 0; i < MaxRating; i++)
        {
            panel.Children.Add(new global::Avalonia.Controls.Grid
            {
                Width = StarSize,
                Height = StarSize,
                Margin = new(0, 0, StarSpacing, 0),
                Children = { CreateStar(UnfilledBrush), CreateStar(FilledBrush) },
            });
        }

        UpdateFill();
    }

    /// <summary>Shows as much of each filled star as the rating covers.</summary>
    private void UpdateFill()
    {
        if (_state.StarsPanel is not { } panel)
        {
            return;
        }

        for (var i = 0; i < panel.Children.Count; i++)
        {
            var filled = ((global::Avalonia.Controls.Grid)panel.Children[i]).Children[^1];
            var fraction = Math.Clamp(Value - i, 0, 1);
            filled.IsVisible = fraction > 0;

            // Every change of rating passes here, so a star keeps the clip it has when the part shown is the same.
            filled.Clip = fraction < 1 ? ClipFor(filled.Clip, StarSize * fraction, StarSize) : null;
        }
    }

    /// <summary>Creates a five-pointed star.</summary>
    /// <param name="fill">The color of the star.</param>
    /// <returns>The star.</returns>
    private global::Avalonia.Controls.Shapes.Path CreateStar(IBrush fill) =>
        new() { Data = Star, Fill = fill, Stretch = Stretch.Uniform, Width = StarSize, Height = StarSize };
}
