// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Animations;
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;
using CrissCross.Reactive.WinUI.UI.Hardware;
using CrissCross.Reactive.WinUI.UI.Markup;
using CrissCross.Reactive.WinUI.UI.Storage;
using CrissCross.Reactive.WinUI.UI.TaskBar;
using Border = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Animations;
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.BBCode;
using CrissCross.WinUI.UI.Hardware;
using CrissCross.WinUI.UI.Markup;
using CrissCross.WinUI.UI.Storage;
using CrissCross.WinUI.UI.TaskBar;
using Border = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>WinUiValueConverters</c>.</summary>
public sealed class WinUiValueConvertersPropertyTests
{
    /// <summary>The options the converters are added to.</summary>
    private static readonly JsonSerializerOptions SharedOptions = new();

    /// <summary>Each WinUI value type reads back what was written.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddTo_RoundTripsEachType() =>
        await Assert.That(await UiProperty.Sample(
            static () =>
            {
                var options = SharedOptions;
                WinUiValueConverters.AddTo(options.Converters);
                return options;
            },
            Gen.Select(Gen.Int[0, 1000], Gen.Int[0, 1000], Gen.Int[0, 1000], Gen.Int[0, 1000], Gen.Byte, Drawn.Of),
            static (options, value) =>
            {
                var (a, b, c, d, channel) = value;
                return Same(new Windows.Foundation.Point(a, b), options)
                    && Same(new Windows.Foundation.Size(a, b), options)
                    && Same(new Windows.Foundation.Rect(a, b, c, d), options)
                    && Same(new Thickness(a, b, c, d), options)
                    && Same(new CornerRadius(a, b, c, d), options)
                    && Same(new GridLength(a, GridUnitType.Star), options)
                    && Same(Color.FromArgb(channel, (byte)a, (byte)b, (byte)c), options);
            })).IsTrue();

    /// <summary>Writes a value and reads it again.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value.</param>
    /// <param name="options">The converters.</param>
    /// <returns>Whether the value read is equal.</returns>
    private static bool Same<T>(T value, JsonSerializerOptions options)
    {
        var converter = (System.Text.Json.Serialization.JsonConverter<T>)options.GetConverter(typeof(T));
        using var written = new MemoryStream();
        using (var writer = new Utf8JsonWriter(written))
        {
            converter.Write(writer, value, options);
        }

        var reader = new Utf8JsonReader(written.ToArray());
        _ = reader.Read();
        return EqualityComparer<T>.Default.Equals(converter.Read(ref reader, typeof(T), options), value);
    }
}
