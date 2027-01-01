// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Draws two rounded outlines around content to give the border a raised appearance.</summary>
/// <seealso cref="System.Windows.Controls.ContentControl" />
[DebuggerDisplay("{ToString(),nq}")]
public partial class RaisedBorder : ContentControl
{
    /// <summary>Property for <see cref="CornerRadius1"/>.</summary>
    public static readonly DependencyProperty CornerRadius1Property = DependencyProperty.Register(
        nameof(CornerRadius1),
        typeof(CornerRadius),
        typeof(RaisedBorder),
        new(new CornerRadius(10.0)));

    /// <summary>Property for <see cref="CornerRadius2"/>.</summary>
    public static readonly DependencyProperty CornerRadius2Property = DependencyProperty.Register(
        nameof(CornerRadius2),
        typeof(CornerRadius),
        typeof(RaisedBorder),
        new(new CornerRadius(20.0)));

    /// <summary>Property for <see cref="GlareBrush"/>.</summary>
    public static readonly DependencyProperty GlareBrushProperty = DependencyProperty.Register(
        nameof(GlareBrush),
        typeof(Brush),
        typeof(RaisedBorder),
        new(null));

    /// <summary>Property for <see cref="GlareOpacityMask"/>.</summary>
    public static readonly DependencyProperty GlareOpacityMaskProperty = DependencyProperty.Register(
        nameof(GlareOpacityMask),
        typeof(Brush),
        typeof(RaisedBorder),
        new(null));

    /// <summary>Property for <see cref="MinorBorderThickness1"/>.</summary>
    public static readonly DependencyProperty MinorBorderThickness1Property = DependencyProperty.Register(
        nameof(MinorBorderThickness1),
        typeof(Thickness),
        typeof(RaisedBorder),
        new(new Thickness(0.0)));

    /// <summary>The pen thickness used to draw raised border outlines.</summary>
    private const double BorderPenThickness = 0.5D;

    /// <summary>The outlines and pens kept between renders.</summary>
    private RaisedBorderState _state;

    /// <summary>Initializes a new instance of the <see cref="RaisedBorder"/> class.</summary>
    public RaisedBorder()
    {
        CreateControlTemplate();
        ClipToBounds = true;
    }

