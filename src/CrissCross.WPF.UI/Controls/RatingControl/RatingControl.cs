// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows a star rating and lets the user choose it with the pointer or arrow keys.</summary>
/// <remarks>
/// A template with a <c>PART_StarsPanel</c> panel gets <see cref="MaxRating"/> stars. A template with the numbered
/// <c>PART_Star1</c> to <c>PART_Star5</c> parts shows at most those five.
/// </remarks>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(RatingControl), "RatingControl.bmp")]
[TemplatePart(Name = "PART_StarsPanel", Type = typeof(System.Windows.Controls.Panel))]
[TemplatePart(Name = "PART_Star1", Type = typeof(SymbolIcon))]
[TemplatePart(Name = "PART_Star2", Type = typeof(SymbolIcon))]
[TemplatePart(Name = "PART_Star3", Type = typeof(SymbolIcon))]
[TemplatePart(Name = "PART_Star4", Type = typeof(SymbolIcon))]
[TemplatePart(Name = "PART_Star5", Type = typeof(SymbolIcon))]
[DebuggerDisplay("{ToString(),nq}")]
public class RatingControl : System.Windows.Controls.ContentControl
{
    /// <summary>Property for <see cref="Value"/>.</summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double),
        typeof(RatingControl),
        new(0.0D, OnValuePropertyChanged, CoerceValueToStars));

    /// <summary>Property for <see cref="MaxRating"/>.</summary>
    public static readonly DependencyProperty MaxRatingProperty = DependencyProperty.Register(
        nameof(MaxRating),
        typeof(int),
        typeof(RatingControl),
        new(DefaultStarCount, OnMaxRatingPropertyChanged, static (_, baseValue) => RatingScale.StarCount((int)baseValue)));

    /// <summary>Property for <see cref="HalfStarEnabled"/>.</summary>
    public static readonly DependencyProperty HalfStarEnabledProperty = DependencyProperty.Register(
        nameof(HalfStarEnabled),
        typeof(bool),
        typeof(RatingControl),
        new(true));

    /// <summary>Routed event for <see cref="ValueChanged"/>.</summary>
    public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent(
        nameof(ValueChanged),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(RatingControl));

    /// <summary>Provides the number of stars a new control shows.</summary>
    private const int DefaultStarCount = 5;

    /// <summary>The lower limit, which represents no selected stars.</summary>
    private const double MinValue = 0.0D;

    /// <summary>The symbol used for empty and fully filled stars.</summary>
    private const SymbolRegular StarSymbol = SymbolRegular.Star28;

    /// <summary>The symbol used for a half-filled star.</summary>
    private const SymbolRegular StarHalfSymbol = SymbolRegular.StarHalf28;

    /// <summary>The numbered stars of the current template. A missing part leaves a null entry.</summary>
    private readonly SymbolIcon?[] _numberedStars = new SymbolIcon?[DefaultStarCount];

    /// <summary>The stars the control created in the current template's panel.</summary>
    private readonly List<SymbolIcon> _panelStars = [];

    /// <summary>The values that change while the instance is in use.</summary>
    private RatingControlState _state;

    /// <summary>Occurs when the rating changes to a different value.</summary>
    public event EventHandler<RoutedEventArgs> ValueChanged
    {
        add => AddHandler(ValueChangedEvent, value);
        remove => RemoveHandler(ValueChangedEvent, value);
    }

    /// <summary>Describes how much of one star is filled.</summary>
    private enum StarValue
    {
        /// <summary>Represents the Empty value.</summary>
        Empty = 0,

        /// <summary>Represents the HalfFilled value.</summary>
        HalfFilled = 1,

        /// <summary>Represents the Filled value.</summary>
        Filled = 2,
    }

    /// <summary>Gets or sets the rating. The control clamps it to the range from zero to <see cref="MaxRating"/>.</summary>
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the number of stars, which is also the highest rating. It is at least one.</summary>
    public int MaxRating
    {
        get => (int)GetValue(MaxRatingProperty);
        set => SetValue(MaxRatingProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the user can select half stars.</summary>
    public bool HalfStarEnabled
    {
        get => (bool)GetValue(HalfStarEnabledProperty);
        set => SetValue(HalfStarEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Is called when Template is changed.</summary>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        var starsPanel = GetTemplateChild("PART_StarsPanel") as System.Windows.Controls.Panel;
        _state = _state with { StarsPanel = starsPanel };
        for (var index = 0; index < _numberedStars.Length; index++)
        {
            _numberedStars[index] = GetTemplateChild($"PART_Star{index + 1}") as SymbolIcon;
        }

        BuildStars();
    }

    /// <summary>Previews the stars under a pointer that moves with the left button up, without committing a rating.</summary>
    /// <param name="control">The rating control.</param>
    /// <param name="leftButton">The state of the left button.</param>
    /// <param name="offsetPercentage">The pointer offset as a percentage of the control width.</param>
    internal static void Hover(RatingControl control, MouseButtonState leftButton, double offsetPercentage)
    {
        if (leftButton == MouseButtonState.Pressed)
        {
            return;
        }

        control.SetStarsPresence(RatingUnits(offsetPercentage, control.MaxRating, control.HalfStarEnabled));
    }

    /// <summary>Commits the rating under a pointer whose left button is down.</summary>
    /// <param name="control">The rating control.</param>
    /// <param name="leftButton">The state of the left button.</param>
    /// <param name="offsetPercentage">The click offset as a percentage of the control width.</param>
    internal static void Press(RatingControl control, MouseButtonState leftButton, double offsetPercentage)
    {
        if (leftButton != MouseButtonState.Pressed)
        {
            return;
        }

        control.Value = RatingUnits(offsetPercentage, control.MaxRating, control.HalfStarEnabled) / (double)RatingScale.UnitsPerStar;
    }

    /// <summary>Converts a position across the control into selectable rating units.</summary>
    /// <param name="offsetPercentage">The horizontal position as a percentage of the width.</param>
    /// <param name="maxRating">The number of stars.</param>
    /// <param name="halfStars">Whether half stars can be picked.</param>
    /// <returns>The count in half-star units, from zero to two for each star.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int RatingUnits(double offsetPercentage, int maxRating, bool halfStars) =>
        RatingScale.Units(offsetPercentage, maxRating, halfStars);

    /// <summary>Is called when <see cref="Value" /> changes.</summary>
    /// <param name="oldValue">The prior rating used to decide whether to raise the change event.</param>
    protected virtual void OnValueChanged(double oldValue)
    {
        if (!DoubleComparison.AreClose(Value, oldValue))
        {
            RaiseEvent(new(ValueChangedEvent));
        }

        UpdateStarsFromValue();
    }

    /// <summary>Is called when mouse is moved away from the control.</summary>
    /// <param name="e">The <see cref="T:System.Windows.Input.MouseEventArgs" /> that contains the event data.</param>
    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);

        UpdateStarsFromValue();
    }

    /// <summary>Is called when mouse is moved around the control.</summary>
    /// <param name="e">The <see cref="T:System.Windows.Input.MouseEventArgs" /> that contains the event data.</param>
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (e is null)
        {
            return;
        }

        Hover(this, e.LeftButton, RatingScale.Percentage(e.GetPosition(this).X, ActualWidth));
    }

    /// <summary>Is called when mouse is cliked down.</summary>
    /// <param name="e">The <see cref="T:System.Windows.Input.MouseButtonEventArgs" /> that contains the event data.
    /// This event data reports details about the mouse button that was pressed and the handled state.</param>
    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        base.OnMouseDown(e);
        if (e is null)
        {
            return;
        }

        Press(this, e.LeftButton, RatingScale.Percentage(e.GetPosition(this).X, ActualWidth));
    }

    /// <summary>Is called after lifting a keyboard key.</summary>
    /// <param name="e">The <see cref="T:System.Windows.Input.KeyEventArgs" /> that contains the event data.</param>
    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);
        if (e is null)
        {
            return;
        }

        var direction = e.Key switch
        {
            Key.Right or Key.Up => 1,
            Key.Left or Key.Down => -1,
            _ => 0,
        };
        var next = RatingScale.Step(Value, direction, MaxRating, HalfStarEnabled);

        // A key that cannot move the rating writes nothing, so a one-way binding on the value survives it.
        if (DoubleComparison.AreClose(next, Value))
        {
            return;
        }

        Value = next;
    }

    /// <summary>Passes the prior rating to the control so it can validate the new one and refresh its stars.</summary>
    /// <param name="d">The rating control whose value changed.</param>
    /// <param name="e">The old and new property values.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((RatingControl)d).OnValueChanged((double)e.OldValue);

    /// <summary>Keeps the rating between no stars and all the stars.</summary>
    /// <param name="d">The rating control.</param>
    /// <param name="baseValue">The requested rating.</param>
    /// <returns>The rating to use.</returns>
    private static object CoerceValueToStars(DependencyObject d, object baseValue)
    {
        var value = (double)baseValue;
        var limited = RatingScale.Limit(value, ((RatingControl)d).MaxRating);
        return value >= MinValue && value <= limited ? baseValue : limited;
    }

    /// <summary>Updates the glyph and fill of one template star, if present.</summary>
    /// <param name="star">The star.</param>
    /// <param name="starValue">The requested empty, half-filled or filled state.</param>
    private static void UpdateStar(SymbolIcon? star, StarValue starValue)
    {
        if (star is null)
        {
            return;
        }

        // Every pointer move comes through here, and writing either property boxes its value even when it is unchanged.
        var filled = starValue == StarValue.Filled;
        if (star.Filled != filled)
        {
            star.Filled = filled;
        }

        var symbol = starValue == StarValue.HalfFilled ? StarHalfSymbol : StarSymbol;
        if (star.Symbol == symbol)
        {
            return;
        }

        star.Symbol = symbol;
    }

    /// <summary>Applies a new number of stars to the rating and the template.</summary>
    /// <param name="d">The rating control.</param>
    /// <param name="e">The old and new property values.</param>
    private static void OnMaxRatingPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (RatingControl)d;
        control.CoerceValue(ValueProperty);
        control.BuildStars();
    }

    /// <summary>Fills the template's panel with stars, or hides the numbered stars past the maximum.</summary>
    private void BuildStars()
    {
        var count = MaxRating;
        _panelStars.Clear();
        if (_state.StarsPanel is null)
        {
            for (var index = 0; index < _numberedStars.Length; index++)
            {
                _numberedStars[index]?.Visibility = index < count ? Visibility.Visible : Visibility.Collapsed;
            }
        }
        else
        {
            _state.StarsPanel.Children.Clear();
            for (var index = 0; index < count; index++)
            {
                SymbolIcon star = new() { Symbol = StarSymbol };
                _ = star.SetBinding(SymbolIcon.FontSizeProperty, new System.Windows.Data.Binding(nameof(FontSize)) { Source = this });
                _ = star.SetBinding(SymbolIcon.ForegroundProperty, new System.Windows.Data.Binding(nameof(Foreground)) { Source = this });
                _panelStars.Add(star);
                _ = _state.StarsPanel.Children.Add(star);
            }
        }

        UpdateStarsFromValue();
    }

    /// <summary>Shows the committed rating instead of the current pointer preview.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateStarsFromValue() =>
        SetStarsPresence(RatingUnits(RatingScale.Percentage(Value, MaxRating), MaxRating, HalfStarEnabled));

    /// <summary>Fills the stars up to the given count of half-star units.</summary>
    /// <param name="units">The number of half-star units to show.</param>
    private void SetStarsPresence(int units)
    {
        var count = _state.StarsPanel is null ? _numberedStars.Length : _panelStars.Count;
        for (var starIndex = 0; starIndex < count; starIndex++)
        {
            var filledThreshold = (starIndex + 1) * RatingScale.UnitsPerStar;
            var starValue = StarValue.Empty;
            if (units >= filledThreshold)
            {
                starValue = StarValue.Filled;
            }
            else if (units == filledThreshold - 1)
            {
                starValue = StarValue.HalfFilled;
            }

            UpdateStar(_state.StarsPanel is null ? _numberedStars[starIndex] : _panelStars[starIndex], starValue);
        }
    }
}
