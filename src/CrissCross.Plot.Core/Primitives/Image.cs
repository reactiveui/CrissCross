// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CrissCross.Plot.IO;

namespace CrissCross.Plot;

/// <summary>Bitmap representation of an image with helper methods for manipulating the image and enabling IO with other platforms.</summary>
[System.Diagnostics.DebuggerDisplay("Image: {Width}")]
public class Image : IDisposable
{
    /// <summary>The quality used when none is given.</summary>
    private const int DefaultQuality = 100;

    /// <summary>The quality used when none is given.</summary>
    private const int DefaultSaveJpegQuality = 85;

    /// <summary>The quality used when none is given.</summary>
    private const int DefaultSaveWebpQuality = 85;

    /// <summary>The quality used when none is given.</summary>
    private const int DefaultSaveQuality = 85;

    /// <summary>Number of color channels in an RGB pixel.</summary>
    private const int RgbChannelCount = 3;

    /// <summary>Bit shift for the green channel in packed pixels.</summary>
    private const int GreenChannelShift = 8;

    /// <summary>Bit shift for the blue channel in packed pixels.</summary>
    private const int RedChannelShift = 16;

    /// <summary>Bit shift for the alpha channel in packed pixels.</summary>
    private const int AlphaChannelShift = 24;

    /// <summary>Byte offset of the green component in a pixel.</summary>
    private const int GreenPixelOffset = 1;

    /// <summary>Byte offset of the red component in a pixel.</summary>
    private const int RedPixelOffset = 2;

    /// <summary>Divisor used to calculate the mean of RGB color channels.</summary>
    private const int RgbChannelDivisor = RgbChannelCount;

    /// <summary>The limits this image was made with, or <see langword="null"/> to follow the default.</summary>
    private readonly PlotResourceLimits? _limits;

