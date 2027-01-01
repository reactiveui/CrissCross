// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>An icon drawn from a vector path. The shape is filled and outlined with the foreground brush.</summary>
[System.Diagnostics.DebuggerDisplay("PathIcon: {Data}")]
public class PathIcon : Control, IIconElement
{
    /// <summary>Identifies the <see cref="Foreground"/> styled property, which is shared with text elements.</summary>
    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        TextElement.ForegroundProperty.AddOwner<PathIcon>();

    /// <summary>Identifies the <see cref="Data"/> styled property.</summary>
    public static readonly StyledProperty<Geometry?> DataProperty =
        AvaloniaProperty.Register<PathIcon, Geometry?>(nameof(Data));

    /// <summary>The outline pen, kept while the brush stays the same.</summary>
    private Pen? _pen;

    /// <summary>Initializes static members of the <see cref="PathIcon"/> class. It makes the icon resize and redraw when its data changes.</summary>
    static PathIcon()
    {
        FocusableProperty.OverrideDefaultValue<PathIcon>(false);
        AffectsMeasure<PathIcon>(DataProperty);
        AffectsRender<PathIcon>(DataProperty);
    }

    /// <summary>Gets or sets the brush used to draw the icon.</summary>
    public IBrush? Foreground
    {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the <see cref="Geometry"/> that specifies the shape to draw. The default is null, which draws nothing.
    /// The size of the shape's bounds sets the preferred size of the icon.
    /// </summary>
    public Geometry? Data
    {
        get => GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    /// <inheritdoc/>
    public override void Render(DrawingContext context)
    {
        ArgumentExceptionHelper.ThrowIfNull(context);
        base.Render(context);

        if (Data is null)
        {
            return;
        }

        var foreground = Foreground;
        _pen = OutlineFor(_pen, foreground);
        context.DrawGeometry(foreground, _pen, Data);
    }

    /// <summary>Gets the outline pen of a brush.</summary>
    /// <param name="current">The pen made before, or <see langword="null"/>.</param>
    /// <param name="foreground">The brush.</param>
    /// <returns>The same pen when it already uses the brush; otherwise a new one.</returns>
    internal static Pen OutlineFor(Pen? current, IBrush? foreground) =>
        current is not null && ReferenceEquals(current.Brush, foreground) ? current : new Pen(foreground);

    /// <inheritdoc/>
    protected override Size MeasureOverride(Size availableSize) => (Data?.Bounds.Size) ?? default;
}
