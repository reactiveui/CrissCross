// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.UIExtensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.UIExtensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the rules that leave unchanged values alone.</summary>
public sealed class PerValueRulesTests
{
    /// <summary>The non-client hit test message.</summary>
    private const int HitTestMessage = 0x0084;

    /// <summary>The paint message.</summary>
    private const int PaintMessage = 0x000F;

    /// <summary>The narrowest width of a column.</summary>
    private const double Narrowest = 40D;

    /// <summary>A width inside the limits.</summary>
    private const double Fitting = 60D;

    /// <summary>The offset of a stop half way along.</summary>
    private const double Middle = 0.5D;

    /// <summary>The gradient is updated in place, and grows and shrinks to the number of stops.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateStops_ReusesTheStops()
    {
        var stops = new GradientStopCollection();
        ColorPreviewSliders.UpdateStops(stops, [new(Colors.Red, 0), new(Colors.Blue, 1)]);
        var first = stops[0];
        ColorPreviewSliders.UpdateStops(stops, [new(Colors.Green, 0), new(Colors.Blue, Middle), new(Colors.Red, 1)]);
        var grown = $"{ReferenceEquals(first, stops[0])} {stops.Count} {stops[0].Color == Colors.Green} {DoubleComparison.AreClose(stops[1].Offset, Middle)}";
        ColorPreviewSliders.UpdateStops(stops, [new(Colors.Green, 0)]);

        await Assert.That($"{grown} {stops.Count}").IsEqualTo("True 3 True True 1");
    }

    /// <summary>A frozen stop is replaced, because it cannot be written to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateStops_ReplacesAFrozenStop()
    {
        var frozen = new GradientStop(Colors.Red, 0);
        frozen.Freeze();
        var stops = new GradientStopCollection { frozen };
        ColorPreviewSliders.UpdateStops(stops, [new(Colors.Blue, 0)]);

        await Assert.That(!ReferenceEquals(stops[0], frozen) && stops[0].Color == Colors.Blue).IsTrue();
    }

    /// <summary>The range light is painted again only when the range brush looks different.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PaintLight_KeepsAFillThatAlreadyFits()
    {
        var light = new System.Windows.Shapes.Ellipse();
        CircularGauge.PaintLight(light, Brushes.Red);
        var red = light.Fill;
        CircularGauge.PaintLight(light, Brushes.Red);
        var kept = ReferenceEquals(light.Fill, red);
        CircularGauge.PaintLight(light, Brushes.Transparent);

        await Assert.That(kept && !ReferenceEquals(light.Fill, red)).IsTrue();
    }

    /// <summary>A fill is recognised only when its colors are those the brush would give.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsLitWith_ComparesTheColors()
    {
        var red = CircularGauge.GetRangeIndicatorGradEffect(Brushes.Red);
        var other = new LinearGradientBrush(Colors.Red, Colors.Blue, 0D);
        var picture = new DrawingBrush();

        await Assert.That(CircularGauge.IsLitWith(red, Brushes.Red)).IsTrue();
        await Assert.That(CircularGauge.IsLitWith(red, Brushes.Blue) || CircularGauge.IsLitWith(other, Brushes.Red)).IsFalse();
        await Assert.That(CircularGauge.IsLitWith(null, Brushes.Red) || CircularGauge.IsLitWith(red, picture)).IsFalse();
        await Assert.That(CircularGauge.IsLitWith(picture, picture)).IsTrue();
    }

    /// <summary>A pointer without a rotation has none to turn, and a frozen rotation is copied once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPointerRotation_GivesARotationThatCanBeWritten()
    {
        var bare = new System.Windows.Shapes.Path();
        var shared = new TransformGroup();
        shared.Children.Add(new RotateTransform());
        shared.Freeze();
        var pointer = new System.Windows.Shapes.Path { RenderTransform = shared };
        var rotation = CircularGauge.GetPointerRotation(pointer);
        var again = CircularGauge.GetPointerRotation(pointer);

        await Assert.That(CircularGauge.GetPointerRotation(bare)).IsNull();
        await Assert.That(rotation is { IsFrozen: false } && ReferenceEquals(rotation, again)).IsTrue();
    }

    /// <summary>Only the four frame messages reach the title bar parts.</summary>
    /// <param name="message">The message.</param>
    /// <param name="expected">Whether the title bar answers it.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(HitTestMessage, true)]
    [Arguments(0x02A2, true)]
    [Arguments(0x00A1, true)]
    [Arguments(0x00A2, true)]
    [Arguments(PaintMessage, false)]
    public async Task IsFrameMessage_PicksTheFrameMessages(int message, bool expected) =>
        await Assert.That(TitleBar.IsFrameMessage(message)).IsEqualTo(expected);

    /// <summary>A width inside the limits is not written again, so a binding on it stays.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateDesiredWidth_LeavesAFittingWidthAlone()
    {
        var source = new FrameworkElement { Width = Fitting };
        var column = new GridViewColumn { MinWidth = Narrowest };
        _ = System.Windows.Data.BindingOperations.SetBinding(
            column,
            System.Windows.Controls.GridViewColumn.WidthProperty,
            new System.Windows.Data.Binding(nameof(FrameworkElement.Width)) { Source = source });
        column.UpdateDesiredWidth();

        await Assert.That(System.Windows.Data.BindingOperations.IsDataBound(column, System.Windows.Controls.GridViewColumn.WidthProperty)).IsTrue();
    }

    /// <summary>Every box under the pointer shares one frozen fill.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HoverFill_IsSharedByEveryBox()
    {
        var first = await Hovered();
        var second = await Hovered();

        await Assert.That(ReferenceEquals(first, second) && first.IsFrozen).IsTrue();

        static async Task<Brush> Hovered()
        {
            var box = new CheckBoxModern();
            box.RaiseEvent(new(FrameworkElement.LoadedEvent));
            box.RaiseEvent(new System.Windows.Input.MouseEventArgs(System.Windows.Input.Mouse.PrimaryDevice, 0) { RoutedEvent = System.Windows.Input.Mouse.MouseEnterEvent });
            _ = await UiWait.Until(box, () => !ReferenceEquals(box.CheckBackground, Brushes.White), CheckBoxModern.CheckBackgroundProperty);
            return box.CheckBackground;
        }
    }

    /// <summary>Every disabled button shares one frozen shade.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateDisabledShade_SharesOneBrush()
    {
        var first = DisabledShade();
        var second = DisabledShade();

        await Assert.That(ReferenceEquals(first, second) && first.IsFrozen).IsTrue();

        static Brush DisabledShade()
        {
            var border = new FrameworkElementFactory(typeof(System.Windows.Controls.Border), LayeredButtonOutline.PartName);
            var template = new System.Windows.Controls.ControlTemplate(typeof(System.Windows.Controls.Button)) { VisualTree = border };
            var button = new System.Windows.Controls.Button { IsEnabled = false, Template = template };
            _ = button.ApplyTemplate();
            LayeredButtonOutline.UpdateDisabledShade(button);
            return ((System.Windows.Controls.Border)button.Template.FindName(LayeredButtonOutline.PartName, button)).Background;
        }
    }
}
