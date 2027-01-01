// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using SkiaSharp.HarfBuzz;

namespace CrissCross.Plot;

/// <summary>Defines the appearance and rendering of a text or image label.</summary>
[System.Diagnostics.DebuggerDisplay("LabelStyle: {IsVisible}")]
public class LabelStyle
{
    /// <summary>The default shadow offset in pixels.</summary>
    private const float DefaultShadowOffset = 3;

    /// <summary>The default font size.</summary>
    private const float DefaultFontSize = 12;

    /// <summary>The default underline offset in pixels.</summary>
    private const double DefaultUnderlineOffset = 2;

    /// <summary>The fraction for centered alignment.</summary>
    private const float CenterFraction = 0.5F;

    /// <summary>The divisor used to calculate half a distance.</summary>
    private const int HalfDivisor = 2;

    /// <summary>What is known from the last drawing.</summary>
    private LabelStyleState _state;

    /// <summary>Gets or sets a value indicating whether right-to-left language support is enabled globally.</summary>
    public static bool RTLSupport { get; set; }

    /// <summary>Gets a new label style with the default foreground color.</summary>
    public static LabelStyle Default => new() { IsVisible = true, ForeColor = Colors.Black };

    /// <summary>Gets or sets a value indicating whether the resolved font uses italic text when Font is null.</summary>
    public bool Italic { get; set; }

    /// <summary>Gets or sets the point marker radius in pixels; nonpositive values hide the marker.</summary>
    public float PointSize { get; set; }

    /// <summary>Gets or sets a value indicating whether the point marker is filled rather than outlined.</summary>
    public bool PointFilled { get; set; }

    /// <summary>Gets or sets the color used for the point marker.</summary>
    public Color PointColor { get; set; } = Colors.Magenta;

    /// <summary>Gets or sets the horizontal label offset in pixels.</summary>
    public float OffsetX { get; set; } // TODO: automatic padding support for arbitrary rotations

    /// <summary>Gets or sets the vertical label offset in pixels.</summary>
    public float OffsetY { get; set; } // TODO: automatic padding support for arbitrary rotations

    /// <summary>Gets or sets the horizontal radius of the background and border corners in pixels.</summary>
    public float BorderRadiusX { get; set; }

    /// <summary>Gets or sets the vertical radius of the background and border corners in pixels.</summary>
    public float BorderRadiusY { get; set; }

    /// <summary>Gets or sets a value indicating whether the label is visible.</summary>
    public bool IsVisible { get; set; } = true;

    // TODO: deprecate this and pass text into the render method
    /// <summary>Gets or sets the label text.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Gets or sets the alignment of the label contents.</summary>
    public Alignment Alignment { get; set; } = Alignment.UpperLeft;

    /// <summary>Gets or sets rotation in degrees clockwise from 0 (horizontal text).</summary>
    public float Rotation { get; set; }

    /// <summary>Gets or sets the text color.</summary>
    public Color ForeColor { get; set; } = Colors.Black;

    /// <summary>Gets or sets the background color.</summary>
    public Color BackgroundColor { get; set; } = Colors.Transparent;

    /// <summary>Gets or sets the border color.</summary>
    public Color BorderColor { get; set; } = Colors.Transparent;

    /// <summary>Gets or sets the border width in pixels.</summary>
    public float BorderWidth { get; set; } = 1;

    /// <summary>Gets the pixel rectangle calculated during the last background render.</summary>
    public PixelRect LastRenderPixelRect => _state.LastRenderPixelRect;

    /// <summary>Gets or sets the shadow color.</summary>
    public Color ShadowColor { get; set; } = Colors.Transparent;

    /// <summary>Gets or sets the shadow offset in pixels.</summary>
    public PixelOffset ShadowOffset { get; set; } = new(DefaultShadowOffset, DefaultShadowOffset);