    /// <summary>What changes as this is used.</summary>
    private ImageState _state;

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="surface">The surface to snapshot.</param>
    public Image(SKSurface surface)
    {
        ArgumentExceptionHelper.ThrowIfNull(surface);
        SKImage = surface.Snapshot();
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="filename">The image file path.</param>
    /// <exception cref="FileNotFoundException">Thrown when <c>!File.Exists(filename)</c>.</exception>
    public Image(string filename)
        : this(filename, (PlotResourceLimits?)null)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class from a file, within limits of its own.</summary>
    /// <param name="filename">The image file path.</param>
    /// <param name="limits">The limits, or <see langword="null"/> to follow <see cref="PlotResourceLimits.Default"/>.</param>
    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The picture has too many pixels.</exception>
    public Image(string filename, PlotResourceLimits? limits)
    {
        if (!File.Exists(filename))
        {
            throw new FileNotFoundException(filename);
        }

        var bytes = File.ReadAllBytes(filename);
        _limits = limits;
        SKImage = Decode(bytes, limits);
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="bytes">The encoded image data.</param>
    public Image(byte[] bytes)
        : this(bytes, (PlotResourceLimits?)null)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class from encoded data, within limits of its own.</summary>
    /// <param name="bytes">The encoded image data.</param>
    /// <param name="limits">The limits, or <see langword="null"/> to follow <see cref="PlotResourceLimits.Default"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The picture has too many pixels.</exception>
    public Image(byte[] bytes, PlotResourceLimits? limits)
    {
        ArgumentExceptionHelper.ThrowIfNull(bytes);
        _limits = limits;
        SKImage = Decode(bytes, limits);
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="bmp">The bitmap to copy.</param>
    public Image(SKBitmap bmp)
    {
        ArgumentExceptionHelper.ThrowIfNull(bmp);
        SKImage = SKImage.FromBitmap(bmp);
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    public Image(int width, int height)
        : this(width, height, Colors.Black)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="size">The image dimensions in pixels.</param>
    public Image(PixelSize size)
        : this((int)size.Width, (int)size.Height, Colors.Black)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <param name="color">The initial fill color.</param>
    /// <exception cref="ArgumentOutOfRangeException">The image would have too many pixels.</exception>
    public Image(int width, int height, Color color)
        : this(width, height, color, null)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class of one color, within limits of its own.</summary>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <param name="color">The initial fill color.</param>
    /// <param name="limits">The limits, or <see langword="null"/> to follow <see cref="PlotResourceLimits.Default"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The image would have too many pixels.</exception>
    public Image(int width, int height, Color color, PlotResourceLimits? limits)
    {
        (limits ?? PlotResourceLimits.Default).ThrowIfTooManyPixels(width, height, nameof(width));
        _limits = limits;
        using var surface = Surfaces.Create(new(width, height));
        surface.Canvas.Clear(color.ToSKColor());
        SKImage = surface.Snapshot();
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="pixelArray">The grayscale value for each pixel.</param>
    public Image(RectangularGrid<byte> pixelArray)
    {
        ArgumentExceptionHelper.ThrowIfNull(pixelArray);
        var height = pixelArray.GetLength(0);
        var width = pixelArray.GetLength(1);
        using var bitmap = CreateBitmap(width, height);
        var pixels = MemoryMarshal.Cast<byte, uint>(bitmap.GetPixelSpan());
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var value = pixelArray[y, x];
                pixels[(y * width) + x] = PackOpaque(value, value, value);
            }
        }

        SKImage = Share(bitmap);
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="pixelArray">The color channel values for each pixel.</param>
    public Image(RectangularGrid<Color> pixelArray)
    {
        ArgumentExceptionHelper.ThrowIfNull(pixelArray);
        var height = pixelArray.GetLength(0);
        var width = pixelArray.GetLength(1);
        using var bitmap = CreateBitmap(width, height);
        var pixels = MemoryMarshal.Cast<byte, uint>(bitmap.GetPixelSpan());
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var color = pixelArray[y, x];
                pixels[(y * width) + x] = PackOpaque(color.Red, color.Green, color.Blue);
            }
        }

        SKImage = Share(bitmap);
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class that keeps the limits of what drew it.</summary>
    /// <param name="surface">The surface to snapshot.</param>
    /// <param name="limits">The limits, or <see langword="null"/> to follow the default.</param>
    internal Image(SKSurface surface, PlotResourceLimits? limits)
        : this(surface)
    {
        _limits = limits;
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class that keeps the limits of what it came from.</summary>
    /// <param name="bitmap">The bitmap to copy.</param>
    /// <param name="limits">The limits, or <see langword="null"/> to follow the default.</param>
    internal Image(SKBitmap bitmap, PlotResourceLimits? limits)
        : this(bitmap)
    {
        _limits = limits;
    }

    /// <summary>Gets the width of the image in pixels.</summary>
    public int Width => SKImage.Width;

    /// <summary>Gets the height of the image in pixels.</summary>
    public int Height => SKImage.Height;

    /// <summary>Gets the image dimensions in pixels.</summary>
    public PixelSize Size => new(Width, Height);

    /// <summary>Gets the pixel channel ordering used by the image.</summary>
    public PixelFormat PixelFormat =>
        SKImage.ColorType switch
        {
            // ARGB and BGRA are the same bytes interpreted with different endianness.
            SKColorType.Bgra8888 => PixelFormat.Bgra8888,
            SKColorType.Rgba8888 => PixelFormat.Rgba8888,
            _ => PixelFormat.Unknown
        };

    /// <summary>Gets the image alpha representation.</summary>
    public AlphaType AlphaType => ToAlphaType(SKImage.AlphaType);

    /// <summary>Gets the underlying Skia image.</summary>
    internal SKImage SKImage
    {
        get
        {
            // Skia reads freed memory, and ends the process, if a disposed picture is handed to it.
            ObjectDisposedExceptionHelper.ThrowIf(_state.IsDisposed, this);
            return field;
        }
    }

    /// <summary>Encodes the image as a platform-independent byte array.</summary>
    /// <returns>The encoded image bytes.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public byte[] GetImageBytes() =>
        GetImageBytes(ImageFormat.Png, DefaultQuality);

    /// <summary>Encodes the image as a platform-independent byte array.</summary>
    /// <param name="format">The desired encoded image format.</param>
    /// <returns>The encoded image bytes.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public byte[] GetImageBytes(ImageFormat format) =>
        GetImageBytes(format, DefaultQuality);

    /// <summary>Encodes the image as a platform-independent byte array.</summary>
    /// <param name="format">The desired encoded image format.</param>
    /// <param name="quality">The quality value used by lossy encoders.</param>
    /// <returns>The encoded image bytes.</returns>
    public byte[] GetImageBytes(ImageFormat format, int quality)
    {
        var encodedFormat = format.ToSKFormat();

        if (format == ImageFormat.Bmp)
        {
            return GetBitmapBytes();
        }

        using var encodedData = SKImage.Encode(encodedFormat, quality);
        return encodedData.ToArray();
    }

    /// <summary>Saves the image as a JPEG file.</summary>
    /// <param name="path">The destination path.</param>
    /// <returns>Information about the saved file.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public SavedImageInfo SaveJpeg(string path) =>
        SaveJpeg(path, DefaultSaveJpegQuality);

    /// <summary>Saves the image as a JPEG file.</summary>
    /// <param name="path">The destination path.</param>
    /// <param name="quality">The JPEG quality from 0 to 100.</param>
    /// <returns>Information about the saved file.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public SavedImageInfo SaveJpeg(string path, int quality) => Write(path, GetImageBytes(ImageFormat.Jpeg, quality));

    /// <summary>Saves the image as a PNG file.</summary>
    /// <param name="path">The destination path.</param>
    /// <returns>Information about the saved file.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public SavedImageInfo SavePng(string path) => Write(path, GetImageBytes());

    /// <summary>Saves the image as a BMP file.</summary>
    /// <param name="path">The destination path.</param>
    /// <returns>Information about the saved file.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public SavedImageInfo SaveBmp(string path) => Write(path, GetImageBytes(ImageFormat.Bmp));

    /// <summary>Saves the image as a WebP file.</summary>
    /// <param name="path">The destination path.</param>
    /// <returns>Information about the saved file.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public SavedImageInfo SaveWebp(string path) =>
        SaveWebp(path, DefaultSaveWebpQuality);

    /// <summary>Saves the image as a WebP file.</summary>
    /// <param name="path">The destination path.</param>
    /// <param name="quality">The WebP quality from 0 to 100.</param>
    /// <returns>Information about the saved file.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public SavedImageInfo SaveWebp(string path, int quality) => Write(path, GetImageBytes(ImageFormat.Webp, quality));

    /// <summary>Saves the image using the requested format.</summary>
    /// <param name="path">The destination path.</param>
    /// <returns>Information about the saved file.</returns>
    /// <exception cref="ArgumentException">An argument is not valid.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public SavedImageInfo Save(string path) =>
        Save(path, ImageFormat.Png, DefaultSaveQuality);

    /// <summary>Saves the image using the requested format.</summary>
    /// <param name="path">The destination path.</param>
    /// <param name="format">The output image format.</param>
    /// <returns>Information about the saved file.</returns>
    /// <exception cref="ArgumentException">An argument is not valid.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public SavedImageInfo Save(string path, ImageFormat format) =>
        Save(path, format, DefaultSaveQuality);

    /// <summary>Saves the image using the requested format.</summary>
    /// <param name="path">The destination path.</param>
    /// <param name="format">The output image format.</param>
    /// <param name="quality">The quality value used by lossy encoders.</param>
    /// <returns>Information about the saved file.</returns>
    /// <exception cref="ArgumentException">An argument is not valid.</exception>
    public SavedImageInfo Save(string path, ImageFormat format, int quality) => format switch
        {
            ImageFormat.Png => SavePng(path),
            ImageFormat.Jpeg => SaveJpeg(path, quality),
            ImageFormat.Webp => SaveWebp(path, quality),
            ImageFormat.Bmp => SaveBmp(path),
            _ => throw new ArgumentException($"Unsupported image format: {format}"),
        };

    /// <summary>Releases the image resources.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Draws the image onto the specified canvas.</summary>
    /// <param name="canvas">The destination canvas.</param>
    /// <param name="target">The destination rectangle.</param>
    /// <param name="paint">The paint settings.</param>
    /// <param name="antiAlias">Whether to use antialiasing while resizing.</param>
    public void Render(SKCanvas canvas, PixelRect target, Paint paint, bool antiAlias)
    {
        paint.Color = Colors.White;
        paint.SetResizeFilter(antiAlias ? ResizeFilter.Bicubic : ResizeFilter.NearestNeighbor);
        paint.IsAntialias = antiAlias;
        Drawing.DrawImage(canvas, SKImage, target, paint);
    }

    /// <summary>Returns the image as a two-dimensional grayscale byte array.</summary>
    /// <returns>A grayscale value for each pixel, indexed by row then column.</returns>
    public RectangularGrid<byte> GetArrayGrayscale()
    {
        using var bmp = ReadPixels(SKImage);

        ReadOnlySpan<byte> pixelBytes = bmp.GetPixelSpan();
        var grayscaleBytes = new RectangularGrid<byte>(bmp.Height, bmp.Width);
        for (int y = 0; y < bmp.Height; y++)
        {
            for (int x = 0; x < bmp.Width; x++)
            {
                var offset = ((y * bmp.Width) + x) * bmp.BytesPerPixel;
                var blue = pixelBytes[offset];
                var green = pixelBytes[offset + GreenPixelOffset];
                var red = pixelBytes[offset + RedPixelOffset];
                grayscaleBytes[y, x] = (byte)((red + green + blue) / RgbChannelDivisor);
            }
        }

        return grayscaleBytes;
    }

    /// <summary>Returns the image as a rectangular grid of RGB colors.</summary>
    /// <returns>Color channel values for each pixel, indexed by row then column.</returns>
    public RectangularGrid<Color> GetArrayRGB()
    {
        using var bmp = ReadPixels(SKImage);

        ReadOnlySpan<byte> pixelBytes = bmp.GetPixelSpan();
        var rgbBytes = new RectangularGrid<Color>(bmp.Height, bmp.Width);
        for (int y = 0; y < bmp.Height; y++)
        {
            for (int x = 0; x < bmp.Width; x++)
            {
                var offset = ((y * bmp.Width) + x) * bmp.BytesPerPixel;

                // The bitmap stores each pixel as blue, green then red.
                var blue = pixelBytes[offset];
                var green = pixelBytes[offset + GreenPixelOffset];
                var red = pixelBytes[offset + RedPixelOffset];
                rgbBytes[y, x] = new(red, green, blue);
            }
        }

        return rgbBytes;
    }

    /// <summary>Returns a new image with brightness and contrast scaled to the data range.</summary>
    /// <returns>An image with its brightest color channel mapped to the maximum byte value.</returns>
    public Image GetAutoscaledImage()
    {
        var values = GetArrayRGB();

        byte maxValue = 0;
        for (int y = 0; y < values.GetLength(0); y++)
        {
            for (int x = 0; x < values.GetLength(1); x++)
            {
                var color = values[y, x];
                maxValue = Math.Max(maxValue, Math.Max(color.Red, Math.Max(color.Green, color.Blue)));
            }
        }

        if (maxValue == 0)
        {
            return new(values);
        }

        for (int y = 0; y < values.GetLength(0); y++)
        {
            for (int x = 0; x < values.GetLength(1); x++)
            {
                var color = values[y, x];
                values[y, x] = new(
                    (byte)((double)color.Red / maxValue * byte.MaxValue),
                    (byte)((double)color.Green / maxValue * byte.MaxValue),
                    (byte)((double)color.Blue / maxValue * byte.MaxValue));
            }
        }

        return new(values);
    }

    /// <summary>Returns an image scaled uniformly by the specified factor.</summary>
    /// <param name="scale">The factor applied to both dimensions.</param>
    /// <returns>The scaled image.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Image Scaled(double scale) =>
        Scaled(scale, true);

    /// <summary>Returns an image scaled uniformly by the specified factor.</summary>
    /// <param name="scale">The factor applied to both dimensions.</param>
    /// <param name="antiAlias">Whether to use antialiasing while resizing.</param>
    /// <returns>The scaled image.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Image Scaled(double scale, bool antiAlias) => Scaled(scale, scale, antiAlias);

    /// <summary>Returns an image scaled by the specified horizontal and vertical factors.</summary>
    /// <param name="scaleX">The factor applied to the width.</param>
    /// <param name="scaleY">The factor applied to the height.</param>
    /// <returns>The scaled image.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Image Scaled(double scaleX, double scaleY) =>
        Scaled(scaleX, scaleY, true);

    /// <summary>Returns an image scaled by the specified horizontal and vertical factors.</summary>
    /// <param name="scaleX">The factor applied to the width.</param>
    /// <param name="scaleY">The factor applied to the height.</param>
    /// <param name="antiAlias">Whether to use antialiasing while resizing.</param>
    /// <returns>The scaled image.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Image Scaled(double scaleX, double scaleY, bool antiAlias) => Resized((int)(scaleX * Width), (int)(scaleY * Height), antiAlias);

    /// <summary>Returns an image resized to the specified dimensions.</summary>
    /// <param name="newWidth">The output width in pixels.</param>
    /// <param name="newHeight">The output height in pixels.</param>
    /// <returns>The resized image.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Image Resized(int newWidth, int newHeight) =>
        Resized(newWidth, newHeight, true);

    /// <summary>Returns an image resized to the specified dimensions.</summary>
    /// <param name="newWidth">The output width in pixels.</param>
    /// <param name="newHeight">The output height in pixels.</param>
    /// <param name="antiAlias">Whether to use antialiasing while resizing.</param>
    /// <returns>The resized image.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Image Resized(int newWidth, int newHeight, bool antiAlias) => Resized(newWidth, newHeight, antiAlias, _limits);

    /// <summary>Returns an image resized to the specified dimensions, within limits of its own.</summary>
    /// <param name="newWidth">The output width in pixels.</param>
    /// <param name="newHeight">The output height in pixels.</param>
    /// <param name="antiAlias">Whether to use antialiasing while resizing.</param>
    /// <param name="limits">The limits, or <see langword="null"/> to follow <see cref="PlotResourceLimits.Default"/>.</param>
    /// <returns>The resized image.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The image would have too many pixels.</exception>
    public Image Resized(int newWidth, int newHeight, bool antiAlias, PlotResourceLimits? limits)
    {
        (limits ?? PlotResourceLimits.Default).ThrowIfTooManyPixels(newWidth, newHeight, nameof(newWidth));
        PixelRect newRect = new(0, newWidth, newHeight, 0);

        using var paint = Paint.NewDisposablePaint();
        paint.SetResizeFilter(antiAlias ? ResizeFilter.Bicubic : ResizeFilter.NearestNeighbor);
        using var targetBitmap = CreateBitmap(newWidth, newHeight);
        using SKCanvas targetCanvas = new(targetBitmap);
        Drawing.DrawImage(targetCanvas, SKImage, newRect, paint);

        targetCanvas.Flush();
        return new(targetBitmap, limits);
    }

    /// <summary>Writes encoded image bytes to a file.</summary>
    /// <param name="path">The destination path.</param>
    /// <param name="bytes">The encoded image.</param>
    /// <returns>Information about the saved file.</returns>
    internal static SavedImageInfo Write(string path, byte[] bytes)
    {
        File.WriteAllBytes(path, bytes);
        return new(path, bytes.Length);
    }

    /// <summary>Converts a Skia alpha type.</summary>
    /// <param name="alphaType">The Skia alpha type.</param>
    /// <returns>The matching alpha type, or unknown.</returns>
    internal static AlphaType ToAlphaType(SKAlphaType alphaType) => alphaType switch
    {
        SKAlphaType.Opaque => AlphaType.Opaque,
        SKAlphaType.Premul => AlphaType.Premultiplied,
        SKAlphaType.Unpremul => AlphaType.Unpremultiplied,
        _ => AlphaType.Unknown
    };

    /// <summary>Releases managed image resources.</summary>
    /// <param name="disposing"><see langword="true"/> when called by <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (_state.IsDisposed || !disposing)
        {
            return;
        }

        SKImage.Dispose();
        _state = _state with { IsDisposed = true };
    }

    /// <summary>Creates bitmap-encoded bytes from a Skia image.</summary>
    /// <param name="image">The image to encode.</param>
    /// <returns>The BMP file bytes.</returns>
    private static byte[] GetBitmapBytes(SKImage image)
    {
        using var bitmap = ReadPixels(image);
        ReadOnlySpan<byte> pixels = bitmap.GetPixelSpan();
        var bitmapBytes = new byte[BitmapHeader.FileHeaderSize + pixels.Length];
        MemoryMarshal.Cast<byte, BitmapHeader>(bitmapBytes.AsSpan(0, BitmapHeader.FileHeaderSize))[0] = new(image.Width, image.Height);
        pixels.CopyTo(bitmapBytes.AsSpan(BitmapHeader.FileHeaderSize));
        return bitmapBytes;
    }

    /// <summary>Copies the pixels of an image in blue, green, red, alpha order, whatever order this platform prefers.</summary>
    /// <param name="image">The image.</param>
    /// <returns>A bitmap that the caller disposes.</returns>
    private static SKBitmap ReadPixels(SKImage image)
    {
        SKBitmap bitmap = new(new SKImageInfo(image.Width, image.Height, SKColorType.Bgra8888, SKAlphaType.Premul));
        RequireSuccess(image.ReadPixels(bitmap.Info, bitmap.GetPixels(), bitmap.RowBytes, 0, 0));
        return bitmap;
    }

    /// <summary>Creates an empty bitmap that holds blue, green, red and alpha.</summary>
    /// <param name="width">The width, in pixels.</param>
    /// <param name="height">The height, in pixels.</param>
    /// <returns>The bitmap.</returns>
    private static SKBitmap CreateBitmap(int width, int height) => new(new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul));

    /// <summary>Makes an image from a finished bitmap without copying its pixels.</summary>
    /// <param name="bitmap">The bitmap, which can no longer change.</param>
    /// <returns>The image.</returns>
    private static SKImage Share(SKBitmap bitmap)
    {
        bitmap.SetImmutable();
        return SKImage.FromBitmap(bitmap);
    }

    /// <summary>Packs an opaque color in blue, green, red, alpha order.</summary>
    /// <param name="red">The red channel.</param>
    /// <param name="green">The green channel.</param>
    /// <param name="blue">The blue channel.</param>
    /// <returns>The packed color.</returns>
    private static uint PackOpaque(byte red, byte green, byte blue) =>
        blue | ((uint)green << GreenChannelShift) | ((uint)red << RedChannelShift) | ((uint)byte.MaxValue << AlphaChannelShift);

    /// <summary>Decodes a picture file.</summary>
    /// <param name="bytes">The contents of the file.</param>
    /// <param name="limits">The limits, or <see langword="null"/> to follow the default.</param>
    /// <returns>The image.</returns>
    /// <exception cref="ArgumentException">The bytes are not a picture that can be read.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The picture has too many pixels.</exception>
    private static SKImage Decode(byte[] bytes, PlotResourceLimits? limits)
    {
        var effective = limits ?? PlotResourceLimits.Default;
        var image = SKImage.FromEncodedData(bytes) ?? throw new ArgumentException("The data is not a picture that can be read.", nameof(bytes));

        // A small file can claim a huge picture; the pixels are only unpacked when first read, so it is refused before then.
        try
        {
            effective.ThrowIfTooManyPixels(image.Width, image.Height, nameof(bytes));
        }
        catch (ArgumentOutOfRangeException)
        {
            image.Dispose();
            throw;
        }

        return image;
    }

    /// <summary>Reports that SkiaSharp could not copy pixels.</summary>
    /// <param name="succeeded">Whether it could.</param>
    /// <exception cref="InvalidOperationException">SkiaSharp could not copy the pixels.</exception>
    [ExcludeFromCodeCoverage]
    private static void RequireSuccess(bool succeeded)
    {
        if (succeeded)
        {
            return;
        }

        throw new InvalidOperationException("SkiaSharp could not copy the pixels.");
    }

    /// <summary>Returns the image as BMP-encoded bytes.</summary>
    /// <returns>The BMP file bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private byte[] GetBitmapBytes() => GetBitmapBytes(SKImage);
}
