// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows a star rating and lets the user choose it with the pointer or arrow keys.</summary>
[TemplatePart(Name = StarsContainerPart, Type = typeof(Panel))]
[TemplatePart(Name = "PART_Star1", Type = typeof(SymbolIcon))]
[TemplatePart(Name = "PART_Star2", Type = typeof(SymbolIcon))]
[TemplatePart(Name = "PART_Star3", Type = typeof(SymbolIcon))]
[TemplatePart(Name = "PART_Star4", Type = typeof(SymbolIcon))]
[TemplatePart(Name = "PART_Star5", Type = typeof(SymbolIcon))]
[TemplateVisualState(Name = "HasContent", GroupName = "ContentStates")]
[TemplateVisualState(Name = "NoContent", GroupName = "ContentStates")]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class RatingControl : ContentControl
{
    /// <summary>Property for <see cref="Value"/>.</summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double),
        typeof(RatingControl),
        new(0D, static (d, e) => ((RatingControl)d).OnValueChanged((double)e.OldValue)));

    /// <summary>Property for <see cref="MaxRating"/>.</summary>
    public static readonly DependencyProperty MaxRatingProperty = DependencyProperty.Register(
        nameof(MaxRating),
        typeof(int),
        typeof(RatingControl),
        new(DefaultMaxRating, static (d, _) => ((RatingControl)d).OnMaxRatingChanged()));

    /// <summary>Property for <see cref="HalfStarEnabled"/>.</summary>
    public static readonly DependencyProperty HalfStarEnabledProperty = DependencyProperty.Register(
        nameof(HalfStarEnabled),
        typeof(bool),
        typeof(RatingControl),
        new(true, static (d, _) => ((RatingControl)d).UpdateStarsFromValue()));

    /// <summary>The name of the panel that holds the stars.</summary>
    private const string StarsContainerPart = "StarsContainer";

    /// <summary>The number of stars in the template.</summary>
    private const int DefaultMaxRating = 5;

    /// <summary>The number of selectable rating units per star.</summary>
    private const int UnitsPerStar = 2;

    /// <summary>The rating of half a star.</summary>
    private const double HalfStarValue = 0.5D;

    /// <summary>The percentage of the full width.</summary>
    private const double PercentageScale = 100D;

    /// <summary>The stars of the current template.</summary>
    private readonly List<SymbolIcon> _stars = [];

    /// <summary>The values that change.</summary>
    private RatingControlState _state;

    /// <summary>Initializes a new instance of the <see cref="RatingControl"/> class.</summary>
    public RatingControl()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(RatingControl));
        IsEnabledChanged += (_, _) => UpdateStates();
    }

    /// <summary>Occurs when the rating changes to a different value.</summary>
    public event EventHandler<RoutedEventArgs>? ValueChanged;

    /// <summary>Gets or sets the rating. The control clamps it to the range from zero to <see cref="MaxRating"/>.</summary>
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the number of stars, which is also the highest rating.</summary>
    /// <value>The number of stars. The default is 5. The control shows at least one star.</value>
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

    /// <summary>Gets the number of stars to show.</summary>
    private int StarCount => CrissCross.ControlRules.RatingScale.StarCount(MaxRating);

    /// <summary>Gets the element that pointer positions are measured in.</summary>
    private FrameworkElement PointerArea => _state.StarsContainer is null ? this : _state.StarsContainer;

    /// <summary>Converts a position across the stars into rating units.</summary>
    /// <param name="percentage">The horizontal position as a percentage of the width.</param>
    /// <param name="starCount">The number of stars.</param>
    /// <param name="isHalfStarEnabled">Whether half stars can be selected.</param>
    /// <returns>The number of half stars. It is even when half stars are disabled.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int GetUnits(double percentage, int starCount, bool isHalfStarEnabled) =>
        RatingScale.Units(percentage, starCount, isHalfStarEnabled);

    /// <summary>Selects the symbol of a star.</summary>
    /// <param name="index">The zero-based position of the star.</param>
    /// <param name="units">The rating in half stars.</param>
    /// <returns>The symbol, and whether it is filled.</returns>
    internal static StarGlyph GetStar(int index, int units)
    {
        var filledUnits = (index + 1) * UnitsPerStar;
        return units == filledUnits - 1
            ? new(SymbolRegular.StarHalf28, false)
            : new(SymbolRegular.Star28, units >= filledUnits);
    }

    /// <summary>Converts a position across the stars into rating units.</summary>
    /// <param name="x">The horizontal position within the stars.</param>
    /// <param name="width">The width of the stars.</param>
    /// <param name="starCount">The number of stars.</param>
    /// <param name="isHalfStarEnabled">Whether half stars can be selected.</param>
    /// <returns>The number of half stars, or zero when the stars have no width.</returns>
    internal static int GetUnitsAt(double x, double width, int starCount, bool isHalfStarEnabled) =>
        width <= 0D ? 0 : GetUnits(x * PercentageScale / width, starCount, isHalfStarEnabled);

    /// <summary>Gets how far an arrow key changes the rating.</summary>
    /// <param name="key">The released key.</param>
    /// <param name="isHalfStarEnabled">Whether half stars can be selected.</param>
    /// <returns>The change, or zero for a key that is not an arrow.</returns>
    internal static double GetKeyStep(VirtualKey key, bool isHalfStarEnabled)
    {
        var direction = key switch
        {
            VirtualKey.Right or VirtualKey.Up => 1D,
            VirtualKey.Left or VirtualKey.Down => -1D,
            _ => 0D,
        };
        return direction * (isHalfStarEnabled ? HalfStarValue : 1D);
    }

    /// <summary>Shows the committed rating after the pointer leaves.</summary>
    /// <param name="control">The rating control.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Leave(RatingControl control) => control.UpdateStarsFromValue();

    /// <summary>Previews the rating under a pointer whose left button is up.</summary>
    /// <typeparam name="TPointer">The type of what the position is read from.</typeparam>
    /// <param name="control">The rating control.</param>
    /// <param name="isLeftButton">Whether the left button is pressed.</param>
    /// <param name="pointer">What <paramref name="getPosition"/> reads, passed on so that it captures nothing.</param>
    /// <param name="getPosition">Gets the horizontal position of the pointer within an element.</param>
    internal static void Hover<TPointer>(RatingControl control, bool isLeftButton, TPointer pointer, Func<TPointer, UIElement, double> getPosition)
    {
        if (isLeftButton)
        {
            return;
        }

        var area = control.PointerArea;
        control.ShowUnits(GetUnitsAt(getPosition(pointer, area), area.ActualWidth, control.StarCount, control.HalfStarEnabled));
    }

    /// <summary>Commits the rating under a pointer whose left button is down.</summary>
    /// <typeparam name="TPointer">The type of what the position is read from.</typeparam>
    /// <param name="control">The rating control.</param>
    /// <param name="isLeftButton">Whether the left button is pressed.</param>
    /// <param name="pointer">What <paramref name="getPosition"/> reads, passed on so that it captures nothing.</param>
    /// <param name="getPosition">Gets the horizontal position of the pointer within an element.</param>
    /// <returns>Whether the press was used.</returns>
    internal static bool Press<TPointer>(RatingControl control, bool isLeftButton, TPointer pointer, Func<TPointer, UIElement, double> getPosition)
    {
        if (!isLeftButton)
        {
            return false;
        }

        _ = control.Focus(FocusState.Pointer);
        var area = control.PointerArea;
        control.Value = GetUnitsAt(getPosition(pointer, area), area.ActualWidth, control.StarCount, control.HalfStarEnabled) / (double)UnitsPerStar;
        return true;
    }

    /// <summary>Changes the rating by one step for an arrow key.</summary>
    /// <param name="control">The rating control.</param>
    /// <param name="key">The released key.</param>
    /// <returns>Whether the key was used.</returns>
    internal static bool HandleKey(RatingControl control, VirtualKey key)
    {
        var step = GetKeyStep(key, control.HalfStarEnabled);
        if (step == 0D)
        {
            return false;
        }

        control.Value = RatingScale.Step(control.Value, Math.Sign(step), control.StarCount, control.HalfStarEnabled);
        return true;
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _stars.Clear();
        _state = _state with { StarsContainer = GetTemplateChild(StarsContainerPart) as Panel };
        for (var number = 1; number <= DefaultMaxRating; number++)
        {
            if (GetTemplateChild(string.Create(CultureInfo.InvariantCulture, $"PART_Star{number}")) is not SymbolIcon star)
            {
                continue;
            }

            _stars.Add(star);
        }

        UpdateStarCount();
        UpdateStates();
    }

    /// <summary>Limits a new rating, shows it and reports it.</summary>
    /// <param name="oldValue">The rating before the change.</param>
    protected virtual void OnValueChanged(double oldValue)
    {
        var limited = RatingScale.Limit(Value, StarCount);
        if (!DoubleComparison.AreClose(Value, limited))
        {
            Value = limited;
            return;
        }

        UpdateStarsFromValue();
        if (DoubleComparison.AreClose(limited, _state.LastValue))
        {
            return;
        }

        _state = _state with { LastValue = limited };
        ValueChanged?.Invoke(this, new());
    }

    /// <inheritdoc />
    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        UpdateStates();
    }

    /// <summary>Shows the committed rating when the pointer leaves the control.</summary>
    /// <param name="e">The pointer event data.</param>
    [ExcludeFromCodeCoverage]
    protected override void OnPointerExited(PointerRoutedEventArgs e)
    {
        base.OnPointerExited(e);
        Leave(this);
    }

    /// <summary>Previews the rating below the pointer.</summary>
    /// <param name="e">The pointer event data.</param>
    [ExcludeFromCodeCoverage]
    protected override void OnPointerMoved(PointerRoutedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        base.OnPointerMoved(e);
        Hover(this, e.GetCurrentPoint(this).Properties.IsLeftButtonPressed, e, static (args, area) => args.GetCurrentPoint(area).Position.X);
    }

    /// <summary>Commits the rating below the pointer when the primary button is pressed.</summary>
    /// <param name="e">The pointer event data.</param>
    [ExcludeFromCodeCoverage]
    protected override void OnPointerPressed(PointerRoutedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        base.OnPointerPressed(e);
        e.Handled |= Press(this, e.GetCurrentPoint(this).Properties.IsLeftButtonPressed, e, static (args, area) => args.GetCurrentPoint(area).Position.X);
    }

    /// <summary>Changes the rating by one step when an arrow key is released.</summary>
    /// <param name="e">The key event data.</param>
    [ExcludeFromCodeCoverage]
    protected override void OnKeyUp(KeyRoutedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        base.OnKeyUp(e);
        e.Handled |= HandleKey(this, e.Key);
    }

    /// <summary>Limits the rating to the new maximum and shows the new number of stars.</summary>
    private void OnMaxRatingChanged()
    {
        // A rating always has at least one star. Setting the property reports the change again.
        if (MaxRating != StarCount)
        {
            MaxRating = StarCount;
            return;
        }

        UpdateStarCount();
        Value = Math.Min(Value, StarCount);
    }

    /// <summary>Shows as many stars as the maximum rating.</summary>
    private void UpdateStarCount()
    {
        if (_state.StarsContainer is not null)
        {
            while (_stars.Count < StarCount)
            {
                var star = new SymbolIcon(SymbolRegular.Star28);
                star.SetBinding(SymbolIcon.FontSizeProperty, new Binding { Source = this, Path = new(nameof(FontSize)) });
                star.SetBinding(ForegroundProperty, new Binding { Source = this, Path = new(nameof(Foreground)) });
                _stars.Add(star);
                _state.StarsContainer.Children.Add(star);
            }
        }

        for (var index = 0; index < _stars.Count; index++)
        {
            _stars[index].Visibility = index < StarCount ? Visibility.Visible : Visibility.Collapsed;
        }

        UpdateStarsFromValue();
    }

    /// <summary>Shows the committed rating instead of the pointer preview.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateStarsFromValue() =>
        ShowUnits(GetUnits(Value * PercentageScale / StarCount, StarCount, HalfStarEnabled));

    /// <summary>Fills the stars.</summary>
    /// <param name="units">The rating in half stars.</param>
    private void ShowUnits(int units)
    {
        for (var index = 0; index < _stars.Count; index++)
        {
            // Every pointer move comes through here, so a star that already looks right is not written to.
            var glyph = GetStar(index, units);
            var star = _stars[index];
            if (star.Symbol != glyph.Symbol)
            {
                star.Symbol = glyph.Symbol;
            }

            if (star.Filled != glyph.IsFilled)
            {
                star.Filled = glyph.IsFilled;
            }
        }
    }

    /// <summary>Applies the visual states.</summary>
    private void UpdateStates()
    {
        _ = VisualStateManager.GoToState(this, IsEnabled ? "Normal" : "Disabled", false);
        _ = VisualStateManager.GoToState(this, Content is null ? "NoContent" : "HasContent", false);
    }
}
