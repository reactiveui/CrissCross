// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CrissCross.SettingsStorage;

/// <summary>
/// Writes a <see cref="Duration"/> as its kind, or as its time span. The serializer reads the time span of every duration,
/// which throws for one that is automatic or forever.
/// </summary>
internal sealed class DurationJsonConverter : JsonConverter<Duration>
{
    /// <summary>The property that holds the kind of a duration with no time span.</summary>
    private const string KindName = "Kind";

    /// <summary>The property that holds the time span.</summary>
    private const string TimeSpanName = "TimeSpan";

    /// <summary>The kind of an automatic duration.</summary>
    private const string Automatic = "Automatic";

    /// <summary>The kind of a duration that never ends.</summary>
    private const string Forever = "Forever";

    /// <inheritdoc/>
    /// <exception cref="JsonException">The text is not a duration.</exception>
    public override Duration Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException("The saved value is not an object.");
        }

        Duration? result = null;
        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            var isKind = reader.ValueTextEquals(KindName);
            var isTimeSpan = reader.ValueTextEquals(TimeSpanName);
            _ = reader.Read();
            if (isKind)
            {
                result = reader.GetString() switch
                {
                    Automatic => Duration.Automatic,
                    Forever => Duration.Forever,
                    _ => throw new JsonException("The saved duration has an unknown kind."),
                };
            }
            else if (isTimeSpan)
            {
                result = System.TimeSpan.TryParse(reader.GetString(), CultureInfo.InvariantCulture, out var span) && span >= System.TimeSpan.Zero
                    ? new Duration(span)
                    : throw new JsonException("The saved duration has no usable time span.");
            }
            else
            {
                reader.Skip();
            }
        }

        return result ?? throw new JsonException("The saved value holds no duration.");
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, Duration value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        if (value.HasTimeSpan)
        {
            writer.WriteString(TimeSpanName, value.TimeSpan.ToString("c", CultureInfo.InvariantCulture));
        }
        else
        {
            writer.WriteString(KindName, value == Duration.Forever ? Forever : Automatic);
        }

        writer.WriteEndObject();
    }
}