    /// <summary>Gets or sets a value indicating whether to antialias the background and border.</summary>
    public bool AntiAliasBackground { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether to antialias the text.</summary>
    public bool AntiAliasText { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether to use subpixel text rendering.</summary>
    public bool SubpixelText { get; set; } = true;

    /// <summary>Gets or sets the typeface, or null to resolve it from the font name and style.</summary>
    public SKTypeface? Font { get; set; } = Fonts.DefaultFontStyle;

    /// <summary>Gets or sets the name used to resolve the typeface. Choosing another name discards <see cref="Font"/>.</summary>
    public string FontName
    {
        get;
        set
        {
            // A typeface given earlier, such as the plot wide default, would otherwise hide the new name.
            if (value != field)
            {
                Font = null;
            }

            field = value;
        }
    } = Fonts.Default;

    /// <summary>Gets or sets the font size.</summary>
    public float FontSize { get; set; } = DefaultFontSize;

    /// <summary>Gets or sets a value indicating whether the text is bold.</summary>
    public bool Bold { get; set; }

    /// <summary>Gets or sets a value indicating whether the text is underlined.</summary>
    public bool Underline { get; set; }

    /// <summary>Gets or sets the underline width in pixels.</summary>
    public double UnderlineWidth { get; set; } = 1;

    /// <summary>Gets or sets the underline offset in pixels.</summary>
    public double UnderlineOffset { get; set; } = DefaultUnderlineOffset;

    /// <summary>
    /// Gets or sets manually defined line height in pixels.
    /// If not defined, the default line spacing will be used (according to the typeface, size, etc.)
    /// </summary>
    public float? LineSpacing { get; set; }

    /// <summary>Gets or sets uniform pixel padding; the getter is obsolete.</summary>
    public float Padding
    {
        [Obsolete("Get PixelPadding instead", true)]
        get => 0;
        set => PixelPadding = new(value);
    }

    // TODO: should add padding and margin
    /// <summary>Gets or sets the padding around the label contents.</summary>
    public PixelPadding PixelPadding { get; set; } = new(0, 0, 0, 0);

    /// <summary>Gets or sets both border radii in pixels.</summary>
    public float BorderRadius
    {
        get => BorderRadiusX;
        set
        {
            BorderRadiusX = value;
            BorderRadiusY = value;
        }
    }

    /// <summary>Gets or sets an image to render instead of the label text and styling.</summary>
    public Image? Image { get; set; }

    /// <summary>Gets a value indicating whether an underline should be rendered.</summary>
    private bool RenderUnderline => Underline && UnderlineWidth != 0;

    /// <summary>Use the characters in <see cref="Text"/> to determine an installed system font most likely to support this character set.</summary>
    public void SetBestFont() => FontName = Fonts.Detect(Text);

    /// <summary>Applies this label's text settings to the specified paint.</summary>
    /// <param name="paint">The paint to configure.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ApplyToPaint(Paint paint) => ApplyTextPaint(paint);

    /// <summary>Return size information for the contents of the <see cref="Text"/> property.</summary>
    /// <param name="paint">The paint used to measure the text.</param>
    /// <returns>The measured text dimensions and metrics.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public MeasuredText Measure(Paint paint) => Measure(Text, paint); // NOTE: This should never be called internally.

    /// <summary>Measures the supplied text or image.</summary>
    /// <param name="text">The text to measure.</param>
    /// <param name="paint">The paint used to measure the text.</param>
    /// <returns>The measured dimensions and metrics.</returns>
    public MeasuredText Measure(string text, Paint paint)
    {
        if (Image is null && !string.IsNullOrEmpty(text) && text.Contains('\n'))
        {
            return MeasureLines(text.Split('\n'), paint);
        }

        var measured = MeasureLine(text, paint);
        return Image is null && string.IsNullOrEmpty(text) ? measured : measured with { LineWidths = [measured.Width] };
    }

    /// <summary>
    /// Use the Label's size and <see cref="Alignment"/> to determine where it should be drawn
    /// relative to the given rectangle (aligned to the rectangle according to <paramref name="rectAlignment"/>).
    /// </summary>
    /// <param name="rect">The rectangle relative to which the label is positioned.</param>
    /// <param name="rectAlignment">The alignment within the rectangle.</param>
    /// <param name="offsetX">The horizontal offset in pixels.</param>
    /// <param name="offsetY">The vertical offset in pixels.</param>
    /// <param name="paint">The paint used to measure the label.</param>
    /// <returns>The label's render location.</returns>
    /// <exception cref="NotSupportedException">Thrown when <c>Alignment != Alignment.UpperLeft</c>.</exception>
    public Pixel GetRenderLocation(PixelRect rect, Alignment rectAlignment, float offsetX, float offsetY, Paint paint)
    {
        var textSize = MeasureSize(Text, paint);
        if (Alignment != Alignment.UpperLeft)
        {
            throw new NotSupportedException("This method only works for labels with upper-left aligned text.");
        }

        var x = GetHorizontalLocation(rect, rectAlignment, textSize.Width, offsetX);
        var y = GetVerticalLocation(rect, rectAlignment, textSize.Height, offsetY);
        return new(x, y);

        static float GetHorizontalLocation(PixelRect bounds, Alignment alignment, float textWidth, float horizontalOffset) => alignment switch
        {
            Alignment.UpperLeft or Alignment.MiddleLeft or Alignment.LowerLeft => bounds.Left + horizontalOffset,
            Alignment.UpperCenter or Alignment.MiddleCenter or Alignment.LowerCenter => bounds.BottomCenter.X - (CenterFraction * textWidth),
            Alignment.UpperRight or Alignment.MiddleRight or Alignment.LowerRight => bounds.Right - textWidth - horizontalOffset,
            _ => throw new ArgumentOutOfRangeException(nameof(alignment), alignment, "The alignment value is not supported."),
        };

        static float GetVerticalLocation(PixelRect bounds, Alignment alignment, float textHeight, float verticalOffset) => alignment switch
        {
            Alignment.UpperLeft or Alignment.UpperCenter or Alignment.UpperRight => bounds.Top + verticalOffset,
            Alignment.MiddleLeft or Alignment.MiddleCenter or Alignment.MiddleRight => bounds.LeftCenter.Y - (CenterFraction * textHeight),

            // The horizontal position has already refused an alignment that is none of the nine.
            _ => bounds.Bottom - textHeight - verticalOffset,
        };
    }

    /// <summary>Sets the label text and renders the label.</summary>
    /// <param name="canvas">The destination canvas.</param>
    /// <param name="px">The label location.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="text">The text to render.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Render(SKCanvas canvas, Pixel px, Paint paint, string text) =>
        Render(canvas, px, paint, text, true);

    /// <summary>Sets the label text and renders the label.</summary>
    /// <param name="canvas">The destination canvas.</param>
    /// <param name="px">The label location.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="text">The text to render.</param>
    /// <param name="bottom">True to use the bottom text metric; false to use the vertical offset. Defaults to true.</param>
    public void Render(SKCanvas canvas, Pixel px, Paint paint, string text, bool bottom)
    {
        Text = text;
        Render(canvas, px, paint, bottom);
    }

    /// <summary>Renders the current label text or image.</summary>
    /// <param name="canvas">The destination canvas.</param>
    /// <param name="px">The label location.</param>
    /// <param name="paint">The paint used for drawing.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Render(SKCanvas canvas, Pixel px, Paint paint) =>
        Render(canvas, px, paint, true);

    // TODO: deprecate this and require a string to be passed in
    /// <summary>Renders the current label text or image.</summary>
    /// <param name="canvas">The destination canvas.</param>
    /// <param name="px">The label location.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="bottom">True to use the bottom text metric; false to use the vertical offset. Defaults to true.</param>
    public void Render(SKCanvas canvas, Pixel px, Paint paint, bool bottom)
    {
        if (!IsVisible)
        {
            return;
        }

        if (string.IsNullOrEmpty(Text) && Image is null)
        {
            return;
        }

        var lines = Image is null && Text.Contains('\n') ? Text.Split('\n') : [];
        var measured = lines.Length == 0 ? MeasureLine(Text, paint) : MeasureLines(lines, paint);
        var textRect = measured.Rect(Alignment);

        var saved = canvas.Save();
        canvas.Translate(px.X + OffsetX, px.Y + OffsetY);
        canvas.RotateDegrees(Rotation);

        if (Image is null)
        {
            DrawBackground(canvas, px, paint, textRect);
            DrawText(canvas, lines, measured, paint, textRect, bottom);
            DrawBorder(canvas, paint, textRect);
        }
        else
        {
            Image.Render(canvas, textRect, paint, false);
        }

        canvas.RestoreToCount(saved);
        if (Image is null)
        {
            DrawPoint(canvas, px, paint);
        }
    }

    /// <summary>Finds the string with the greatest measured height.</summary>
    /// <param name="strings">The strings to measure.</param>
    /// <param name="paint">The paint used to measure the strings.</param>
    /// <returns>The first string with the greatest height and its measurement, or an empty string and zero.</returns>
    public TallestText MeasureHighestString(string[] strings, Paint paint)
    {
        var highest = FindLargestText(this, strings, paint, true);
        return new(highest.Text, highest.Extent);
    }

    /// <summary>Finds the string with the greatest measured width.</summary>
    /// <param name="strings">The strings to measure.</param>
    /// <param name="paint">The paint used to measure the strings.</param>
    /// <returns>The first string with the greatest width and its measurement, or an empty string and zero.</returns>
    public WidestText MeasureWidestString(string[] strings, Paint paint)
    {
        var widest = FindLargestText(this, strings, paint, false);
        return new(widest.Text, widest.Extent);
    }

    /// <summary>Finds the first string that measures the most in one direction.</summary>
    /// <param name="style">The style the strings are drawn with.</param>
    /// <param name="strings">The strings to measure.</param>
    /// <param name="paint">The paint used to measure the strings.</param>
    /// <param name="byHeight">Whether to compare heights instead of widths.</param>
    /// <returns>The string and its size in that direction, or an empty string and zero.</returns>
    internal static TextExtent FindLargestText(LabelStyle style, string[] strings, Paint paint, bool byHeight)
    {
        float largest = 0;
        var largestText = string.Empty;

        for (int i = 0; i < strings.Length; i++)
        {
            var extent = byHeight ? style.MeasureHeight(strings[i], paint) : style.MeasureSize(strings[i], paint).Width;
            if (!(extent > largest))
            {
                continue;
            }

            largest = extent;
            largestText = strings[i];
        }

        return new(largestText, largest);
    }

    /// <summary>Measures only the size of the text, which needs no arrays when the text has one line.</summary>
    /// <param name="text">The text to measure.</param>
    /// <param name="paint">The paint used to measure the text.</param>
    /// <returns>The same size as <see cref="Measure(string, Paint)"/>.</returns>
    internal PixelSize MeasureSize(string text, Paint paint)
    {
        if (Image is null && string.IsNullOrEmpty(text))
        {
            return new(0, 0);
        }

        if (Image is not null || text.AsSpan().IndexOf('\n') >= 0)
        {
            return Measure(text, paint).Size;
        }

        ApplyToPaint(paint);
        return new(Math.Max(0, paint.MeasureText(text).Width), paint.GetFontMetrics().LineHeight);
    }

    /// <summary>Measures only the height of the text, which does not depend on the width of any line.</summary>
    /// <param name="text">The text to measure.</param>
    /// <param name="paint">The paint used to measure the text.</param>
    /// <returns>The same height as <see cref="Measure(string, Paint)"/>.</returns>
    internal float MeasureHeight(string text, Paint paint)
    {
        if (Image is not null)
        {
            return Image.Size.Height;
        }

        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        var furtherLines = 0;
        foreach (var character in text)
        {
            if (character == '\n')
            {
                furtherLines++;
            }
        }

        ApplyToPaint(paint);
        var lineHeight = paint.GetFontMetrics().LineHeight;
        return lineHeight + ((LineSpacing ?? lineHeight) * furtherLines);
    }

    /// <summary>Configures paint for the border.</summary>
    /// <param name="paint">The paint to configure.</param>
    private void ApplyBorderPaint(Paint paint)
    {
        paint.IsStroke = true;
        paint.StrokeWidth = BorderWidth;
        paint.Color = BorderColor;
        paint.IsAntialias = AntiAliasBackground;
        paint.SKShader = null;
    }

    /// <summary>Configures paint for the shadow.</summary>
    /// <param name="paint">The paint to configure.</param>
    private void ApplyShadowPaint(Paint paint)
    {
        paint.IsStroke = false;
        paint.Color = ShadowColor;
        paint.IsAntialias = AntiAliasBackground;
        paint.SKShader = null;
    }

    /// <summary>Configures paint for the background.</summary>
    /// <param name="paint">The paint to configure.</param>
    private void ApplyBackgroundPaint(Paint paint)
    {
        paint.IsStroke = false;
        paint.Color = BackgroundColor;
        paint.IsAntialias = AntiAliasBackground;
        paint.SKShader = null;
    }

    /// <summary>Configures paint for the text.</summary>
    /// <param name="paint">The paint to configure.</param>
    private void ApplyTextPaint(Paint paint)
    {
        paint.TextAlign = HorizontalAlignment.Left;
        paint.IsStroke = false;
        paint.SKTypeface = Font ?? Fonts.GetTypeface(FontName, Bold, Italic);
        paint.TextSize = FontSize;
        paint.Color = ForeColor;
        paint.IsAntialias = AntiAliasText;
        paint.SubpixelText = SubpixelText;
        paint.SKShader = null;
        paint.SKPathEffect = LinePatternEffects.None;
    }

    /// <summary>Draws the label border.</summary>
    /// <param name="canvas">The destination canvas.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="textRect">The measured text rectangle.</param>
    private void DrawBorder(SKCanvas canvas, Paint paint, PixelRect textRect)
    {
        if (BorderWidth == 0)
        {
            return;
        }

        var backgroundRect = textRect.Expand(PixelPadding);
        ApplyBorderPaint(paint);
        Drawing.DrawRoundRectangle(canvas, backgroundRect, paint, BorderRadiusX, BorderRadiusY);
    }

    /// <summary>Measures an image, or text that has one line, without making an array for the width.</summary>
    /// <param name="text">The text to measure.</param>
    /// <param name="paint">The paint used to measure the text.</param>
    /// <returns>The measured dimensions and metrics, with no line widths.</returns>
    private MeasuredText MeasureLine(string? text, Paint paint)
    {
        if (Image is not null)
        {
            return new() { Size = Image.Size, LineHeight = Image.Height, LineWidths = [], VerticalOffset = 0, Bottom = 0, };
        }

        ApplyToPaint(paint);
        return string.IsNullOrEmpty(text)
            ? CreateMeasurement(paint, 0, 0, [])
            : CreateMeasurement(paint, Math.Max(0, paint.MeasureText(text!).Width), 1, []);
    }

    /// <summary>Measures text that has several lines.</summary>
    /// <param name="lines">The lines.</param>
    /// <param name="paint">The paint used to measure the text.</param>
    /// <returns>The measured dimensions and metrics.</returns>
    private MeasuredText MeasureLines(string[] lines, Paint paint)
    {
        ApplyToPaint(paint);
        var lineWidths = new float[lines.Length];
        float widest = 0;
        for (var i = 0; i < lines.Length; i++)
        {
            lineWidths[i] = paint.MeasureText(lines[i]).Width;
            widest = Math.Max(widest, lineWidths[i]);
        }

        return CreateMeasurement(paint, widest, lines.Length, lineWidths);
    }

    /// <summary>Puts together the measurement of some lines.</summary>
    /// <param name="paint">The paint, which is ready for the text.</param>
    /// <param name="width">The width of the widest line.</param>
    /// <param name="lineCount">The number of lines.</param>
    /// <param name="lineWidths">The width of each line.</param>
    /// <returns>The measured dimensions and metrics.</returns>
    private MeasuredText CreateMeasurement(Paint paint, float width, int lineCount, float[] lineWidths)
    {
        var font = paint.GetFontMetrics();
        var lineHeight = font.LineHeight;
        var metrics = font.Metrics;
        var height = lineCount == 0 ? 0 : lineHeight + ((LineSpacing ?? lineHeight) * (lineCount - 1));
        var verticalOffset = metrics.Top + metrics.CapHeight - (metrics.Bottom / HalfDivisor);
        return new() { Size = new(width, height), LineHeight = lineHeight, LineWidths = lineWidths, VerticalOffset = verticalOffset, Bottom = metrics.Descent, };
    }

    /// <summary>Draws the label text and any underline.</summary>
    /// <param name="canvas">The destination canvas.</param>
    /// <param name="lines">The lines when the text has several, or none.</param>
    /// <param name="measured">The measured text dimensions and metrics.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="textRect">The measured text rectangle.</param>
    /// <param name="bottom">Whether to use the bottom text metric for vertical positioning.</param>
    private void DrawText(SKCanvas canvas, string[] lines, in MeasuredText measured, Paint paint, PixelRect textRect, bool bottom)
    {
        ApplyTextPaint(paint);
        var verticalOffset = bottom ? -measured.Bottom : measured.VerticalOffset;

        if (lines.Length > 0)
        {
            DrawMultilineText(canvas, lines, measured, paint, textRect, verticalOffset);
            return;
        }

        Pixel location = new(textRect.Left, textRect.Bottom + verticalOffset);
        DrawTextLine(canvas, Text, location, paint);
    }

    /// <summary>Draws each line of a multiline label.</summary>
    /// <param name="canvas">The destination canvas.</param>
    /// <param name="lines">The lines of text to draw.</param>
    /// <param name="measured">The measured dimensions and line widths.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="textRect">The measured text rectangle.</param>
    /// <param name="verticalOffset">The vertical offset from the measured baseline.</param>
    private void DrawMultilineText(SKCanvas canvas, string[] lines, in MeasuredText measured, Paint paint, PixelRect textRect, float verticalOffset)
    {
        var lineSpacing = LineSpacing ?? measured.LineHeight;
        var horizontalFraction = Alignment.HorizontalFraction();

        for (int i = 0; i < lines.Length; i++)
        {
            var pixelX = textRect.Left + ((textRect.Width - measured.LineWidths[i]) * horizontalFraction);
            var pixelY = textRect.Top + measured.LineHeight + (i * lineSpacing) + verticalOffset;
            DrawTextLine(canvas, lines[i], new(pixelX, pixelY), paint);
        }
    }

    /// <summary>Draws a line of label text and its optional underline.</summary>
    /// <param name="canvas">The destination canvas.</param>
    /// <param name="text">The text line to draw.</param>
    /// <param name="location">The text baseline location.</param>
    /// <param name="paint">The paint used for drawing.</param>
    private void DrawTextLine(SKCanvas canvas, string text, Pixel location, Paint paint)
    {
        if (!RenderUnderline && string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        float textWidth;
        if (LabelStyle.RTLSupport)
        {
            using SKShaper shaper = new(paint.SKTypeface);
            textWidth = shaper.Shape(text, paint.SKFont).Width;
            Drawing.DrawShapedText(canvas, shaper, text, location, paint);
        }
        else
        {
            DrawGlyphs(canvas, text, location, paint);
            textWidth = RenderUnderline ? paint.MeasureText(text).Width : 0;
        }

        if (!RenderUnderline)
        {
            return;
        }

        DrawUnderline(canvas, paint, location, textWidth);
    }

    /// <summary>Draws a line of text, with the glyphs of the last time when it was drawn before.</summary>
    /// <param name="canvas">The destination canvas.</param>
    /// <param name="text">The text line to draw.</param>
    /// <param name="location">The text baseline location.</param>
    /// <param name="paint">The paint used for drawing.</param>
    private void DrawGlyphs(SKCanvas canvas, string text, Pixel location, Paint paint)
    {
        var face = TextFace.Of(paint.SKFont);
        if (DrawnTexts.Find(_state.Texts, face, text) is not { } drawn)
        {
            drawn = new(text, SKTextBlob.Create(text, paint.SKFont));
            _state = _state with { Texts = DrawnTexts.Add(_state.Texts, face, drawn) };
        }

        if (drawn.Glyphs is null)
        {
            return;
        }

        canvas.DrawText(drawn.Glyphs, location.X, location.Y, paint.SKPaint);
    }

    /// <summary>Draws an underline beneath a text line.</summary>
    /// <param name="canvas">The destination canvas.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="location">The text baseline location.</param>
    /// <param name="textWidth">The width of the rendered text.</param>
    private void DrawUnderline(SKCanvas canvas, Paint paint, Pixel location, float textWidth)
    {
        var underlineY = location.Y + (float)UnderlineOffset;
        paint.StrokeWidth = (float)UnderlineWidth;
        paint.IsStroke = true;
        PixelLine line = new(location.X, underlineY, location.X + textWidth, underlineY);
        Drawing.DrawLine(canvas, paint, line);

        // The next line of text uses the same paint.
        paint.IsStroke = false;
    }

    /// <summary>Draws the label background and shadow.</summary>
    /// <param name="canvas">The destination canvas.</param>
    /// <param name="px">The label location.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="textRect">The measured text rectangle.</param>
    private void DrawBackground(SKCanvas canvas, Pixel px, Paint paint, PixelRect textRect)
    {
        var backgroundRect = textRect.Expand(PixelPadding);
        var renderedRect = backgroundRect;

        if (ShadowColor != Colors.Transparent)
        {
            var shadowRect = backgroundRect.WithOffset(ShadowOffset);
            renderedRect = backgroundRect.Expand(shadowRect);
            ApplyShadowPaint(paint);
            Drawing.DrawRoundRectangle(canvas, shadowRect, paint, BorderRadiusX, BorderRadiusY);
        }

        if (BackgroundColor != Colors.Transparent)
        {
            ApplyBackgroundPaint(paint);
            Drawing.DrawRoundRectangle(canvas, backgroundRect, paint, BorderRadiusX, BorderRadiusY);
        }

        // The canvas is turned about the label position, so the box reported is the upright one around the turned shape.
        var turned = SKMatrix.CreateRotationDegrees(Rotation).MapRect(renderedRect.ToSKRect()).ToPixelRect();
        _state = _state with { LastRenderPixelRect = turned.WithDelta(px.X + OffsetX, px.Y + OffsetY) };
    }

    /// <summary>Draws the point marker when enabled.</summary>
    /// <param name="canvas">The destination canvas.</param>
    /// <param name="px">The marker location.</param>
    /// <param name="paint">The paint used for drawing.</param>
    private void DrawPoint(SKCanvas canvas, Pixel px, Paint paint)
    {
        if (PointSize <= 0)
        {
            return;
        }

        if (PointFilled)
        {
            FillStyle fillStyle = new() { Color = PointColor, AntiAlias = AntiAliasBackground, };

            Drawing.FillCircle(canvas, px, PointSize, fillStyle, paint);
        }
        else
        {
            LineStyle lineStyle = new() { Width = 1, Color = PointColor, AntiAlias = AntiAliasBackground, };

            Drawing.DrawCircle(canvas, px, PointSize, lineStyle, paint);
        }
    }
}
