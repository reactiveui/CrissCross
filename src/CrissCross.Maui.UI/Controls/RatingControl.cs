// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.ControlRules;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>Displays a keyboard-accessible star rating with optional reactive command projection.</summary>
[System.Diagnostics.DebuggerDisplay("RatingControl: {Value}")]
public class RatingControl : HorizontalStackLayout
{
    /// <summary>Bindable property for <see cref="Value"/>.</summary>
    public static readonly BindableProperty ValueProperty = BindableProperty.Create(
        nameof(Value),
        typeof(int),
        typeof(RatingControl),
        0,
        BindingMode.TwoWay,
        propertyChanged: static (view, _, _) => ((RatingControl)view).Refresh());

    /// <summary>Bindable property for <see cref="MaxRating"/>.</summary>
    public static readonly BindableProperty MaxRatingProperty = BindableProperty.Create(
        nameof(MaxRating),
        typeof(int),
        typeof(RatingControl),
        5,
        propertyChanged: static (view, _, _) => ((RatingControl)view).Refresh());

    /// <summary>Bindable property for <see cref="ValueChangedCommand"/>.</summary>
    public static readonly BindableProperty ValueChangedCommandProperty = BindableProperty.Create(nameof(ValueChangedCommand), typeof(ICommand), typeof(RatingControl));

    /// <summary>Bindable property for <see cref="IsReadOnly"/>.</summary>
    public static readonly BindableProperty IsReadOnlyProperty = BindableProperty.Create(
        nameof(IsReadOnly),
        typeof(bool),
        typeof(RatingControl),
        false,
        propertyChanged: static (view, _, _) => ((RatingControl)view).Refresh());

    /// <summary>Initializes a new instance of the <see cref="RatingControl"/> class.</summary>
    public RatingControl() => Refresh();

    /// <summary>Gets or sets the selected whole-star rating.</summary>
    public int Value
    {
        get => (int)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the number of stars available for selection.</summary>
    public int MaxRating
    {
        get => (int)GetValue(MaxRatingProperty);
        set => SetValue(MaxRatingProperty, value);
    }

    /// <summary>Gets or sets the command executed after a user selects a rating.</summary>
    public ICommand? ValueChangedCommand
    {
        get => (ICommand?)GetValue(ValueChangedCommandProperty);
        set => SetValue(ValueChangedCommandProperty, value);
    }

    /// <summary>Gets or sets whether user-driven rating changes are disabled.</summary>
    public new bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Applies a user-selected rating and forwards it through <see cref="ValueChangedCommand"/>.</summary>
    /// <param name="value">The requested rating.</param>
    public void SetRating(int value)
    {
        if (IsReadOnly)
        {
            return;
        }

        Value = ClampRating(value, MaxRating);
        _ = CommandExecution.TryExecute(ValueChangedCommand, Value);
    }

    /// <summary>Limits a rating to the stars that exist. There is always at least one star.</summary>
    /// <param name="value">The requested rating.</param>
    /// <param name="maxRating">The configured number of stars.</param>
    /// <returns>A rating from zero to the number of stars.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int ClampRating(int value, int maxRating) =>
        (int)RatingScale.Limit(value, RatingScale.StarCount(maxRating));

    /// <summary>Rebuilds the native buttons from the current bindable-property snapshot.</summary>
    private void Refresh()
    {
        var maximum = RatingScale.StarCount(MaxRating);
        var clamped = ClampRating(Value, MaxRating);
        if (Value != clamped)
        {
            Value = clamped;
            return;
        }

        // The buttons are kept while the number of stars stays the same, so a new rating only changes their text.
        var describe = Children.Count != maximum;
        while (Children.Count > maximum)
        {
            Children.RemoveAt(Children.Count - 1);
        }

        while (Children.Count < maximum)
        {
            var rating = Children.Count + 1;
            Children.Add(new Button { Command = new Command(() => SetRating(rating)) });
        }

        for (var index = 0; index < maximum; index++)
        {
            var button = (Button)Children[index];
            button.Text = index < Value ? "\u2605" : "\u2606";
            button.IsEnabled = !IsReadOnly;
            if (describe)
            {
                SemanticProperties.SetDescription(button, $"{index + 1} of {maximum} stars");
            }
        }
    }
}
