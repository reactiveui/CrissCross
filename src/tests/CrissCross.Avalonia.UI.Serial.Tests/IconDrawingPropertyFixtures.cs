// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using FontIcon = CrissCross.Reactive.Avalonia.UI.Controls.FontIcon;
using IconElement = CrissCross.Reactive.Avalonia.UI.Controls.IconElement;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
using FontIcon = CrissCross.Avalonia.UI.Controls.FontIcon;
using IconElement = CrissCross.Avalonia.UI.Controls.IconElement;
#endif
using Border = Avalonia.Controls.Border;
using Control = Avalonia.Controls.Control;
using Size = Avalonia.Size;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the icon drawing tests share.</summary>
internal static class IconDrawingPropertyFixtures
{
    /// <summary>The number of samples.</summary>
    internal const int Samples = 30;

    /// <summary>The side of the drawing surface.</summary>
    internal const int Side = 48;

    /// <summary>The largest size of an icon.</summary>
    internal const int Largest = 24;

    /// <summary>The smallest size of an icon.</summary>
    internal const int Smallest = 10;

    /// <summary>The number of the last kind of icon value or constructor which is accepted or takes a fill.</summary>
    internal const int WithFill = 2;

    /// <summary>The size a symbol icon made from a symbol alone has.</summary>
    internal const double SymbolSize = 14;

    /// <summary>Checks a value is refused as an icon.</summary>
    /// <param name="owner">The object it is set on.</param>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when it is refused.</returns>
    internal static bool IsRefused(AvaloniaObject owner, object? value)
    {
        try
        {
            _ = IconElement.Coerce(owner, value);
            return false;
        }
        catch (ArgumentException e)
        {
            return e.ParamName is "baseValue";
        }
    }

    /// <summary>Draws a control and compares the picture with a blank one.</summary>
    /// <param name="control">The control.</param>
    /// <param name="size">The room it asked for.</param>
    /// <returns><see langword="true"/> when anything was drawn.</returns>
    internal static bool Draws(Control control, Size size)
    {
        control.Arrange(new(size));
        using var blank = new RenderTargetBitmap(new(Side, Side));
        using (var context = blank.CreateDrawingContext())
        {
            context.FillRectangle(Brushes.Transparent, new(0, 0, Side, Side));
        }

        using var drawn = new RenderTargetBitmap(new(Side, Side));
        using (var context = drawn.CreateDrawingContext())
        {
            context.FillRectangle(Brushes.Transparent, new(0, 0, Side, Side));
            control.Render(context);
        }

        using var before = new MemoryStream();
        using var after = new MemoryStream();
        blank.Save(before, new PngBitmapEncoderOptions());
        drawn.Save(after, new PngBitmapEncoderOptions());
        return !before.ToArray().AsSpan().SequenceEqual(after.ToArray());
    }

    /// <summary>A source which gives one icon.</summary>
    /// <param name="icon">The icon.</param>
    [System.Diagnostics.DebuggerDisplay("Source")]
    internal sealed class Source(IIconElement icon) : IconSource
    {
        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public override IIconElement CreateIconElement() => icon;
    }

    /// <summary>An icon which wraps a source.</summary>
    [System.Diagnostics.DebuggerDisplay("SourceElement")]
    internal sealed class SourceElement : IconSourceElement;

    /// <summary>A plain icon.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedElement")]
    internal sealed class ExposedElement : IconElement;

    /// <summary>A font icon which counts its layout and drawing.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedFontIcon: {Glyph}")]
    internal sealed class ExposedFontIcon : FontIcon
    {
        /// <summary>Gets the measurements.</summary>
        internal int Measures { get; private set; }

        /// <summary>Gets the drawings.</summary>
        internal int Renders { get; private set; }

        /// <inheritdoc/>
        public override void Render(DrawingContext context)
        {
            if (context is not null)
            {
                Renders++;
            }

            base.Render(context!);
        }

        /// <summary>Asks how much room it needs.</summary>
        /// <returns>The room.</returns>
        internal Size Room()
        {
            Measure(Size.Infinity);
            return DesiredSize;
        }

        /// <inheritdoc/>
        protected override Size MeasureOverride(Size availableSize)
        {
            if (availableSize.Width > 0)
            {
                Measures++;
            }

            return base.MeasureOverride(availableSize);
        }
    }

    /// <summary>A path icon which counts its layout and drawing.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedPathIcon")]
    internal sealed class ExposedPathIcon : PathIcon
    {
        /// <summary>Gets the measurements.</summary>
        internal int Measures { get; private set; }

        /// <summary>Gets the drawings.</summary>
        internal int Renders { get; private set; }

        /// <inheritdoc/>
        public override void Render(DrawingContext context)
        {
            if (context is not null)
            {
                Renders++;
            }

            base.Render(context!);
        }

        /// <summary>Asks how much room it needs.</summary>
        /// <returns>The room.</returns>
        internal Size Room()
        {
            Measure(Size.Infinity);
            return DesiredSize;
        }

        /// <inheritdoc/>
        protected override Size MeasureOverride(Size availableSize)
        {
            if (availableSize.Width > 0)
            {
                Measures++;
            }

            return base.MeasureOverride(availableSize);
        }
    }

    /// <summary>An image icon which counts its layout and drawing.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedImageIcon")]
    internal sealed class ExposedImageIcon : ImageIcon
    {
        /// <summary>Gets the measurements.</summary>
        internal int Measures { get; private set; }

        /// <summary>Gets the drawings.</summary>
        internal int Renders { get; private set; }

        /// <inheritdoc/>
        public override void Render(DrawingContext context)
        {
            if (context is not null)
            {
                Renders++;
            }

            base.Render(context!);
        }

        /// <summary>Asks how much room it needs.</summary>
        /// <returns>The room.</returns>
        internal Size Room()
        {
            Measure(Size.Infinity);
            return DesiredSize;
        }

        /// <inheritdoc/>
        protected override Size MeasureOverride(Size availableSize)
        {
            if (availableSize.Width > 0)
            {
                Measures++;
            }

            return base.MeasureOverride(availableSize);
        }
    }

    /// <summary>A symbol icon which can be initialized by hand.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedSymbolIcon: {Symbol}")]
    internal sealed class ExposedSymbolIcon : SymbolIcon
    {
        /// <summary>Gets the initializations.</summary>
        internal int Runs { get; private set; }

        /// <summary>Initializes it.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Initialize() => OnInitialized();

        /// <inheritdoc/>
        protected override void OnInitialized()
        {
            if (Every.Ran(base.OnInitialized))
            {
                Runs++;
            }
        }
    }
}
