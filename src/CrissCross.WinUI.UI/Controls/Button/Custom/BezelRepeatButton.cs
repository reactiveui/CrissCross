// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A repeat button with a raised border of two layers.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class BezelRepeatButton : Microsoft.UI.Xaml.Controls.Button
{
    /// <summary>Property for <see cref="GlareOpacityMask"/>.</summary>
    public static readonly DependencyProperty GlareOpacityMaskProperty = DependencyProperty.Register(
        nameof(GlareOpacityMask),
        typeof(Brush),
        typeof(BezelRepeatButton),
        new(null));

    /// <summary>Property for <see cref="PressedBrush"/>.</summary>
    public static readonly DependencyProperty PressedBrushProperty = DependencyProperty.Register(
        nameof(PressedBrush),
        typeof(Brush),
        typeof(BezelRepeatButton),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.Green)));

    /// <summary>Property for <see cref="Delay"/>.</summary>
    public static readonly DependencyProperty DelayProperty = DependencyProperty.Register(
        nameof(Delay),
        typeof(int),
        typeof(BezelRepeatButton),
        new(500));

    /// <summary>Property for <see cref="Interval"/>.</summary>
    public static readonly DependencyProperty IntervalProperty = DependencyProperty.Register(
        nameof(Interval),
        typeof(int),
        typeof(BezelRepeatButton),
        new(33));

    /// <summary>The values that change.</summary>
    private CommonRepeatButtonBaseState _repeat;

    /// <summary>Initializes a new instance of the <see cref="BezelRepeatButton"/> class.</summary>
    public BezelRepeatButton()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(BezelRepeatButton));
        ClickMode = Microsoft.UI.Xaml.Controls.ClickMode.Press;
        _ = RegisterPropertyChangedCallback(IsPressedProperty, OnIsPressedChanged);
        Unloaded += UnloadedEvents.Create<BezelRepeatButton>(static element => element.OnUnloaded());
    }

    /// <summary>Gets or sets the mask that controls which parts of the glare are visible.</summary>
    public Brush GlareOpacityMask
    {
        get => (Brush)GetValue(GlareOpacityMaskProperty);
        set => SetValue(GlareOpacityMaskProperty, value);
    }

    /// <summary>Gets or sets the fill shown while the button is pressed.</summary>
    public Brush PressedBrush
    {
        get => (Brush)GetValue(PressedBrushProperty);
        set => SetValue(PressedBrushProperty, value);
    }

    /// <summary>Gets or sets the time the button waits, while pressed, before it repeats the click.</summary>
    /// <value>The time in milliseconds. The default is 500.</value>
    public int Delay
    {
        get => (int)GetValue(DelayProperty);
        set => SetValue(DelayProperty, value);
    }

    /// <summary>Gets or sets the time between repeated clicks.</summary>
    /// <value>The time in milliseconds. The default is 33.</value>
    public int Interval
    {
        get => (int)GetValue(IntervalProperty);
        set => SetValue(IntervalProperty, value);
    }

    /// <summary>Gets the repeat timer, or null before the first press.</summary>
    internal DispatcherTimer? RepeatTimer => _repeat.Timer;

    /// <summary>Starts repeating a button that is pressed and stops one that is not.</summary>
    /// <param name="button">The button.</param>
    /// <param name="isPressed">Whether the button is pressed.</param>
    internal static void HandlePressedChanged(BezelRepeatButton button, bool isPressed)
    {
        var timer = ButtonRepeat.Press(button._repeat.Timer, isPressed, button.Delay, button.OnTick);
        button._repeat = button._repeat with { Timer = timer };
    }

    /// <summary>Clicks a button again while it is pressed and enabled, and otherwise stops repeating.</summary>
    /// <param name="button">The button.</param>
    /// <param name="isPressed">Whether the button is pressed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void HandleTick(BezelRepeatButton button, bool isPressed) =>
        ButtonRepeat.Tick(button, button._repeat.Timer, isPressed, button.Interval);

    /// <summary>Passes on a change of the pressed state.</summary>
    /// <param name="sender">The button.</param>
    /// <param name="property">The pressed property.</param>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnIsPressedChanged(DependencyObject sender, DependencyProperty property) => HandlePressedChanged(this, IsPressed);

    /// <summary>Clicks the button again.</summary>
    /// <param name="sender">The timer.</param>
    /// <param name="e">Not used.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnTick(object? sender, object e) => HandleTick(this, IsPressed);

    /// <summary>Stops repeating when the button leaves the window.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnUnloaded() => _repeat.Timer?.Stop();
}
