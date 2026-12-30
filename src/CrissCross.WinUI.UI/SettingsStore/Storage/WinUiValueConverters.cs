// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json.Serialization;
using CrissCross.SettingsStorage;
using Windows.UI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Storage;
#else
namespace CrissCross.WinUI.UI.Storage;
#endif

/// <summary>Converts the WinUI positions, sizes, lengths, colors and durations that settings hold.</summary>
internal static class WinUiValueConverters
{
    /// <summary>The position of the third number.</summary>
    private const int Third = 2;

    /// <summary>The position of the fourth number.</summary>
    private const int Fourth = 3;

    /// <summary>Adds the converters.</summary>
    /// <param name="converters">The converters of the serializer options.</param>
    internal static void AddTo(IList<JsonConverter> converters)
    {
        LayoutValueConverters.AddTo(converters);
        converters.Add(new NumbersJsonConverter<Color>(
            [nameof(Color.A), nameof(Color.R), nameof(Color.G), nameof(Color.B)],
            static n => new() { A = (byte)n[0], R = (byte)n[1], G = (byte)n[Third], B = (byte)n[Fourth] },
            static v => [v.A, v.R, v.G, v.B]));
        converters.Add(new DurationJsonConverter());
    }
}
