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

/// <summary>An icon that shows an image. The image is drawn to fill the bounds of the control.</summary>
[System.Diagnostics.DebuggerDisplay("ImageIcon: {Source}")]
public class ImageIcon : Control, IIconElement
{
    /// <summary>Identifies the <see cref="Foreground"/> styled property, which is shared with text elements.</summary>
    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        TextElement.ForegroundProperty.AddOwner<ImageIcon>();

    /// <summary>Identifies the <see cref="Source"/> styled property.</summary>
    public static readonly StyledProperty<IImage?> SourceProperty =
        AvaloniaProperty.Register<ImageIcon, IImage?>(nameof(Source));

    /// <summary>Initializes static members of the <see cref="ImageIcon"/> class. It makes the icon resize and redraw when its source changes.</summary>
    static ImageIcon()
    {
        FocusableProperty.OverrideDefaultValue<ImageIcon>(false);
        AffectsMeasure<ImageIcon>(SourceProperty);
        AffectsRender<ImageIcon>(SourceProperty);
    }

    /// <summary>Gets or sets the brush used to draw the icon.</summary>
    public IBrush? Foreground
    {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    /// <summary>Gets or sets the image to show. The default is null, which draws nothing. The image size sets the preferred size of the icon.</summary>
    public IImage? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <inheritdoc/>
    public override void Render(DrawingContext context)
    {
        if (context is null || Source is null)
        {
            return;
        }

        base.Render(context);

        var destRect = new Rect(0, 0, Bounds.Width, Bounds.Height);
        context.DrawImage(Source, destRect);
    }

    /// <inheritdoc/>
    protected override Size MeasureOverride(Size availableSize) => (Source?.Size) ?? default;
}