    /// <summary>Requests a redraw after any effective dependency property value changes.</summary>
    /// <param name="e">The changed property and its old and new values.</param>
    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        InvalidateVisual();
    }

    /// <summary>Records the two rounded outlines and fits the content clip and padding inside them.</summary>
    /// <param name="drawingContext">The context that keeps the drawing instructions for the layout system.</param>
    /// <exception cref="ArgumentNullException"><paramref name="drawingContext"/> is null.</exception>
    protected override void OnRender(DrawingContext drawingContext)
    {
        ArgumentExceptionHelper.ThrowIfNull(drawingContext);

        var shape = new RaisedBorderShape(
            ActualWidth,
            ActualHeight,
            CornerRadius1,
            CornerRadius2,
            BorderThickness,
            MinorBorderThickness1,
            Padding);
        var drawing = _state.Drawing is { } cached && cached.Shape == shape ? cached : CreateDrawing(shape);
        var borderBrush = BorderBrush;
        var minorBrush = MinorBorderBrush1;
        var outerPen = CachedPens.Reuse(_state.OuterPen, borderBrush, BorderPenThickness, PenLineCap.Flat);
        var innerPen = CachedPens.Reuse(_state.InnerPen, minorBrush, BorderPenThickness, PenLineCap.Flat);
        _state = new(drawing, outerPen, innerPen);

        drawingContext.DrawGeometry(borderBrush, outerPen, drawing.OuterRing);
        drawingContext.DrawGeometry(minorBrush, innerPen, drawing.InnerRing);

        if (Template.FindName("PART_MainBorder", this) is System.Windows.Controls.Border border)
        {
            border.SetValue(System.Windows.Controls.Border.PaddingProperty, drawing.ContentPadding);
            border.Clip = drawing.Clip;
        }

        base.OnRender(drawingContext);
    }

    /// <summary>Excludes the style when serializing the border.</summary>
    /// <param name="dp">The dependency property to check.</param>
    /// <returns>False for the style property. For other properties, the base class decides.</returns>
    protected override bool ShouldSerializeProperty(DependencyProperty dp) => dp != StyleProperty && base.ShouldSerializeProperty(dp);

    /// <summary>Builds the frozen outlines and content padding for one shape.</summary>
    /// <param name="shape">The size, radii, thicknesses and padding.</param>
    /// <returns>The outlines.</returns>
    private static RaisedBorderDrawing CreateDrawing(in RaisedBorderShape shape)
    {
        var thickness = new Thickness(
            Math.Max(0, shape.Border.Left + shape.MinorBorder.Left),
            Math.Max(0, shape.Border.Top + shape.MinorBorder.Top),
            Math.Max(0, shape.Border.Right + shape.MinorBorder.Right),
            Math.Max(0, shape.Border.Bottom + shape.MinorBorder.Bottom));

        var edge = CreateGeometryForPath(shape.Width, shape.Height, shape.OuterRadius);
        var border = CreateGeometryForPath(shape.Width, shape.Height, shape.InnerRadius, shape.Border);
        var clip = CreateGeometryForPath(shape.Width, shape.Height, shape.InnerRadius, thickness);

        var outerRing = new GeometryGroup();
        outerRing.Children.Add(edge);
        outerRing.Children.Add(border);
        outerRing.Freeze();

        var innerRing = new GeometryGroup();
        innerRing.Children.Add(border);
        innerRing.Children.Add(clip);
        innerRing.Freeze();
        clip.Freeze();

        var padding = new Thickness(
            thickness.Left + shape.Padding.Left,
            thickness.Top + shape.Padding.Top,
            thickness.Right + shape.Padding.Right,
            thickness.Bottom + shape.Padding.Bottom);

        return new(shape, outerRing, innerRing, clip, padding);
    }

    /// <summary>Creates a closed outline without an inset.</summary>
    /// <param name="width">The full width in device-independent pixels.</param>
    /// <param name="height">The full height in device-independent pixels.</param>
    /// <param name="cornerRadius">The requested radius at each corner.</param>
    /// <returns>The outline with corner radii scaled to fit the available bounds.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static PathGeometry CreateGeometryForPath(double width, double height, CornerRadius cornerRadius) =>
        CreateGeometryForPath(width, height, cornerRadius, new(0));

    /// <summary>Creates a closed outline inset from the outer bounds.</summary>
    /// <param name="actualWidth">The full width before the inset, in device-independent pixels.</param>
    /// <param name="actualHeight">The full height before the inset, in device-independent pixels.</param>
    /// <param name="cornerRadius">The requested radius at each corner.</param>
    /// <param name="borderThickness">The inset from each edge, in device-independent pixels.</param>
    /// <returns>The inset outline with corner radii scaled to fit the remaining space.</returns>
    private static PathGeometry CreateGeometryForPath(
        double actualWidth,
        double actualHeight,
        CornerRadius cornerRadius,
        Thickness borderThickness)
    {
        var bounds = new Rect(
            borderThickness.Left,
            borderThickness.Top,
            Math.Max(0, actualWidth - borderThickness.Left - borderThickness.Right),
            Math.Max(0, actualHeight - borderThickness.Top - borderThickness.Bottom));
        var radius = CornerRadiusFit.Fit(cornerRadius, bounds.Width, bounds.Height);
        var figure = new PathFigure { StartPoint = new(bounds.Left + radius.TopLeft, bounds.Top), IsClosed = true };

        AddLine(figure, new(bounds.Right - radius.TopRight, bounds.Top));
        AddArc(figure, new(bounds.Right, bounds.Top + radius.TopRight), radius.TopRight);
        AddLine(figure, new(bounds.Right, bounds.Bottom - radius.BottomRight));
        AddArc(figure, new(bounds.Right - radius.BottomRight, bounds.Bottom), radius.BottomRight);
        AddLine(figure, new(bounds.Left + radius.BottomLeft, bounds.Bottom));
        AddArc(figure, new(bounds.Left, bounds.Bottom - radius.BottomLeft), radius.BottomLeft);
        AddLine(figure, new(bounds.Left, bounds.Top + radius.TopLeft));
        AddArc(figure, new(bounds.Left + radius.TopLeft, bounds.Top), radius.TopLeft);

        var geometry = new PathGeometry();
        geometry.Figures.Add(figure);
        return geometry;
    }

    /// <summary>Adds an arc segment when radius is greater than zero.</summary>
    /// <param name="figure">The path figure.</param>
    /// <param name="point">The end point.</param>
    /// <param name="radius">The radius.</param>
    private static void AddArc(PathFigure figure, Point point, double radius)
    {
        if (radius <= 0)
        {
            AddLine(figure, point);
            return;
        }

        figure.Segments.Add(new ArcSegment(point, new(radius, radius), 0, false, SweepDirection.Clockwise, false));
    }

    /// <summary>Adds a line segment.</summary>
    /// <param name="figure">The path figure.</param>
    /// <param name="point">The end point.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void AddLine(PathFigure figure, Point point) => figure.Segments.Add(new LineSegment(point, false));

    /// <summary>Installs a template with separate layers for the content and the glare highlight.</summary>
    private void CreateControlTemplate()
    {
        var template = new ControlTemplate(GetType());
        var factory = new FrameworkElementFactory(typeof(Border), "PART_MainBorder");
        var extension = new TemplateBindingExtension(BackgroundProperty);
        factory.SetValue(Border.BackgroundProperty, extension);
        factory.SetValue(HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
        factory.SetValue(VerticalAlignmentProperty, VerticalAlignment.Stretch);
        factory.SetValue(IsHitTestVisibleProperty, BooleanBoxes.Of(true));

        var child = new FrameworkElementFactory(typeof(Grid));
        child.SetValue(MarginProperty, new Thickness(-1));
        child.SetValue(IsHitTestVisibleProperty, BooleanBoxes.Of(true));
        factory.AppendChild(child);

        var factory3 = new FrameworkElementFactory(typeof(ContentPresenter));
        extension = new(HorizontalContentAlignmentProperty);
        factory3.SetValue(HorizontalAlignmentProperty, extension);
        extension = new(VerticalContentAlignmentProperty);
        factory3.SetValue(VerticalAlignmentProperty, extension);
        extension = new(ContentProperty);
        factory3.SetValue(ContentPresenter.ContentProperty, extension);
        child.AppendChild(factory3);

        var factory4 = new FrameworkElementFactory(typeof(Border), "PART_GlareBorder");
        extension = new(GlareBrushProperty);
        factory4.SetValue(Border.BackgroundProperty, extension);
        extension = new(GlareOpacityMaskProperty);
        factory4.SetValue(OpacityMaskProperty, extension);
        factory4.SetValue(IsHitTestVisibleProperty, BooleanBoxes.Of(false));
        child.AppendChild(factory4);

        template.VisualTree = factory;
        Template = template;
    }
}
