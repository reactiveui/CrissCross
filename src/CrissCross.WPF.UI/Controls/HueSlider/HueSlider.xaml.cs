// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Lets the user choose a hue angle with the pointer or mouse wheel.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public sealed partial class HueSlider : UserControl
{
    /// <summary>Identifies the dependency property for the selected hue angle.</summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double),
        typeof(HueSlider),
        new(0.0));

    /// <summary>Identifies the dependency property for the hue step per wheel notch.</summary>
    public static readonly DependencyProperty SmallChangeProperty = DependencyProperty.Register(
        nameof(SmallChange),
        typeof(double),
        typeof(HueSlider),
        new(1.0));

    /// <summary>The number of degrees in a complete hue circle.</summary>
    private const double DegreesInFullCircle = 360D;

    /// <summary>The number of degrees in a half hue circle.</summary>
    private const double DegreesInHalfCircle = 180D;

    /// <summary>The scale used to convert pointer coordinates into the centered hue circle coordinate space.</summary>
    private const double PositionScale = 2D;

    /// <summary>The WPF mouse wheel delta value for one wheel notch.</summary>
    private const int MouseWheelDelta = 120;

    /// <summary>Initializes a new instance of the <see cref="HueSlider"/> class.</summary>
    public HueSlider() => InitializeComponent();

    /// <summary>Gets or sets the selected hue angle in degrees.</summary>
    /// <value>An angle from 0 to 360. The default is zero.</value>
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the number of degrees to move for one mouse wheel notch.</summary>
    /// <value>The wheel step in degrees. The default is one.</value>
    public double SmallChange
    {
        get => (double)GetValue(SmallChangeProperty);
        set => SetValue(SmallChangeProperty, value);
    }

    /// <summary>Gets the hue at a position, keeping the current one where the position has no direction.</summary>
    /// <param name="mousePos">The pointer position relative to the selection shape.</param>
    /// <param name="width">The current width of the selection shape.</param>
    /// <param name="height">The current height of the selection shape.</param>
    /// <param name="current">The hue shown now.</param>
    /// <returns>The hue in degrees.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static double HueOrKeep(Point mousePos, double width, double height, double current) =>
        HueAt(mousePos, width, height) ?? current;

    /// <summary>Converts a position on the selection shape to a hue angle.</summary>
    /// <param name="mousePos">The pointer position relative to the selection shape.</param>
    /// <param name="width">The current width of the selection shape.</param>
    /// <param name="height">The current height of the selection shape.</param>
    /// <returns>The hue in degrees, or <see langword="null"/> when the position has no direction.</returns>
    internal static double? HueAt(Point mousePos, double width, double height)
    {
        var x = mousePos.X / (width * PositionScale);
        var y = mousePos.Y / (height * PositionScale);

        var length = Math.Sqrt((x * x) + (y * y));
        if (length == 0)
        {
            return null;
        }

        var angle = Math.Acos(x / length);
        if (y < 0)
        {
            angle = -angle;
        }

        angle = (angle * DegreesInFullCircle / (Math.PI * PositionScale)) + DegreesInHalfCircle;
        return angle.Clamp(0, DegreesInFullCircle);
    }

    /// <summary>Captures the pointer and selects the hue at the pressed position.</summary>
    /// <param name="sender">The shape that accepts hue selection.</param>
    /// <param name="e">The press event that supplies the pointer position.</param>
    private void OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        _ = ((UIElement)sender).CaptureMouse();
        var circle = (System.Windows.Shapes.Path)sender;
        var mousePos = e.GetPosition(circle);
        UpdateValue(mousePos, circle.ActualWidth, circle.ActualHeight);
    }

    /// <summary>Stops tracking the pointer when the mouse button is released.</summary>
    /// <param name="sender">The shape that captured the mouse.</param>
    /// <param name="e">The release event data. The handler does not read it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnMouseUp(object sender, MouseButtonEventArgs e) => ((UIElement)sender).ReleaseMouseCapture();

    /// <summary>Updates the selected hue while the shape holds mouse capture.</summary>
    /// <param name="sender">The shape that may have captured the mouse.</param>
    /// <param name="e">The movement event that supplies the new pointer position.</param>
    private void OnMouseMove(object sender, MouseEventArgs e)
    {
        if (!((UIElement)sender).IsMouseCaptured)
        {
            return;
        }

        var circle = (System.Windows.Shapes.Path)sender;
        var mousePos = e.GetPosition(circle);
        UpdateValue(mousePos, circle.ActualWidth, circle.ActualHeight);
    }

    /// <summary>Converts the pointer position to a hue angle. A zero-length position leaves the hue unchanged.</summary>
    /// <param name="mousePos">The pointer position relative to the selection shape.</param>
    /// <param name="width">The current width of the selection shape.</param>
    /// <param name="height">The current height of the selection shape.</param>
    private void UpdateValue(Point mousePos, double width, double height) =>
        Value = HueOrKeep(mousePos, width, height, Value);

    /// <summary>Changes the hue by the wheel step and wraps it around the color circle.</summary>
    /// <param name="sender">The control receiving the wheel event.</param>
    /// <param name="args">The wheel movement. The handler marks the event as handled.</param>
    private void OnPreviewMouseWheel(object sender, MouseWheelEventArgs args)
    {
        Value = MathExtensions.Mod(Value + (SmallChange * args.Delta / MouseWheelDelta), DegreesInFullCircle);
        args.Handled = true;
    }
}
