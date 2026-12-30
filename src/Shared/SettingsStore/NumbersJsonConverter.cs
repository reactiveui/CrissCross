// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CrissCross.SettingsStorage;

/// <summary>
/// Writes a value made of a few numbers as a JSON object, and builds it again from those numbers. The serializer cannot do
/// this itself for every framework type: without setters, or with several constructors, it creates an empty value.
/// </summary>
/// <typeparam name="T">The type of value.</typeparam>
/// <param name="names">The property name of each number.</param>
/// <param name="create">Builds a value from the numbers, in the order of the names.</param>
/// <param name="split">Gets the numbers of a value, in the order of the names.</param>
internal sealed class NumbersJsonConverter<T>(string[] names, Func<double[], T> create, Func<T, double[]> split) : JsonConverter<T>
    where T : struct
{
    /// <inheritdoc/>
    /// <exception cref="JsonException">The text is not an object, or its numbers do not make a value.</exception>
    public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException("The saved value is not an object.");
        }

        var numbers = new double[names.Length];
        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            var index = IndexOfName(ref reader);
            _ = reader.Read();
            if (index < 0)
            {
                // Files can also hold values that are worked out from the others.
                reader.Skip();
            }
            else
            {
                numbers[index] = ReadNumber(ref reader);
            }
        }

        try
        {
            return create(numbers);
        }
        catch (ArgumentException exception)
        {
            throw new JsonException("The saved numbers do not make a value.", exception);
        }
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        var numbers = split(value);
        writer.WriteStartObject();
        for (var i = 0; i < names.Length; i++)
        {
            if (IsFinite(numbers[i]))
            {
                writer.WriteNumber(names[i], numbers[i]);
            }
            else
            {
                // JSON has no such numbers, so they are written as text, as the store writes a lone double.
                writer.WriteString(names[i], numbers[i].ToString(CultureInfo.InvariantCulture));
            }
        }

        writer.WriteEndObject();
    }

    /// <summary>Checks that JSON can hold a number. .NET Framework has no method for this.</summary>
    /// <param name="number">The number.</param>
    /// <returns>Whether it can.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsFinite(double number) => !double.IsNaN(number) && !double.IsInfinity(number);

    /// <summary>Reads a number, or the text of one that JSON cannot hold.</summary>
    /// <param name="reader">The reader, on the value.</param>
    /// <returns>The number.</returns>
    /// <exception cref="JsonException">The value is not a number.</exception>
    private static double ReadNumber(ref Utf8JsonReader reader)
    {
        if (reader.TokenType == JsonTokenType.Number)
        {
            return reader.GetDouble();
        }

        return reader.TokenType == JsonTokenType.String
            && double.TryParse(reader.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var named)
            && !IsFinite(named)
            ? named
            : throw new JsonException("The saved value is not a number.");
    }

    /// <summary>Finds which number the reader's property name is for.</summary>
    /// <param name="reader">The reader, on a property name.</param>
    /// <returns>The index of the name, or -1.</returns>
    private int IndexOfName(ref Utf8JsonReader reader)
    {
        for (var i = 0; i < names.Length; i++)
        {
            if (reader.ValueTextEquals(names[i]))
            {
                return i;
            }
        }

        return -1;
    }
}
