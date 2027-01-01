// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Draws an arc between two angles, with rounded stroke ends by default.</summary>
/// <example>
/// <code lang="xml">
/// &lt;ui:Arc
///     EndAngle="359"
///     StartAngle="0"
///     Stroke="{ui:ThemeResource SystemAccentColorSecondaryBrush}"
///     StrokeThickness="2"
///     Visibility="Visible" /&gt;
/// </code>
/// </example>
[DebuggerDisplay("{ToString(),nq}")]
public partial class Arc : System.Windows.Shapes.Shape
{
    /// <summary>Initializes static members of the <see cref="Arc"/> class.</summary>
    static Arc() =>
        StrokeStartLineCapProperty.OverrideMetadata(
            typeof(Arc),
            new FrameworkPropertyMetadata(PenLineCap.Round, PropertyChangedCallback));

    /// <inheritdoc />
    protected override Geometry DefiningGeometry => CachedGeometry();

    /// <summary>Recalculates the sweep size and schedules a redraw after an arc property changes.</summary>
    /// <param name="d">The object whose property changed. The callback ignores objects other than arcs.</param>
    /// <param name="e">The dependency property change data.</param>
    protected static void PropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not Arc control)
        {
            return;
        }

        control.IsLargeArc = ArcPoints.IsLarge(control.StartAngle, control.EndAngle);
        control.InvalidateVisual();
    }

    /// <summary>Creates the arc geometry for the current angles, render size and stroke thickness.</summary>
    /// <returns>The open arc path, offset by half the stroke thickness.</returns>
    /// <remarks><see href="https://stackoverflow.com/a/36756365/13224348">Based on Mark Feldman's implementation.</see></remarks>
    protected Geometry DefinedGeometry()
    {
        var geometryStream = new StreamGeometry();
        var arcSize = new Size(
            Math.Max(0, (RenderSize.Width - StrokeThickness) / RadiusDivisor),
            Math.Max(0, (RenderSize.Height - StrokeThickness) / RadiusDivisor));

        using var context = geometryStream.Open();
        context.BeginFigure(PointAtAngle(Math.Min(StartAngle, EndAngle)), false, false);

        context.ArcTo(
            PointAtAngle(Math.Max(StartAngle, EndAngle)),
            arcSize,
            0,
            IsLargeArc,
            SweepDirection,
            true,
            false);

        geometryStream.Transform = new TranslateTransform(
            StrokeThickness / RadiusDivisor,
            StrokeThickness / RadiusDivisor);

        return geometryStream;
    }

    /// <summary>Calculates a point on the arc using the current sweep direction and render size.</summary>
    /// <param name="angle">The angle in degrees. A full turn is 360 degrees.</param>
    /// <returns>The local coordinates of the point before the stroke offset.</returns>
    /// <remarks><see href="https://stackoverflow.com/a/36756365/13224348">Based on Mark Feldman's implementation.</see></remarks>
    protected Point PointAtAngle(double angle)
    {
        var (x, y) = ArcPoints.At(
            angle,
            SweepDirection == SweepDirection.Counterclockwise,
            (RenderSize.Width - StrokeThickness) / RadiusDivisor,
            (RenderSize.Height - StrokeThickness) / RadiusDivisor);

        return new(x, y);
    }

    /// <summary>Returns the arc's single layout child and creates it if needed.</summary>
    /// <param name="index">The child index. Use zero.</param>
    /// <returns>The arc's layout child.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is not zero.</exception>
    protected override Visual? GetVisualChild(int index)
    {
        if (index != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Arc should have only 1 child");
        }

        EnsureRootLayout();

        return _state.RootLayout;
    }

    /// <summary>Measures the layout child within the space the parent offers.</summary>
    /// <param name="constraint">The available size. An infinite dimension does not constrain that axis.</param>
    /// <returns>The size requested by the layout child.</returns>
    protected override Size MeasureOverride(Size constraint)
    {
        EnsureRootLayout();

        _state.RootLayout!.Measure(constraint);
        return _state.RootLayout.DesiredSize;
    }

    /// <summary>Arranges the layout child at the origin using the final size.</summary>
    /// <param name="finalSize">The size assigned by the parent layout.</param>
    /// <returns>The assigned size, unchanged.</returns>
    protected override Size ArrangeOverride(Size finalSize)
    {
        EnsureRootLayout();

        _state.RootLayout!.Arrange(new(default, finalSize));
        return finalSize;
    }

    /// <summary>Draws the arc with the configured stroke after the base shape renders.</summary>
    /// <param name="drawingContext">The context that receives the drawing commands.</param>
    /// <exception cref="ArgumentNullException"><paramref name="drawingContext"/> is <see langword="null"/>.</exception>
    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);
        ArgumentExceptionHelper.ThrowIfNull(drawingContext);

        var stroke = Stroke;
        var pen = CachedPens.Reuse(_state.Pen, stroke, StrokeThickness, StrokeStartLineCap);
        _state = _state with { Pen = pen };

        drawingContext.DrawGeometry(stroke, pen, CachedGeometry());
    }

    /// <summary>Returns the frozen path for the current outline, building it when an input has changed.</summary>
    /// <returns>The path.</returns>
    private Geometry CachedGeometry()
    {
        var outline = new ArcOutline(RenderSize, StrokeThickness, StartAngle, EndAngle, IsLargeArc, SweepDirection);
        if (_state.Path is { } cached && _state.Outline == outline)
        {
            return cached;
        }

        var path = DefinedGeometry();
        path.Freeze();
        _state = _state with { Path = path, Outline = outline };
        return path;
    }

    /// <summary>Creates the layout child once and enables device-pixel snapping on it.</summary>
    private void EnsureRootLayout()
    {
        if (_state.RootLayout is not null)
        {
            return;
        }

        _state = _state with { RootLayout = new System.Windows.Controls.Viewbox { SnapsToDevicePixels = true } };
        AddVisualChild(_state.RootLayout);
    }
}
