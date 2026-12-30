// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Media.Animation;
using CrissCross.SettingsStorage;
using Color = System.Windows.Media.Color;
using DataGridLength = System.Windows.Controls.DataGridLength;
using DataGridLengthUnitType = System.Windows.Controls.DataGridLengthUnitType;
using FontFamily = System.Windows.Media.FontFamily;
using GridLength = System.Windows.GridLength;
using GridUnitType = System.Windows.GridUnitType;
using Matrix = System.Windows.Media.Matrix;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Storage;
#else
namespace CrissCross.WPF.UI.Storage;
#endif

/// <summary>Converters for the framework values that the serializer cannot rebuild from their properties.</summary>
/// <remarks>The property names are those the serializer wrote for these types, so existing files are still read.</remarks>
internal static class WpfValueConverters
{
    /// <summary>The place of the third number.</summary>
    private const int Third = 2;

    /// <summary>The place of the fourth number.</summary>
    private const int Fourth = 3;

    /// <summary>The place of the fifth number.</summary>
    private const int Fifth = 4;

    /// <summary>The place of the sixth number.</summary>
    private const int Sixth = 5;

    /// <summary>The name of a time span.</summary>
    private const string Time = "TimeSpan";

    /// <summary>Adds the converters.</summary>
    /// <param name="converters">The list to add them to.</param>
    internal static void AddTo(IList<JsonConverter> converters)
    {
        AddGeometry(converters);
        AddLayout(converters);
        converters.Add(new DurationJsonConverter());
        converters.Add(new ObjectJsonConverter<KeyTime>(ReadKeyTime, WriteKeyTime));
        AddAppearance(converters);
    }

    /// <summary>Adds the converters of places, sizes and areas.</summary>
    /// <param name="converters">The list to add them to.</param>
    private static void AddGeometry(IList<JsonConverter> converters)
    {
        string[] position = [nameof(Point.X), nameof(Point.Y)];
        string[] size = [nameof(Size.Width), nameof(Size.Height)];
        converters.Add(new NumbersJsonConverter<Vector>(position, static n => new(n[0], n[1]), static v => [v.X, v.Y]));
        converters.Add(new NumbersJsonConverter<Int32Rect>(
            [.. position, .. size],
            static n => new((int)n[0], (int)n[1], (int)n[Third], (int)n[Fourth]),
            static v => [v.X, v.Y, v.Width, v.Height]));
        converters.Add(new NumbersJsonConverter<Matrix>(
            [nameof(Matrix.M11), nameof(Matrix.M12), nameof(Matrix.M21), nameof(Matrix.M22), nameof(Matrix.OffsetX), nameof(Matrix.OffsetY)],
            static n => new(n[0], n[1], n[Third], n[Fourth], n[Fifth], n[Sixth]),
            static v => [v.M11, v.M12, v.M21, v.M22, v.OffsetX, v.OffsetY]));
    }

    /// <summary>Adds the converters of the values that lay out elements.</summary>
    /// <param name="converters">The list to add them to.</param>
    private static void AddLayout(IList<JsonConverter> converters)
    {
        LayoutValueConverters.AddTo(converters);
        converters.Add(new NumbersJsonConverter<DataGridLength>(
            [nameof(DataGridLength.Value), nameof(DataGridLength.UnitType), nameof(DataGridLength.DesiredValue), nameof(DataGridLength.DisplayValue)],
            static n => new(n[0], (DataGridLengthUnitType)(int)n[1], n[Third], n[Fourth]),
            static v => [v.Value, (int)v.UnitType, v.DesiredValue, v.DisplayValue]));
    }

    /// <summary>Adds the converters of colors and fonts.</summary>
    /// <param name="converters">The list to add them to.</param>
    private static void AddAppearance(IList<JsonConverter> converters)
    {
        // A color is equal to another only when its scRGB channels are, so those are the numbers kept.
        converters.Add(new NumbersJsonConverter<Color>(
            [nameof(Color.ScA), nameof(Color.ScR), nameof(Color.ScG), nameof(Color.ScB)],
            static n => Color.FromScRgb((float)n[0], (float)n[1], (float)n[Third], (float)n[Fourth]),
            static v => [v.ScA, v.ScR, v.ScG, v.ScB]));

        // Files written before these converters hold nothing for a weight, stretch or style, so they read as normal.
        converters.Add(new NumbersJsonConverter<FontWeight>(
            [nameof(FontWeight)],
            static n => n[0] > 0 ? FontWeight.FromOpenTypeWeight((int)n[0]) : FontWeights.Normal,
            static v => [v.ToOpenTypeWeight()]));
        converters.Add(new NumbersJsonConverter<FontStretch>(
            [nameof(FontStretch)],
            static n => n[0] > 0 ? FontStretch.FromOpenTypeStretch((int)n[0]) : FontStretches.Normal,
            static v => [v.ToOpenTypeStretch()]));
        converters.Add(new ObjectJsonConverter<FontStyle>(
            ReadStyle,
            static (writer, value) => writer.WriteString(nameof(FontStyle), value.ToString())));
        converters.Add(new ObjectJsonConverter<FontFamily>(
            static element => new(element.GetProperty(nameof(FontFamily.Source)).GetString()!),
            static (writer, value) => writer.WriteString(nameof(value.Source), value.Source)));
    }

    /// <summary>Reads a key time.</summary>
    /// <param name="element">The saved object.</param>
    /// <returns>The key time.</returns>
    private static KeyTime ReadKeyTime(JsonElement element) =>
        (KeyTimeType)element.GetProperty(nameof(KeyTime.Type)).GetInt32() switch
        {
            KeyTimeType.TimeSpan => KeyTime.FromTimeSpan(TimeSpan.Parse(element.GetProperty(Time).GetString()!, CultureInfo.InvariantCulture)),
            KeyTimeType.Percent => KeyTime.FromPercent(element.GetProperty(nameof(KeyTime.Percent)).GetDouble()),
            KeyTimeType.Paced => KeyTime.Paced,
            _ => KeyTime.Uniform,
        };

    /// <summary>Writes a key time. Only the properties its type has can be read from it.</summary>
    /// <param name="writer">The writer.</param>
    /// <param name="value">The key time.</param>
    private static void WriteKeyTime(Utf8JsonWriter writer, KeyTime value)
    {
        writer.WriteNumber(nameof(value.Type), (int)value.Type);
        if (value.Type == KeyTimeType.TimeSpan)
        {
            writer.WriteString(Time, value.TimeSpan.ToString("c", CultureInfo.InvariantCulture));
        }
        else if (value.Type == KeyTimeType.Percent)
        {
            writer.WriteNumber(nameof(value.Percent), value.Percent);
        }
    }

    /// <summary>Reads a font style.</summary>
    /// <param name="element">The saved object.</param>
    /// <returns>The style.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static FontStyle ReadStyle(JsonElement element)
    {
        var name = SettingsFile.ReadTextProperty(element, nameof(FontStyle));
        if (name == nameof(FontStyles.Italic))
        {
            return FontStyles.Italic;
        }

        return name == nameof(FontStyles.Oblique) ? FontStyles.Oblique : FontStyles.Normal;
    }

    /// <summary>Converts a value written as an object.</summary>
    /// <typeparam name="T">The type of value.</typeparam>
    /// <param name="read">Makes the value from the object.</param>
    /// <param name="write">Writes the object's members.</param>
    private sealed class ObjectJsonConverter<T>(Func<JsonElement, T> read, Action<Utf8JsonWriter, T> write) : JsonConverter<T>
    {
        /// <inheritdoc/>
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            return read(document.RootElement);
        }

        /// <inheritdoc/>
        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            write(writer, value);
            writer.WriteEndObject();
        }
    }
}
